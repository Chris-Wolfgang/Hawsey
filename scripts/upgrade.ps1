#!/usr/bin/env pwsh
#Requires -Version 7.0
<#
.SYNOPSIS
    Reports (and optionally applies) template updates for a repository created from repo-template.

.DESCRIPTION
    setup.ps1 stamps .template-version with the template's commit at setup time. This script
    compares the template-managed files in this repository against the template's current main
    and sorts every changed file into one of three buckets:

      safe    - the template changed the file and this repository still has the version it was
                set up with (a three-way check against the stamped commit). Applied by -Apply.
      review  - both the template and this repository changed the file. Never touched; the
                template's version is written next to the file as <name>.template for a manual merge.
      in-sync - identical to the template; nothing to do.

    "Identical" ignores the version comment after a SHA-pinned action (`@<sha> # v7` vs
    `@<sha> # v7.0.1`): same SHA is the same action. The template's comment is what -Apply writes.

    Only files the template owns are considered (workflows, analyzer config, scripts, hooks,
    license-audit and pip pins, docs/ guides). Files that are this repository's after setup -
    README, CONTRIBUTING, SECURITY, CODEOWNERS, docfx_project, LICENSE - are never compared.
    The few managed files that carry setup placeholders (BannedSymbols.txt, benchmarks.yaml)
    are compared and applied with the placeholders substituted from the values setup.ps1
    recorded in .template-version, so they still flow.

    -Apply moves the stamp in .template-version to the template's current commit only when the
    run leaves no review file unmerged. A review file left as a sidecar (new, or kept from an
    earlier run) or as a conflict holds the WHOLE stamp back, and the run says so: the stamp is
    the base of the next run's three-way check, so advancing it past an unmerged file would make
    the next run read that file as "template unchanged" and the template's change would never be
    offered again. Merge the file, delete its sidecar and re-run with -Apply; a review file whose
    merge changes nothing (the template's changes are already in it) counts as merged, so the
    re-run moves the stamp. Files applied while the stamp is held are in sync on the re-run and
    are not written again - but re-run soon: if the template changes one of them again before
    the stamp moves, it no longer equals the template at the stamp and comes back as a review
    file. A template change you decide not to take keeps the stamp held until you set "commit"
    in .template-version by hand.

    Files the template has removed since the base are reported as "removed"; -Apply deletes
    them only when the local copy still equals the template's last version and nothing else in
    the repository (solution file, docs, workflows) still names the path.

    Without .template-version (a repository set up before stamping existed) every differing file
    is reported as review, since there is no base to tell "template moved" from "we customised".
    Pass -Since <template commit> to supply the base by hand; placeholder-bearing files then
    stay in review because there are no recorded values to substitute.

.PARAMETER Template
    owner/repo of the template. Default: the value stamped in .template-version, else
    Chris-Wolfgang/repo-template.
.PARAMETER Since
    Template commit to treat as the base instead of the stamped one.
.PARAMETER Apply
    Overwrite the files in the safe bucket with the template's current content. Review files
    still only get a <name>.template sidecar; an existing sidecar is never overwritten (finish
    or delete it first). .template-version is updated only when no review file is left as a
    sidecar or conflict (see the description); otherwise it is held back until a re-run finds
    them merged. Default is a dry run.
.PARAMETER Merge
    With -Apply: three-way merge each review file instead of only writing a sidecar - base is
    the template's version at the stamped commit, ours is this repository's file, theirs is the
    template's current file (`git merge-file`). A merge with no conflicts is written in place and
    reported as "merged"; a conflicting one is written to the <name>.template sidecar WITH the
    conflict markers, so the manual work left is exactly the conflicting hunks. Local changes
    that mirror the template's (a fan-out that landed the same edit here) merge cleanly. A file
    the merge would not change is reported as "current", not "merged", and is not rewritten.
    Needs a base (.template-version or -Since); without one review files get a plain sidecar
    as before.
.PARAMETER IncludeDocs
    Also compare docs/*.md guides (off by default: repositories often edit them).

.EXAMPLE
    pwsh ./scripts/upgrade.ps1
    Dry run: lists safe / review / in-sync files against the template's main.
.EXAMPLE
    pwsh ./scripts/upgrade.ps1 -Apply
    Applies the safe files and, when no review file is left unmerged, stamps the new template
    commit; commit the result as a PR. With review files left, merge them and run it again.
.NOTES
    Requires gh (authenticated) and git. Run from the repository root. Workflows,
    Directory.Build.props and the other protected files (see .github/workflows/protected-files.yaml)
    must go in a pull request that changes only protected files: it passes the guard without a
    bypass, and a PR that mixes them with other files fails. Split the applied files accordingly.
#>
[CmdletBinding()]
param
(
    [string]$Template,
    [string]$Since,
    [switch]$Apply,

    [Parameter()]
    [switch]$Merge,
    [switch]$IncludeDocs
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$stampPath = '.template-version'
$stamp = $null
if (Test-Path $stampPath)
{
    $stamp = Get-Content $stampPath -Raw | ConvertFrom-Json
}
if (-not $Template) { $Template = if ($stamp -and $stamp.template) { $stamp.template } else { 'Chris-Wolfgang/repo-template' } }
$base = if ($Since) { $Since } elseif ($stamp -and $stamp.commit) { $stamp.commit } else { $null }
$placeholders = @{}
if ($stamp -and $stamp.PSObject.Properties['placeholders'] -and $stamp.placeholders)
{
    foreach ($prop in $stamp.placeholders.PSObject.Properties) { $placeholders[$prop.Name] = [string]$prop.Value }
}

# Files the template owns. Anything else is the repository's after setup.
$managedPrefixes = @('.github/workflows/', '.github/license-audit/', '.github/requirements/', '.githooks/', 'scripts/')
$managedFiles = @('.editorconfig', '.globalconfig', 'BannedSymbols.txt', 'coverlet.runsettings', 'Directory.Build.props',
                  '.gitleaks.toml', '.gitattributes', '.gitignore', '.github/dependabot.yml', '.github/pull_request_template.md',
                  '.github/ISSUE_TEMPLATE/BUG_REPORT.yaml', '.github/ISSUE_TEMPLATE/feature_request.yaml',
                  '.github/ISSUE_TEMPLATE/maintenance-task.yaml', 'changelog/unreleased/README.md')
if ($IncludeDocs) { $managedPrefixes += 'docs/' }
# Template-only files that never belong in a generated repository, plus the one-time setup
# scripts that delete themselves after a successful run (their absence is expected).
$templateOnly = @('scripts/setup.ps1', 'scripts/upgrade.ps1', 'scripts/templates/', 'docs/repository-baseline.md',
                  'scripts/Setup-GitHubPages.ps1', 'scripts/Setup-Maintenance.ps1')
# Setup-BranchRuleset.ps1 self-deletes after its first run, but Fix-BranchRuleset.ps1 calls it
# again later, so a repository that still has it needs the current version: managed while
# present, never re-added once gone.
if (-not (Test-Path 'scripts/Setup-BranchRuleset.ps1')) { $templateOnly += 'scripts/Setup-BranchRuleset.ps1' }

function Test-Managed([string]$Path)
{
    if ($templateOnly | Where-Object { $Path -eq $_ -or $Path.StartsWith($_) }) { return $false }
    if ($Path -in $managedFiles) { return $true }
    foreach ($p in $managedPrefixes) { if ($Path.StartsWith($p)) { return $true } }
    return $false
}

function Get-TemplateFile([string]$Path, [string]$Ref)
{
    # Raw content at a ref; $null only when the file does not exist there (HTTP 404). Any other
    # failure (rate limit, auth, network) throws: treating it as "absent" would misclassify
    # files as new-in-template or skip them, and -Apply would then advance the stamp past them.
    #
    # The file is fetched as base64 and decoded here. Redirecting the raw bytes of a native
    # command with `>` is byte-exact only from PowerShell 7.4 on: 7.0-7.3 decode them with
    # [Console]::OutputEncoding (the console code page on Windows) and re-encode, which turns
    # every emoji, arrow and en-dash in a workflow into mojibake that -Apply would then write.
    # Base64 is plain ASCII, so it comes through unchanged on every version and code page.
    $tmp = [System.IO.Path]::GetTempFileName()
    $errFile = [System.IO.Path]::GetTempFileName()
    try
    {
        $out = @(& gh api "repos/$Template/contents/${Path}?ref=${Ref}" --jq '.encoding, .content' 2> $errFile)
        if ($LASTEXITCODE -ne 0)
        {
            $err = Get-Content $errFile -Raw -ErrorAction SilentlyContinue
            if ($err -match 'HTTP 404') { return $null }
            throw "gh api repos/$Template/contents/$Path@$Ref failed (exit $LASTEXITCODE): $err"
        }
        # Line 1 is the encoding, the rest is the content. The API answers 'none' with no
        # content for a file over 1 MB; that must not be read as an empty file.
        if ($out.Count -eq 0 -or "$($out[0])".Trim() -ne 'base64')
        {
            throw "gh api repos/$Template/contents/$Path@$Ref returned encoding '$($out | Select-Object -First 1)', expected base64 (a directory, or a file over 1 MB?)"
        }
        $base64 = (@($out | Select-Object -Skip 1) -join '')
        # Through a file so a UTF-8 byte order mark is dropped, as ReadAllText always did here.
        [System.IO.File]::WriteAllBytes($tmp, [System.Convert]::FromBase64String($base64))
        return [System.IO.File]::ReadAllText($tmp)
    }
    finally { Remove-Item $tmp, $errFile -Force -ErrorAction SilentlyContinue }
}

function Get-TemplateContent([string]$Path, [string]$Ref)
{
    # Template content with setup placeholders substituted from the stamp, normalised.
    $text = Get-TemplateFile $Path $Ref
    if ($null -eq $text) { return $null }
    foreach ($k in $placeholders.Keys) { $text = $text.Replace('{{' + $k + '}}', $placeholders[$k]) }
    return Get-Normalized $text
}

function Get-Normalized($Text)
{
    # Untyped on purpose: a [string] parameter turns $null (file absent at that ref) into ''.
    if ($null -eq $Text) { return $null }
    return ([string]$Text -replace "`r`n", "`n").TrimEnd("`n")
}

function Get-PathReferences([string]$Path)
{
    # Tracked files (other than the file itself) whose text mentions the path. git grep exits
    # 1 for "no match"; anything else is an error and fails closed - an unknown answer must not
    # turn into "unreferenced, safe to delete".
    $errFile = [System.IO.Path]::GetTempFileName()
    try
    {
        $hits = & git grep -l -F -- $Path 2> $errFile
        if ($LASTEXITCODE -gt 1) { throw "git grep failed while checking references to ${Path}: $(Get-Content $errFile -Raw)" }
    }
    finally { Remove-Item $errFile -Force -ErrorAction SilentlyContinue }
    return @($hits | Where-Object { $_ -and $_ -ne $Path })
}

function Get-CompareKey($Text)
{
    # Equality is decided on this key, never on the raw text. The one thing it hides is the
    # version comment Dependabot writes after a SHA-pinned action (`@<sha> # v7` here vs
    # `@<sha>  # v7.0.1` upstream): same SHA is the same action, and the template's
    # full-precision comment is what gets written when the file is applied.
    if ($null -eq $Text) { return $null }
    return [regex]::Replace([string]$Text, '(@[0-9a-f]{40})[ \t]*#[ \t]*v?\d[^\n]*', '$1')
}

$head = (& gh api "repos/$Template/commits/main" --jq '.sha')
if ($LASTEXITCODE -ne 0 -or -not $head) { throw "could not read $Template main" }
Write-Host "Template: $Template @ $($head.Substring(0, 7))" -ForegroundColor Cyan
Write-Host "Base:     $(if ($base) { $base.Substring(0, [Math]::Min(7, $base.Length)) + ' (' + $(if ($Since) { '-Since' } else { '.template-version' }) + ')' } else { 'none - no .template-version; every difference is reported as review' })" -ForegroundColor Cyan
Write-Host ''

$executableInTemplate = @{}   # path -> $true when the template HEAD tree marks it 100755

function Get-ManagedPaths([string]$Ref, [switch]$RecordModes)
{
    # Modes are recorded for the head tree only: what -Apply writes is head content, so
    # head's mode is the only one that matters (a file that was +x at the base but not
    # at head must not come back executable).
    $tree = (& gh api "repos/$Template/git/trees/${Ref}?recursive=1" --jq '.tree[] | select(.type == "blob") | "\(.mode) \(.path)"')
    if ($LASTEXITCODE -ne 0) { throw "could not list $Template tree at $Ref" }
    $paths = @()
    foreach ($line in $tree)
    {
        $mode, $path = $line -split ' ', 2
        if (-not (Test-Managed $path)) { continue }
        if ($RecordModes -and $mode -eq '100755') { $executableInTemplate[$path] = $true }
        $paths += $path
    }
    return $paths
}

# Candidate files: everything managed at the template head, plus anything managed at the
# base that the template has since removed (so deletions are reported, not silently kept).
$headPaths = Get-ManagedPaths $head -RecordModes
$basePaths = if ($base) { Get-ManagedPaths $base } else { @() }
$candidates = @($headPaths + $basePaths | Sort-Object -Unique)

$safe = @(); $review = @(); $inSync = @(); $missing = @(); $removed = @()
foreach ($path in $candidates)
{
    $templateNow = if ($path -in $headPaths) { Get-TemplateContent $path $head } else { $null }
    $local = if (Test-Path $path) { Get-Normalized ([System.IO.File]::ReadAllText($path)) } else { $null }

    if ($null -eq $templateNow)
    {
        # Removed from the template since the base. Deleting is safe only when the local copy
        # is still exactly what the template last shipped AND nothing else in the repository
        # names it (a solution file, a doc, a workflow); otherwise leave it for a human.
        if ($null -eq $local) { continue }
        $templateThen = Get-TemplateContent $path $base
        $unmodified = $null -ne $templateThen -and (Get-CompareKey $local) -eq (Get-CompareKey $templateThen)
        $refs = @(Get-PathReferences $path)
        $removed += [pscustomobject]@{ Path = $path; Safe = ($unmodified -and $refs.Count -eq 0); References = $refs }
        continue
    }

    if ($null -eq $local)
    {
        # New in the template since setup, or deliberately deleted here. New-in-template is
        # safe to add when the base did not have it either; otherwise it is a local deletion.
        # A new file that still carries {{PLACEHOLDERS}} (no values in the stamp) is not safe:
        # it would land verbatim, so it goes to review instead.
        $templateThen = if ($base) { Get-TemplateContent $path $base } else { $null }
        if ($base -and $null -eq $templateThen)
        {
            if ($templateNow -match '\{\{[A-Z_]+\}\}') { $review += [pscustomobject]@{ Path = $path; Content = $templateNow; Reason = 'new in template but carries setup placeholders and .template-version has no values - fill placeholders in .template-version, or merge by hand' } }
            else { $safe += [pscustomobject]@{ Path = $path; Reason = 'new in template'; Content = $templateNow } }
        }
        else { $missing += $path }
        continue
    }
    if ((Get-CompareKey $local) -eq (Get-CompareKey $templateNow)) { $inSync += $path; continue }

    $templateThen = if ($base) { Get-TemplateContent $path $base } else { $null }
    if ($base -and $null -ne $templateThen -and (Get-CompareKey $local) -eq (Get-CompareKey $templateThen))
    {
        $safe += [pscustomobject]@{ Path = $path; Reason = 'template changed, local untouched since setup'; Content = $templateNow }
    }
    else
    {
        $review += [pscustomobject]@{ Path = $path; Content = $templateNow; Base = $templateThen; Reason = $(if ($base) { 'changed in both the template and this repository' } else { 'differs from the template (no base to compare)' }) }
    }
}

Write-Host "In sync : $($inSync.Count) file(s)" -ForegroundColor Green
if ($missing.Count -gt 0)
{
    Write-Host "Absent here (present in the template; not added automatically): $($missing.Count)" -ForegroundColor DarkGray
    foreach ($m in $missing) { Write-Host "    $m" -ForegroundColor DarkGray }
}
Write-Host "Safe    : $($safe.Count) file(s)$(if (-not $Apply -and $safe.Count) { ' - re-run with -Apply to take them' })" -ForegroundColor $(if ($safe.Count) { 'Yellow' } else { 'Green' })
foreach ($s in $safe) { Write-Host "    $($s.Path)  ($($s.Reason))" }
Write-Host "Review  : $($review.Count) file(s)$(if ($review.Count) { ' - template version written as <file>.template for a manual merge' })" -ForegroundColor $(if ($review.Count) { 'Yellow' } else { 'Green' })
foreach ($r in $review) { Write-Host "    $($r.Path)  ($($r.Reason))" }
if ($removed.Count -gt 0)
{
    Write-Host "Removed : $($removed.Count) file(s) no longer in the template$(if (-not $Apply) { ' - -Apply deletes the unmodified ones' })" -ForegroundColor Yellow
    foreach ($d in $removed)
    {
        $why = if ($d.Safe) { 'unmodified since setup; deleted by -Apply' }
               elseif ($d.References.Count -gt 0) { "still referenced by $($d.References -join ', '); update those, then delete by hand" }
               else { 'modified locally; delete by hand' }
        Write-Host "    $($d.Path)  ($why)"
    }
}

if (-not $Apply)
{
    Write-Host ''
    Write-Host 'Dry run - nothing written.' -ForegroundColor Cyan
    exit 0
}

foreach ($s in $safe)
{
    $dir = Split-Path -Parent $s.Path
    if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force -Path $dir | Out-Null }
    Set-Content -Path $s.Path -Value ($s.Content + "`n") -Encoding utf8NoBOM -NoNewline
    if ($executableInTemplate[$s.Path])
    {
        # Set-Content cannot carry a mode and Windows checkouts have core.fileMode off, so the
        # template's +x (git hooks) would be committed as 100644 and never run on Linux/macOS.
        $chmodOut = & git update-index --add --chmod=+x -- $s.Path 2>&1
        if ($LASTEXITCODE -ne 0) { throw "could not mark $($s.Path) executable: $chmodOut" }
    }
    Write-Host "  applied  $($s.Path)" -ForegroundColor Green
}
function Invoke-TemplateMerge($Item)
{
    # Three-way merge of one review file: ours = local, base = template at the stamp, theirs =
    # template now. Returns the number of conflicts (0 = clean) and the merged text; writes
    # nothing in the repository.
    # git merge-file exits with the number of conflicts (0 = clean), negative on error.
    $tmp = Join-Path ([System.IO.Path]::GetTempPath()) ("upgrade-merge-" + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $tmp | Out-Null
    try
    {
        $ours = Join-Path $tmp 'ours'; $baseFile = Join-Path $tmp 'base'; $theirs = Join-Path $tmp 'theirs'
        [System.IO.File]::WriteAllText($ours, ([System.IO.File]::ReadAllText($Item.Path) -replace "`r`n", "`n"))
        [System.IO.File]::WriteAllText($baseFile, $Item.Base + "`n")
        [System.IO.File]::WriteAllText($theirs, $Item.Content + "`n")
        # In-place (no -p): git writes the result into $ours and the bytes are read back
        # as UTF-8. Capturing stdout into a variable instead would decode it with
        # [Console]::OutputEncoding - the console code page (CP437 on a stock Windows
        # host), which turns every emoji, arrow and en-dash in a workflow into mojibake
        # (repo-template#625). stderr goes to a file for the same reason.
        $errFile = Join-Path $tmp 'stderr'
        & git merge-file -L "this repository" -L "template $($base.Substring(0, [Math]::Min(7, $base.Length)))" -L "template $($head.Substring(0, 7))" $ours $baseFile $theirs 2> $errFile
        $conflicts = $LASTEXITCODE
        if ($conflicts -lt 0) { throw "git merge-file failed for $($Item.Path): $([System.IO.File]::ReadAllText($errFile))" }
        $text = [System.IO.File]::ReadAllText($ours)
        if (-not $text.EndsWith("`n")) { $text += "`n" }
        return [pscustomobject]@{ Conflicts = $conflicts; Text = $text }
    }
    finally { Remove-Item -Path $tmp -Recurse -Force -ErrorAction SilentlyContinue }
}

# Review files whose template changes are still not merged here when this run ends (a sidecar
# written, an older sidecar kept, a conflict). Any one of them holds the stamp back: see below.
$unmerged = @()
$mergedClean = 0; $mergedConflict = 0
foreach ($r in $review)
{
    $sidecar = "$($r.Path).template"
    if (Test-Path $sidecar)
    {
        # A sidecar from an earlier run may hold half-finished merge work; never clobber it.
        Write-Host "  kept     $sidecar (already exists - finish or delete it, then re-run)" -ForegroundColor Yellow
        $unmerged += [pscustomobject]@{ Path = $r.Path; Why = "$sidecar from an earlier run is still there" }
        continue
    }
    if ($r.PSObject.Properties['Base'] -and $null -ne $r.Base)
    {
        if ((Get-CompareKey $r.Base) -eq (Get-CompareKey $r.Content))
        {
            # The template has not changed this file since the stamped commit: the difference
            # is this repository's own and there is nothing to merge. (A three-way merge with
            # base == theirs returns ours untouched; that is not a merge and is not reported
            # as one.)
            Write-Host "  current  $($r.Path) (already at template head, local differences kept)" -ForegroundColor Green
            continue
        }
        $m = Invoke-TemplateMerge $r
        $local = Get-Normalized ([System.IO.File]::ReadAllText($r.Path))
        if ($m.Conflicts -eq 0 -and (Get-CompareKey (Get-Normalized $m.Text)) -eq (Get-CompareKey $local))
        {
            # Merging changes nothing: every template change since the base is already in the
            # file (merged by hand from a sidecar, or landed here by a fan-out). This is how a
            # re-run recognises a finished manual merge, with or without -Merge.
            Write-Host "  current  $($r.Path) (the template's changes are already merged here, local differences kept)" -ForegroundColor Green
            continue
        }
        if ($Merge)
        {
            if ($m.Conflicts -eq 0)
            {
                Set-Content -Path $r.Path -Value $m.Text -Encoding utf8NoBOM -NoNewline
                Write-Host "  merged   $($r.Path) (three-way, no conflicts)" -ForegroundColor Green
                $mergedClean++
            }
            else
            {
                Set-Content -Path $sidecar -Value $m.Text -Encoding utf8NoBOM -NoNewline
                Write-Host "  conflict $sidecar ($($m.Conflicts) conflicting hunk(s) marked; resolve, then move over $($r.Path))" -ForegroundColor Yellow
                $mergedConflict++
                $unmerged += [pscustomobject]@{ Path = $r.Path; Why = "$($m.Conflicts) conflicting hunk(s) in $sidecar" }
            }
            continue
        }
    }
    Set-Content -Path $sidecar -Value ($r.Content + "`n") -Encoding utf8NoBOM -NoNewline
    Write-Host "  sidecar  $sidecar" -ForegroundColor Yellow
    $unmerged += [pscustomobject]@{ Path = $r.Path; Why = "template version left in $sidecar for a manual merge" }
}
if ($Merge) { Write-Host "  three-way merge: $mergedClean clean, $mergedConflict with conflicts" -ForegroundColor $(if ($mergedConflict) { 'Yellow' } else { 'Green' }) }
foreach ($d in $removed)
{
    if ($d.Safe) { Remove-Item -Path $d.Path -Force; Write-Host "  removed  $($d.Path)" -ForegroundColor Green }
    else { Write-Host "  left     $($d.Path) ($(if ($d.References.Count -gt 0) { "still referenced by $($d.References -join ', ')" } else { 'modified locally' }); template removed it)" -ForegroundColor Yellow }
}

Write-Host ''
if ($unmerged.Count -gt 0)
{
    # The stamp is the base of the next run's three-way check. Moving it to the template head
    # while a review file is still unmerged would make the next run see "template unchanged
    # since the stamp" for that file: the template's changes would never be offered again and
    # the base needed to merge them would be gone. So the whole stamp stays where it is.
    $stampedAt = if ($stamp -and $stamp.PSObject.Properties['commit'] -and $stamp.commit) { "stays at $($stamp.commit.Substring(0, [Math]::Min(7, $stamp.commit.Length)))" } elseif ($stamp) { 'still has no commit' } else { 'was not written' }
    Write-Host "Stamp held back: $stampPath $stampedAt (the template is at $($head.Substring(0, 7))), because $($unmerged.Count) review file(s) still have template changes that are not merged here:" -ForegroundColor Yellow
    foreach ($u in $unmerged) { Write-Host "    $($u.Path)  ($($u.Why))" -ForegroundColor Yellow }
    Write-Host '  Advancing the stamp now would make the next run treat those changes as already taken.' -ForegroundColor Yellow
    Write-Host "  To advance it: merge each file (by hand from its .template sidecar, or let -Apply -Merge do it), delete the sidecar, then re-run with -Apply. The stamp moves once no review file is left unmerged." -ForegroundColor Yellow
    Write-Host '  Files applied above stay applied; the re-run finds them in sync and does not write them again. Re-run soon: a file the template changes again before the stamp moves comes back as a review file.' -ForegroundColor Yellow
    Write-Host "  If you decide not to take a template change, set `"commit`" in $stampPath to $head by hand." -ForegroundColor Yellow
    if (-not $base) { Write-Host '  There is no base commit, so a merged file is only recognised when it is identical to the template. Pass -Since <template commit this repository last matched> to give the re-run a base.' -ForegroundColor Yellow }
}
else
{
    $newStamp = [ordered]@{
        template     = $Template
        commit       = $head
        updated      = (Get-Date).ToString('yyyy-MM-dd')
        placeholders = $(if ($placeholders.Count) { [ordered]@{} + $placeholders } else { $null })
        note         = 'Written by scripts/setup.ps1 and scripts/upgrade.ps1; the template commit this repository last took template-managed files from, and the placeholder values setup used.'
    }
    $newStamp | ConvertTo-Json | Set-Content -Path $stampPath -Encoding utf8NoBOM
    Write-Host "Stamped $stampPath at $($head.Substring(0, 7)). Review the diff and open a PR." -ForegroundColor Cyan
}
if ($unmerged.Count -gt 0 -and -not $Merge) { Write-Host 'Delete each .template sidecar once merged; do not commit them.' -ForegroundColor Yellow }
if ($Merge -and $mergedConflict -gt 0) { Write-Host 'Resolve the <<<<<<< hunks in each .template sidecar, move it over the file, delete the sidecar; do not commit sidecars.' -ForegroundColor Yellow }
