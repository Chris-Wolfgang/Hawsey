# Release Workflow Setup Guide

This guide explains how this repository's `release.yaml` workflow is configured and what it does.

## Overview

The release workflow runs when you **push a version tag** (`vX.Y.Z`). It creates the GitHub Release itself, so never click **Publish release** in the UI. It works in this order:

Before anything is public:
- ✅ Checks the tag format (`vMAJOR.MINOR.PATCH`, optionally `-suffix`; minor and patch 0-99) and, once the MAUI app is on `main`, that the Android signing secrets are set
- ✅ Checks that every packed `src/` project has the tag's version
- ✅ Tests all target frameworks per test project on Windows
- ✅ Enforces line coverage: 95% for `src/` assemblies, 100% for test assemblies
- ✅ Packs the NuGet packages and smoke-tests installing them
- ✅ Verifies the documentation builds
- ✅ Builds the web app (and, later, the Android APK and the Windows zip) through `release-apps.yaml`

The one step that cannot be undone, which runs only when all of the above succeeded:
- ✅ Attests build provenance and publishes to NuGet.org through Trusted Publishing

Only after the NuGet push succeeded:
- ✅ Deploys the documentation
- ✅ Deploys the web app to `/play/` (to `/play-preview/` for a prerelease)
- ✅ Attaches the packages, SBOMs, reproducible-build manifests and coverage report to a **draft** GitHub Release, then publishes it

So a release that fails before or at the NuGet push leaves NuGet.org, the docs site, `/play/` and the Releases page as they were.

The Android APK and the Windows zip are not built yet. The .NET MAUI app is on the `dev/maui` branch, and while `main` has no MAUI project `release-apps.yaml` skips both builds with a notice and the release has neither file. Once the app is on `main`, the same workflow builds them and the release must have both attached.

## What a Release Replaces

`validate-release` decides this from the tag, before anything is built:

| Tag | Docs | Web app | GitHub Release |
|---|---|---|---|
| The highest stable tag (`v0.4.0` when no stable tag is higher) | `versions/v0.4.0/`, `versions/latest/`, the site root and the coverage badge | `/play/` | Latest |
| A prerelease (a `-` in the tag: `v0.4.0-rc.1`) | `versions/v0.4.0-rc.1/` only | `/play-preview/` | Prerelease, not Latest |
| An older stable tag (`v0.3.1` pushed after `v0.4.0`, or a re-run of an old release) | `versions/v0.3.1/` only | not deployed | not Latest |

Every tag is added to the version picker's list (`versions.json` at the site root), so a prerelease or an older patch can be chosen there. Only the highest stable tag is behind the `latest` alias.

"Highest" compares the repository's stable `vX.Y.Z` tags, including the one being released. If the workflow cannot list the tags it fails before building anything; re-run it. A tag pushed while a release is running is not seen by that run, so do not push an older and a newer stable tag at the same time.

`/play-preview/` (<https://chris-wolfgang.github.io/Hawsey/play-preview/>) always holds the most recent prerelease. A later stable release does not remove or update it.

## Required Configuration

### NuGet Trusted Publishing

The workflow does not use a stored NuGet API key. The `publish-nuget` job runs `NuGet/login` with the job's OIDC identity and receives a short-lived API key for that run.

For this to work, nuget.org needs a **Trusted Publishing policy** for this repository:

1. Sign in to nuget.org as the package owner (`Chris-Wolfgang`, the `user` passed to `NuGet/login`).
2. Open **Trusted Publishing** from the account menu and add a policy.
3. Set the repository owner to `Chris-Wolfgang`, the repository to `Hawsey`, and the workflow file to `release.yaml`.

### Immutable Releases

**Location:** Settings → General → Releases → **Enable release immutability**

A published release and its assets can then no longer be changed. The workflow supports this because it attaches everything before it publishes. With the setting off it still works, and the last step warns that the release is not immutable.

### Android Signing

`release-apps.yaml` signs the APK with the `ANDROID_KEYSTORE_BASE64`, `ANDROID_KEYSTORE_PASSWORD`, `ANDROID_KEY_ALIAS` and `ANDROID_KEY_PASSWORD` repository secrets. They are needed only once the MAUI app is on `main`: until then the Android build is skipped and no secret is read. After that, a release without them fails in `validate-release`, before anything is built or published.

### Branch Protection

**Location:** Settings → Rules → Rulesets

This repository does not carry the template's `Setup-BranchRuleset.ps1` or `Fix-BranchRuleset.ps1`; the `main` ruleset is configured by hand. It has these rules:

- ✅ **Require a pull request before merging**
- ✅ **Require status checks to pass before merging**:
  - "Secrets Scan (gitleaks)"
  - "Detect .NET Projects"
  - "Stage 1: Linux Tests (.NET 5.0-10.0) + Coverage Gate"
  - "Stage 2: Windows Tests (.NET 5.0-10.0, Framework 4.6.2-4.8.1)"
  - "Stage 3: macOS Tests (.NET 6.0-10.0)"
  - "Security Scan (DevSkim)"
  - "Security Scan (CodeQL) (csharp)"
  - "Protected Files Guard"
- ✅ **Require code scanning results**
- ✅ **Restrict deletions** and **block force pushes**
- ✅ **Require linear history**

## Workflow Jobs

```
Trigger: a pushed v* tag
  │
  ├─ validate-release (Windows)
  │    • Refuse a release that was already published in the UI
  │    • Check the tag format and the secrets this release will read
  │    • Decide what the release replaces (outputs: prerelease, latest, web-path)
  │    • Check every packed project has the tag's version
  │    • Build, test every framework, collect coverage
  │    • Enforce the coverage thresholds; upload the coverage report
  │
  ├─ pack-and-validate (Windows)          needs: validate-release
  │    • Pack the NuGet packages
  │    • Write the reproducible-build manifests
  │    • Smoke-test installing each package
  │
  ├─ verify-docs-build (Windows)          needs: validate-release, pack-and-validate
  │
  ├─ aot-smoke                            needs: validate-release
  │    • Calls aot-smoke.yaml: publishes the engine tests as a Native AOT binary
  │      on linux-x64 and linux-arm64 and runs it
  │
  ├─ apps                                 needs: validate-release
  │    • Calls release-apps.yaml: builds the web app for /play/ or /play-preview/
  │      and uploads it as an artifact
  │    • Android APK and Windows zip: skipped until the MAUI app is on main
  │    • Publishes nothing
  │
  ├─ publish-nuget (Windows)              needs: validate-release, pack-and-validate,
  │    │                                         verify-docs-build, aot-smoke, apps
  │    • Attest build provenance for each .nupkg
  │    • NuGet/login (OIDC), then push to NuGet.org
  │
  │  The three jobs below run only when publish-nuget succeeded, beside each other:
  │
  ├─ trigger-docs                         needs: validate-release, publish-nuget
  │    • Calls docfx.yaml to build and deploy the docs to GitHub Pages
  │    • As 'latest' only for the highest stable tag
  │
  ├─ deploy-web                           needs: validate-release, apps, publish-nuget
  │    • Push the web app artifact to gh-pages /play/ or /play-preview/
  │    • Skipped for an older stable tag
  │
  └─ update-release-artifacts             needs: validate-release, pack-and-validate, publish-nuget, apps
       • Attach packages, SBOMs, manifests and the coverage report to a draft release
       • Attach the APK and the Windows zip when the apps job built them
       • Publish the release (as Latest only for the highest stable tag)
```

`publish-nuget` and the three jobs after it state the results they need in an explicit `if:` instead of relying on the default. `publish-nuget` runs when `validate-release`, `pack-and-validate`, `verify-docs-build` and `aot-smoke` succeeded and `apps` succeeded (or was skipped by a condition of its own). A failed or cancelled job, or a cancelled run, stops it.

The docs deploy, the web deploy and the GitHub Release do not wait for each other. If one of them fails after the NuGet push, the other two still finish; re-run the failed job from the Actions tab.

## Before a Release

- [ ] All PRs for the release are merged to `main`, and `pr.yaml` is green on `main`
- [ ] The `<Version>` in `src/Wolfgang.Hawsey.Engine/Wolfgang.Hawsey.Engine.csproj` is the version you will tag
- [ ] For the first release of a calendar year, the `<Copyright>` year range in `Directory.Build.props` ends in that year
  (for example `Copyright (c) 2026-2027 Chris Wolfgang`). It is a literal so that a later rebuild of the tag reproduces it.
- [ ] `CHANGELOG.md` has the new version section, assembled from the fragments in `changelog/unreleased/` (`pwsh ./scripts/changelog.ps1 assemble`)
- [ ] The entries in `src/Wolfgang.Hawsey.Engine/PublicAPI.Unshipped.txt` are moved into `PublicAPI.Shipped.txt`, leaving only `#nullable enable`
- [ ] Local build succeeds: `dotnet build --configuration Release`
- [ ] Local tests pass: `dotnet test --configuration Release`

**Create the release:**
1. Optional, to write your own notes: on the **Releases** page click **"Draft a new release"**, type the new tag (e.g., `v0.1.0`) targeting `main`, add the title and notes, and click **"Save draft"**. The workflow finds the draft by its tag and adds the generated notes below yours.
2. Push the tag:

   ```bash
   git fetch origin
   git tag v0.1.0 origin/main
   git push origin v0.1.0
   ```

Do **not** click **"Publish release"**. The workflow refuses a release that is already published, because its assets could no longer be attached. A tag with a `-` in it (`v0.2.0-rc.1`) becomes a prerelease; see [What a Release Replaces](#what-a-release-replaces). The `<Version>` in the csproj must then carry the same suffix (`0.2.0-rc.1`).

**After the workflow completes:**
- [ ] The package appears on NuGet.org
- [ ] The docs are live under `versions/<tag>/`, and under `versions/latest/` when the tag is the highest stable one
- [ ] The web app is live under `/play/` (the highest stable tag) or `/play-preview/` (a prerelease)
- [ ] The release is published and has the packages, `*.bom.json`, `*.reproducible-build-manifest.json`, `SHA256SUMS.txt`, the provenance bundle and `release-coverage.zip` attached (plus `Hawsey-android.apk` and `Hawsey-<version>-windows-x64.zip` once the MAUI app is on `main`)
- [ ] `gh release view vX.Y.Z --json isImmutable` shows `true` (once immutable releases are enabled)

## Troubleshooting

### "Tag ... is not vMAJOR.MINOR.PATCH" or "minor and patch must be 0-99"

The tag has a form a later job cannot use (`v.0.4.0`, `v0.4`, `v0.100.0`). Nothing was built or published: delete the tag and push a corrected one.

### "The release APK must be signed ... these repository secrets are not set"

Add the secrets the message names (see [Android Signing](#android-signing)) and re-run the job. Nothing was built or published.

### "Could not list the repository's tags" or "The tag list ... does not contain"

The workflow could not tell whether the tag is the highest stable version, so it stopped instead of guessing. Nothing was built or published: re-run the job.

### "Release tag ... does not match"

The message names each packed project whose `<Version>` differs from the tag. Nothing was published yet: delete the tag, fix the version on `main`, and push the tag again.

### "Release ... was published directly in the GitHub UI"

Delete the release and its tag, then push the tag again. To keep hand-written notes, save them as a draft first.

### The release is still a draft

A job failed before the last step. Fix the cause and re-run the failed jobs from the Actions tab; the workflow reuses the draft.

### The package is on NuGet.org but the docs or `/play/` are old

`trigger-docs` or `deploy-web` failed after the NuGet push. Re-run the failed job from the Actions tab: the push is not repeated, and the web app is deployed from the artifact the run already built.

### NuGet login or push fails

Check that the Trusted Publishing policy on nuget.org names this repository and `release.yaml`, and that the package owner matches the `user` in the `NuGet/login` step. Re-run the failed jobs from the Actions tab.

### Tests fail on a specific framework

1. Check the test logs for framework-specific issues
2. Reproduce locally: `dotnet test --framework net462`
3. Merge the fix, then re-run the workflow

### Coverage below the threshold

1. Download the `release-coverage` artifact and read `Summary.txt`
2. Add tests for the uncovered code
3. Merge the fix, then re-run the workflow

### Smoke test fails to install the package

1. Check the package dependencies in the `.csproj`
2. Test locally: `dotnet pack`, then install the package into a test project
3. Merge the fix, then re-run the workflow

## Support

If you encounter issues not covered in this guide:

1. Check the Actions tab of this repository on GitHub for detailed logs
2. Review artifacts uploaded by failed jobs
3. Consult the [GitHub Actions documentation](https://docs.github.com/en/actions)
4. Open an issue in this repository with:
   - Workflow run URL
   - Error message and logs
   - Steps to reproduce
