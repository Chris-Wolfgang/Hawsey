window.BENCHMARK_DATA = {
  "lastUpdate": 1798566085666,
  "repoUrl": "https://github.com/Chris-Wolfgang/Hawsey",
  "entries": {
    "BenchmarkDotNet": [
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "7ccb32521814c97612d8ba59529b83b4555cea8c",
          "message": "ci(pr): Stages 2 and 3 fail when tests ran without recording coverage (#915) (#926)\n\nStage 1 got these rules from repo-template#654 (#917); the Windows and macOS\nstages still skipped their coverage gate silently when no coverage file\nappeared, and couldn't tell an assembly that ran without coverage from one\nthat wasn't there. Both stages now record the test assemblies that collected\ncoverage and require a report row for each; a missing coverage file fails when\na coverage-collecting TFM ran. Stage 2 records only projects that ran a net5+\nTFM (net4x / netcoreapp3.1 run without the collector by design). Stage 3 keeps\nbash 3.2 compatibility (while-read, no mapfile). Ported from\nstock-portfolio#308, which has no macOS stage.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-09-29T22:30:11Z",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/7ccb32521814c97612d8ba59529b83b4555cea8c"
        },
        "date": 1790728268916,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 544.4296566645304,
            "unit": "ns",
            "range": "± 0.6489253194969732"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 90.2740714152654,
            "unit": "ns",
            "range": "± 0.25836529829937066"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 285.7086335817973,
            "unit": "ns",
            "range": "± 0.7279251624769907"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 384578.60563151044,
            "unit": "ns",
            "range": "± 22032.205696922458"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "a77e774fa9492cbd1a8088ef9d3552f204b71faa",
          "message": "chore: park the MAUI app on feature/maui until it's ready (#931)\n\n* chore: park the MAUI app on feature/maui until it's ready\n\nThe MAUI app isn't done, so the first release ships the engine (NuGet) and the\nBlazor web app only. main drops src/Wolfgang.Hawsey.UI.Maui and its unit tests\n(and their Hawsey.slnx entries), plus the ten maui-*.md changelog fragments, so\nthe release notes don't describe an app that isn't shipping; three engine/Blazor\nfragments no longer mention it either. The README lists the Blazor projects and\npoints at feature/maui.\n\nKept: tests/Wolfgang.Hawsey.UI.Maui.Tests.Concurrency (Coyote tests of the\nengine's GameSession - it references only the engine), coyote.yaml, and the\nengine's InternalsVisibleTo for the MAUI tests.\n\nfeature/maui reverts this commit to bring the app back.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* chore: changelog fragment for parking the MAUI app\n\nThe Changelog Fragment Check requires an added fragment when src/ changes; this\nPR removes src/Wolfgang.Hawsey.UI.Maui.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-09-30T10:38:23-04:00",
          "tree_id": "c0973caf7a53a2a2f547d207e35ccc9e24c029f6",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/a77e774fa9492cbd1a8088ef9d3552f204b71faa"
        },
        "date": 1790779182354,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 558.7125221888224,
            "unit": "ns",
            "range": "± 4.944845836141184"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 95.65185966094334,
            "unit": "ns",
            "range": "± 1.9556645199213616"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 288.50426657994586,
            "unit": "ns",
            "range": "± 1.8018507231478469"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 385235.53125,
            "unit": "ns",
            "range": "± 3847.9186272541947"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "1047ebee7a9595e8644563207fbd1614fe47357c",
          "message": "docs(engine): give the NuGet package its own readme (#936)\n\nv0.1.0 went to nuget.org with no readme (the push warned \"Readme\nmissing\"), so its page is blank. The package gets src/.../README.md:\nwhat the engine is, GameSession / GameEngine / GameRunner samples, a\nshort rules summary and links. It is not the repository README, which\ncovers the apps, CI and the template and uses repo-relative links that\nbreak on nuget.org. The csproj also gains PackageProjectUrl and\nPackageTags. The repository README stops saying the package is\nunpublished.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-09-30T13:14:50-04:00",
          "tree_id": "9bb99ed5bc6ff19bb563e8939db81ffeb8a88304",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/1047ebee7a9595e8644563207fbd1614fe47357c"
        },
        "date": 1790788558045,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 472.1004063288371,
            "unit": "ns",
            "range": "± 2.9656715920665997"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 59.50312799215317,
            "unit": "ns",
            "range": "± 0.19839104821953954"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 200.13665334383646,
            "unit": "ns",
            "range": "± 0.3457963312479402"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 241068.83650716147,
            "unit": "ns",
            "range": "± 2704.348361714831"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "6d67920fc8a0e702f67badc6447fda3726d8839b",
          "message": "Bump the dotnet-dependencies group with 8 updates (#950)\n\nBumps coverlet.collector from 10.0.1 to 10.1.0\nBumps jetbrains.resharper.globaltools from 2026.2.2 to 2026.2.3.1\nBumps Meziantou.Analyzer from 3.0.290 to 3.0.294\nBumps Microsoft.AspNetCore.Components.Web from 10.0.0 to 10.0.12\nBumps Microsoft.AspNetCore.Components.WebAssembly from 10.0.0 to 10.0.12\nBumps Microsoft.AspNetCore.Components.WebAssembly.DevServer from 10.0.0 to 10.0.12\nBumps microsoft.cst.devskim.cli from 1.0.90 to 1.0.100\nBumps SonarAnalyzer.CSharp from 10.34.0.3385 to 10.35.0.4138\n\n---\nupdated-dependencies:\n- dependency-name: coverlet.collector\n  dependency-version: 10.1.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: coverlet.collector\n  dependency-version: 10.1.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: jetbrains.resharper.globaltools\n  dependency-version: 2026.2.3.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.294\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.Web\n  dependency-version: 10.0.12\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.WebAssembly\n  dependency-version: 10.0.12\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.WebAssembly.DevServer\n  dependency-version: 10.0.12\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: microsoft.cst.devskim.cli\n  dependency-version: 1.0.100\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: SonarAnalyzer.CSharp\n  dependency-version: 10.35.0.4138\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>\nCo-authored-by: Chris Wolfgang <210299580+Chris-Wolfgang@users.noreply.github.com>",
          "timestamp": "2026-10-04T19:30:31-04:00",
          "tree_id": "e260f5f982dad7177ea9a78cab01a70de751a147",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/6d67920fc8a0e702f67badc6447fda3726d8839b"
        },
        "date": 1791156698217,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 566.2644271850586,
            "unit": "ns",
            "range": "± 0.922463329546992"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 74.88915232817332,
            "unit": "ns",
            "range": "± 0.2468984095134897"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 249.02357784907022,
            "unit": "ns",
            "range": "± 1.0823288924679006"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 442573.40380859375,
            "unit": "ns",
            "range": "± 457.72083172273005"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "47bebf17056611e2e2c9be2e3fe06b75f75cab80",
          "message": "Bump the dotnet-dependencies group with 8 updates (#996)\n\nBumps cyclonedx from 6.2.0 to 6.3.1\nBumps FsCheck.Xunit from 3.4.0 to 3.5.0\nBumps Meziantou.Analyzer from 3.0.297 to 3.0.303\nBumps Microsoft.AspNetCore.Components.Web from 10.0.12 to 10.0.13\nBumps Microsoft.AspNetCore.Components.WebAssembly from 10.0.12 to 10.0.13\nBumps Microsoft.AspNetCore.Components.WebAssembly.DevServer from 10.0.12 to 10.0.13\nBumps Microsoft.SourceLink.GitHub from 10.0.401 to 10.0.402\nBumps Microsoft.VisualStudio.Threading.Analyzers from 18.7.23 to 18.12.1\n\n---\nupdated-dependencies:\n- dependency-name: cyclonedx\n  dependency-version: 6.3.1\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: FsCheck.Xunit\n  dependency-version: 3.5.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.303\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.Web\n  dependency-version: 10.0.13\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.WebAssembly\n  dependency-version: 10.0.13\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.WebAssembly.DevServer\n  dependency-version: 10.0.13\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.SourceLink.GitHub\n  dependency-version: 10.0.402\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.VisualStudio.Threading.Analyzers\n  dependency-version: 18.12.1\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>",
          "timestamp": "2026-10-18T20:14:10-04:00",
          "tree_id": "c2157208e25fce9a0caafc0f7e3f5050f2529af5",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/47bebf17056611e2e2c9be2e3fe06b75f75cab80"
        },
        "date": 1792368927752,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 554.4286193847656,
            "unit": "ns",
            "range": "± 3.4385079218888204"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 91.18012611071269,
            "unit": "ns",
            "range": "± 0.08456875909705427"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 300.0522295633952,
            "unit": "ns",
            "range": "± 3.394366122407741"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 375716.2360026042,
            "unit": "ns",
            "range": "± 3803.182138553726"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "b3bf1415bb6c3e0ee837bea6ceb2267f7101089a",
          "message": "build(deps): bump ASP.NET Core to 10.0.14 and FsCheck.Xunit to 3.6.0 (non-protected half of #1028) (#1034)\n\n- Microsoft.AspNetCore.Components.WebAssembly / .DevServer 10.0.13 -> 10.0.14 (UI.Blazor)\n- Microsoft.AspNetCore.Components.Web 10.0.13 -> 10.0.14 (UI.Shared)\n- FsCheck.Xunit 3.5.0 -> 3.6.0 (Engine.Tests.Unit)\n- changelog/unreleased fragment (type: internal)\n\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-02T13:38:23-05:00",
          "tree_id": "71765e5dade9e13965f0dec370a450c22cd4d29d",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/b3bf1415bb6c3e0ee837bea6ceb2267f7101089a"
        },
        "date": 1793645623198,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 369.0159918467204,
            "unit": "ns",
            "range": "± 5.685552358944154"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 36.2522241572539,
            "unit": "ns",
            "range": "± 0.18415315657457973"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 137.3709487915039,
            "unit": "ns",
            "range": "± 1.8708449525732236"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 162950.89778645834,
            "unit": "ns",
            "range": "± 1037.7718261728162"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "988361d88090be05e6416761a0c99c2a208f9873",
          "message": "chore: drop issue-number references from code comments and project files (#1007) (#1010)\n\nA comment states the rule; the incident that led to it lives in the commit\nmessage and PR body. Each parenthesised issue number is removed, and where the\nsentence relied on it the reason is kept in words. No code changes.\n\nHawsey.slnx.DotSettings is left alone: it is template-synced, so the change\nbelongs in repo-template first.\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-04T16:20:06-05:00",
          "tree_id": "90c79bb57d81a85daf216deca142c2aa512aca7a",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/988361d88090be05e6416761a0c99c2a208f9873"
        },
        "date": 1793827286702,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 548.654569307963,
            "unit": "ns",
            "range": "± 3.1794588557565584"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 92.9927312930425,
            "unit": "ns",
            "range": "± 1.7357768097020958"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 285.4967101414998,
            "unit": "ns",
            "range": "± 1.2594831794680903"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 380261.52913411456,
            "unit": "ns",
            "range": "± 1432.2590744472463"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "b24016862328e8b818d2b429c84150d6fd05070c",
          "message": "chore: project-file hygiene (#1006, 1/2) (#1017)\n\n* chore: drop issue-number references from code comments and project files (#1007)\n\nA comment states the rule; the incident that led to it lives in the commit\nmessage and PR body. Each parenthesised issue number is removed, and where the\nsentence relied on it the reason is kept in words. No code changes.\n\nHawsey.slnx.DotSettings is left alone: it is template-synced, so the change\nbelongs in repo-template first.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* chore: project-file hygiene (#1006)\n\n- Engine tests: xunit.runner.visualstudio 3.0.1 on net8.0+, and 2.8.2 capped\n  with allowedVersions=\"(,3.0.0)\" on net462-net481, net6.0 and net7.0, so a\n  Dependabot bump cannot move those slots to a runner that drops them\n  (netcoreapp3.1/net5.0 keep 2.4.5, capped below 2.5.0).\n- Engine csproj: drop <Authors>, which Directory.Build.props already sets; add\n  <RepositoryUrl>, which Directory.Build.props leaves to each src project.\n- UI.Blazor / UI.Shared csproj: drop <Authors> and the year-less <Copyright>\n  that overrode the year-stamped value from Directory.Build.props.\n- Remove src/, tests/, benchmarks/ and examples/.gitkeep: each directory has\n  held real projects since 0.1.0.\n- CHANGELOG.md: add the Keep a Changelog link references for [Unreleased]\n  and [0.1.0].\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-04T21:38:00-05:00",
          "tree_id": "956a31deb01cd53d666a6bffa07fa97242e2acb7",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/b24016862328e8b818d2b429c84150d6fd05070c"
        },
        "date": 1793846375778,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 474.31538009643555,
            "unit": "ns",
            "range": "± 1.5617500315157482"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 59.93132162094116,
            "unit": "ns",
            "range": "± 0.19521999246107172"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 218.41302820046744,
            "unit": "ns",
            "range": "± 4.044812566540248"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 253252.71940104166,
            "unit": "ns",
            "range": "± 3555.334536816175"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "9e727755424343efdb1397b50cc836cf87743599",
          "message": "test: Method_when_condition names and formatting from CLAUDE.md (#1008) (#1020)\n\n* test: formatting drift from CLAUDE.md (#1008)\n\n- No leading blank line in eleven test files.\n- TestPlayerStrategy: multi-line parameter lists with the parentheses on their\n  own lines.\n- GameEngineTests: `new()` for the engine field; the nested loops that looked\n  for a card outside the bidder's hand become\n  Deck.CreatePinochleDeck().First(c => !bidderHand.Contains(c)), as the same\n  file already does elsewhere.\n- TrickTests: the two out-of-range constructor checks become a [Theory] with\n  InlineData(1) and InlineData(5).\n- SimpleAiStrategyBiddingAndLeadTests: the \"beats a lower high bid and passes\n  otherwise\" [Fact] is split into one test per case.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* test: name every test Method_when_condition_expected_result (#1008)\n\n146 test methods used sentence names or omitted the condition. Each is\nrenamed to the CLAUDE.md pattern, naming the member under test first; no\ntest body changes. The Coyote csproj comment that names one of them follows.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-04T22:03:28-05:00",
          "tree_id": "9e7929f631423916df5c92300ea0e9f6c4a934c6",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/9e727755424343efdb1397b50cc836cf87743599"
        },
        "date": 1793847889738,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 556.9026981989542,
            "unit": "ns",
            "range": "± 1.9493762062022504"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 95.94861276944478,
            "unit": "ns",
            "range": "± 0.6009977447780506"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 291.50137519836426,
            "unit": "ns",
            "range": "± 0.9264265660578347"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 395752.3030598958,
            "unit": "ns",
            "range": "± 201.79068162437298"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "1a0994574a220078ebcd3f5191f6181df86107e6",
          "message": "fix(engine): PerformHawseyExchange refuses invalid cards; name the Hawsey score (#1004) (#1011)\n\nGameSession.PerformHawseyExchange checked only the phase and the bidder, so a\nwrong count or a card not held reached GameEngine.ExchangeHawseyCards and threw\nInvalidOperationException. Every other human move refuses with false. It now\nreturns false, and changes nothing, unless both arrays are two cards the right\nplayer holds (the same Holds check PerformHumanHawseyExchange uses); a null\narray still throws ArgumentNullException, as for PerformHumanHawseyExchange.\n\nGameState.TricksPerRound (12) and GameState.HawseyBidAmount (24) replace the\nliterals in GameEngine and RoundScore, so a UI can read them too.\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-05T08:22:42-05:00",
          "tree_id": "5e4927fd577c1bc5a8e66d6d8b81c1051ea903af",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/1a0994574a220078ebcd3f5191f6181df86107e6"
        },
        "date": 1793885037601,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 550.3775625228882,
            "unit": "ns",
            "range": "± 1.5728595598461441"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 86.00299276908238,
            "unit": "ns",
            "range": "± 1.1332355762431563"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 278.89576721191406,
            "unit": "ns",
            "range": "± 0.28523592942472265"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 460002.0006510417,
            "unit": "ns",
            "range": "± 6049.479665283507"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "8e33d89dbb417e9da981f42b7521098c9303c4ba",
          "message": "fix(ui): read the bid range and Hawsey score from the engine (#1004, 2/2) (#1012)\n\n* fix(engine): PerformHawseyExchange refuses invalid cards; name the Hawsey score (#1004)\n\nGameSession.PerformHawseyExchange checked only the phase and the bidder, so a\nwrong count or a card not held reached GameEngine.ExchangeHawseyCards and threw\nInvalidOperationException. Every other human move refuses with false. It now\nreturns false, and changes nothing, unless both arrays are two cards the right\nplayer holds (the same Holds check PerformHumanHawseyExchange uses); a null\narray still throws ArgumentNullException, as for PerformHumanHawseyExchange.\n\nGameState.TricksPerRound (12) and GameState.HawseyBidAmount (24) replace the\nliterals in GameEngine and RoundScore, so a UI can read them too.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* fix(ui): read the bid range and Hawsey score from the engine (#1004)\n\n- The bid picker stopped at 11 while the engine accepts a number bid up to\n  GameState.MaximumBid (12); it now runs to GameState.MaximumBid.\n- The no-state fallback minimum is HouseRules.Default.MinimumBid, not 6.\n- \"Hawsey (24)\" is built once from GameState.HawseyBidAmount.\n- OnCardClickAsync no longer scans the legal plays before PlayHumanCard,\n  which already checks the turn and the card once and returns false.\n- The dead `|| hand is null` after TryGetValue on a non-nullable List is gone.\n- index.html drops user-scalable=no, which blocked pinch-zoom (WCAG 1.4.4).\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-05T08:55:22-05:00",
          "tree_id": "10d245df7d0eabfe51e9c13d7708114a7286b4c6",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/8e33d89dbb417e9da981f42b7521098c9303c4ba"
        },
        "date": 1793887197363,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 480.185866355896,
            "unit": "ns",
            "range": "± 3.6520236445631697"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 62.02043652534485,
            "unit": "ns",
            "range": "± 0.39932449689509936"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 206.71052730083466,
            "unit": "ns",
            "range": "± 0.4342447823192027"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 263873.685546875,
            "unit": "ns",
            "range": "± 1097.6543347565039"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "0c1b0701625b27eb0d6b9cd932b57007da15a4b6",
          "message": "docs(engine): declare thrown exceptions and document GameState's parameters (#1003) (#1013)\n\n* fix(ui): read the bid range and Hawsey score from the engine (#1004, 2/2) (#1012)\n\n* fix(engine): PerformHawseyExchange refuses invalid cards; name the Hawsey score (#1004)\n\nGameSession.PerformHawseyExchange checked only the phase and the bidder, so a\nwrong count or a card not held reached GameEngine.ExchangeHawseyCards and threw\nInvalidOperationException. Every other human move refuses with false. It now\nreturns false, and changes nothing, unless both arrays are two cards the right\nplayer holds (the same Holds check PerformHumanHawseyExchange uses); a null\narray still throws ArgumentNullException, as for PerformHumanHawseyExchange.\n\nGameState.TricksPerRound (12) and GameState.HawseyBidAmount (24) replace the\nliterals in GameEngine and RoundScore, so a UI can read them too.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* fix(ui): read the bid range and Hawsey score from the engine (#1004)\n\n- The bid picker stopped at 11 while the engine accepts a number bid up to\n  GameState.MaximumBid (12); it now runs to GameState.MaximumBid.\n- The no-state fallback minimum is HouseRules.Default.MinimumBid, not 6.\n- \"Hawsey (24)\" is built once from GameState.HawseyBidAmount.\n- OnCardClickAsync no longer scans the legal plays before PlayHumanCard,\n  which already checks the turn and the card once and returns false.\n- The dead `|| hand is null` after TryGetValue on a non-nullable List is gone.\n- index.html drops user-scalable=no, which blocked pinch-zoom (WCAG 1.4.4).\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>\n\n* docs(engine): declare thrown exceptions and document GameState's parameters (#1003)\n\n- GameEngine: PlaceBid, SelectTrump, ExchangeHawseyCards, PlayCard and\n  StartNextRound throw ArgumentNullException for a null state (ValidatePhase);\n  SelectTrump also documents the wrong-phase InvalidOperationException.\n- Trick constructor: ArgumentOutOfRangeException for expectedPlays outside 2..4.\n- GameState constructor: a <param> for each of its 18 parameters.\n- GameSession.SelectTrump: <param>, <returns> and the ArgumentOutOfRangeException\n  for an undefined Suit. AdvanceAiBiddingAsync, HandleTrumpSelectionAsync,\n  HandleHawseyExchangeAsync and AdvanceAiPlaysAsync get a <returns> that states\n  the false case. (PerformHawseyExchange's summary was fixed with its behaviour.)\n- GameOverEventArgs / TrickCompletedEventArgs: no leading blank line, three\n  blank lines between members; WaitingFor: no trailing comma on GameOver.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-05T10:47:21-05:00",
          "tree_id": "bc0db826cebcb4c82ae471c4145af2e8279b0366",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/0c1b0701625b27eb0d6b9cd932b57007da15a4b6"
        },
        "date": 1793893721762,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 479.0613276163737,
            "unit": "ns",
            "range": "± 3.697176076166451"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 61.077854335308075,
            "unit": "ns",
            "range": "± 0.307407995099793"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 213.5127727588018,
            "unit": "ns",
            "range": "± 5.0609742397846125"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 252150.13134765625,
            "unit": "ns",
            "range": "± 2061.1220655943243"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "991da98a857b2dbdfdc31a760fcb299d72b2ae53",
          "message": "refactor(engine): small simplifications from the code review (#1005) (#1016)\n\n- GameEngine: PlaysPerTrick (4) and PlaysPerHawseyTrick (3) name the trick\n  sizes that were a local and two literals.\n- Deck.Shuffle copies its input with ToArray() instead of an index loop.\n- BidAction.NumberBid has value equality (IEquatable<NumberBid>, Equals,\n  GetHashCode on Amount), so PlacedBid records compare by value; the AI test\n  helper that worked around it now compares bids directly.\n- GameEngine / GameState: the type-level SuppressMessage uses the repo's\n  multi-line argument layout and a using directive instead of the fully\n  qualified name.\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-05T11:26:34-05:00",
          "tree_id": "a58137cb56372882813ff02dae645adfadf790a9",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/991da98a857b2dbdfdc31a760fcb299d72b2ae53"
        },
        "date": 1793896088713,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 497.40381177266437,
            "unit": "ns",
            "range": "± 2.893688110224067"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 92.6764400601387,
            "unit": "ns",
            "range": "± 1.0433605271429287"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 278.18347517649335,
            "unit": "ns",
            "range": "± 1.4908661518323598"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 381900.8229166667,
            "unit": "ns",
            "range": "± 2721.6650261623245"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 521336.7529296875,
            "unit": "ns",
            "range": "± 1694.25273926564"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "7a35852501cb377d8b73f6da27f2972077018025",
          "message": "docs: describe main as it is: Blazor app, dev/maui branch, published package (#1002) (#1021)\n\n* chore: drop issue-number references from code comments and project files (#1007)\n\nA comment states the rule; the incident that led to it lives in the commit\nmessage and PR body. Each parenthesised issue number is removed, and where the\nsentence relied on it the reason is kept in words. No code changes.\n\nHawsey.slnx.DotSettings is left alone: it is template-synced, so the change\nbelongs in repo-template first.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* chore: project-file hygiene (#1006)\n\n- Engine tests: xunit.runner.visualstudio 3.0.1 on net8.0+, and 2.8.2 capped\n  with allowedVersions=\"(,3.0.0)\" on net462-net481, net6.0 and net7.0, so a\n  Dependabot bump cannot move those slots to a runner that drops them\n  (netcoreapp3.1/net5.0 keep 2.4.5, capped below 2.5.0).\n- Engine csproj: drop <Authors>, which Directory.Build.props already sets; add\n  <RepositoryUrl>, which Directory.Build.props leaves to each src project.\n- UI.Blazor / UI.Shared csproj: drop <Authors> and the year-less <Copyright>\n  that overrode the year-stamped value from Directory.Build.props.\n- Remove src/, tests/, benchmarks/ and examples/.gitkeep: each directory has\n  held real projects since 0.1.0.\n- CHANGELOG.md: add the Keep a Changelog link references for [Unreleased]\n  and [0.1.0].\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* chore: rename the Coyote test project to Wolfgang.Hawsey.Engine.Tests.Concurrency (#1006)\n\ntests/Wolfgang.Hawsey.UI.Maui.Tests.Concurrency tests only the engine's\nGameSession, and the MAUI app is not on main. The project, its folder and\nnamespace become Wolfgang.Hawsey.Engine.Tests.Concurrency; Hawsey.slnx,\nREADME.md, .github/copilot-instructions.md and two comments follow.\n\ncoyote.yaml builds and tests the project by path; it is a protected file and\nchanges in its own PR, to merge together with this one.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n* docs: describe main as it is: Blazor app, dev/maui branch, published package (#1002)\n\n- README links the MAUI branch as dev/maui (the\n  feature/maui link 404s), and no longer say the package is unpublished.\n- copilot-instructions: the project table lists the Blazor projects instead\n  of the MAUI ones; no workload prerequisite; the workflow list names\n  release-apps.yaml instead of a MAUI build.\n- getting-started.md / docfx index.md: drop the \"not published yet\" text;\n  0.1.0 is on nuget.org.\n- SECURITY.md: consumers and package coordinates reflect the published package\n  and the Blazor app.\n- CONTRIBUTING.md: no MAUI workload prerequisite.\n- TEMPLATE-DRIFT.md: the timeouts are history from the MAUI app being on main;\n  docfx row reason; Hawsey-only workflows list release-apps.yaml, not\n  maui-build.yaml.\n- THREAT-MODEL.md: GameService -> GameSession. adr/index.md: next is 0008.\n- RELEASE-WORKFLOW-SETUP.md / STACKED-PRS.md: say Hawsey has no\n  Setup-BranchRuleset.ps1 (Fix-BranchRuleset.ps1 calls it).\n- Blazor Program.cs, Index.razor, both UI csproj comments: no \"like the MAUI\n  app\" for an app not on this branch. AssemblyInfo keeps the MAUI tests'\n  InternalsVisibleTo (the project lives on dev/maui) and says why.\n\nCo-Authored-By: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>",
          "timestamp": "2026-11-05T13:11:39-05:00",
          "tree_id": "66a2b2296e111512b0b1f1768bb231bb0e40ee74",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/7a35852501cb377d8b73f6da27f2972077018025"
        },
        "date": 1793902373143,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 366.6107903321584,
            "unit": "ns",
            "range": "± 7.258069623634749"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 38.397520899772644,
            "unit": "ns",
            "range": "± 0.31086917612276255"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 165.97873870531717,
            "unit": "ns",
            "range": "± 1.9998473984352203"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 180854.59505208334,
            "unit": "ns",
            "range": "± 15877.980537289319"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 232354.30078125,
            "unit": "ns",
            "range": "± 1194.5417838485291"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "598cfc2673a229017e0418488bf27a79f0588d18",
          "message": "fix: clear the two InspectCode alerts from the review merges (#1057)\n\nGameEngine: new Trick(trumpSuit, PlaysPerTrick) passed 4, the parameter's own\ndefault (RedundantArgumentDefaultValue). PlaysPerTrick stays: the play check\nstill uses it.\n\nBidActionTests: bid.Equals(PassBid.Instance) tests Equals(object) with another\nkind of bid on purpose, which InspectCode reads as a suspicious comparison.\nHolding it in an object local states that intent with no suppression.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-05T16:11:36-05:00",
          "tree_id": "7cdc66258580692aaa60318316fd7faf23a0cb46",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/598cfc2673a229017e0418488bf27a79f0588d18"
        },
        "date": 1793913180648,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 506.7816054026286,
            "unit": "ns",
            "range": "± 3.8040033372039854"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 92.79677172501881,
            "unit": "ns",
            "range": "± 1.7591784799297858"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 297.8698310852051,
            "unit": "ns",
            "range": "± 7.275568232154656"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 383854.69449869794,
            "unit": "ns",
            "range": "± 9069.484160259637"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 527226.330078125,
            "unit": "ns",
            "range": "± 7185.142297039879"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "3f2b9da9d612f87b8d4c055684bc28f651db2b3c",
          "message": "refactor(engine)!: seal GameSession and SimpleAiStrategy (#1063)\n\nNeither class is designed for inheritance: they have no virtual or protected\nmembers, and nothing in the repo derives from them. An AI is customised by\nimplementing IPlayerStrategy, and the test double PassingAi wraps\nSimpleAiStrategy.\n\nSealing breaks anyone deriving from the published 0.1.0 types, so the\nchangelog fragment records it as breaking.\n\nCloses #1059\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-06T09:49:33-05:00",
          "tree_id": "4f28499bc28cbe47ee7b19681e393169f58193ec",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/3f2b9da9d612f87b8d4c055684bc28f651db2b3c"
        },
        "date": 1793976659224,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 435.0848711331685,
            "unit": "ns",
            "range": "± 0.40099228822396166"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 60.87880527973175,
            "unit": "ns",
            "range": "± 0.46914056424474676"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 205.90436704953513,
            "unit": "ns",
            "range": "± 0.5466772894485331"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 260776.57779947916,
            "unit": "ns",
            "range": "± 463.9807491636344"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 349824.14046223956,
            "unit": "ns",
            "range": "± 8049.528772521267"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "5a8519dcc7e541c649b9e10195b0f2074f5c57bb",
          "message": "test(blazor): add bUnit tests for the game page (#1068)\n\nThe Blazor app's game page had no tests. These run it against a real GameSession,\nunpaced and seeded through the engine's internal constructor, so the engine gets\none more InternalsVisibleTo. They click what a player clicks and read what a\nplayer sees: bidding, trump, the Hawsey exchange, card play, dragging, the game\nlog, round and game summaries, and a New Game during an AI pause.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-06T16:28:04-05:00",
          "tree_id": "63a6f3cf72b2dc18b410c703806331ced70d90da",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/5a8519dcc7e541c649b9e10195b0f2074f5c57bb"
        },
        "date": 1794000558577,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 423.6551574071248,
            "unit": "ns",
            "range": "± 0.24095421079519858"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 59.3545631368955,
            "unit": "ns",
            "range": "± 0.2661916517834322"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 201.21662966410318,
            "unit": "ns",
            "range": "± 0.7753148322781569"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 248303.38916015625,
            "unit": "ns",
            "range": "± 1362.8135413366415"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 352870.61181640625,
            "unit": "ns",
            "range": "± 1061.4212492468291"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "4eb21c88a1e2b3d111eabf8712dc3d2a49d377cc",
          "message": "fix(blazor): let the Hawsey exchange discard both copies of a card (#1069)\n\n* fix(blazor): let the Hawsey exchange discard both copies of a card\n\nThe page tracked the discard selection by card value, and a pinochle deck has two\nequal copies of every card: selecting one marked both, and clicking the second\ndeselected the first. It now tracks positions in the displayed hand, as the MAUI\napp does, and moves them when a card is dragged during the exchange.\n\nCloses #1067\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* test(blazor): make the drag cases actually move the selected card\n\nRemoving the position update on drag failed only one of the first version's cases,\nbecause their positions didn't match their labels. Each rule in IndexAfterMove now\nhas a case that fails without it.\n\nRefs #1067\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-06T19:32:59-05:00",
          "tree_id": "53bea38257c4cbe1bda70df41e6ded7db5a22770",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/4eb21c88a1e2b3d111eabf8712dc3d2a49d377cc"
        },
        "date": 1794011649356,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 434.30875794092816,
            "unit": "ns",
            "range": "± 0.4000123038512061"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 58.988550543785095,
            "unit": "ns",
            "range": "± 0.26161060572826494"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 202.1049883365631,
            "unit": "ns",
            "range": "± 0.22367846841987168"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 255782.3614908854,
            "unit": "ns",
            "range": "± 1958.805341503221"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 331794.26774088544,
            "unit": "ns",
            "range": "± 589.8738749431991"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "a613f53b8dd42194af29ae3108fdb144cb895a13",
          "message": "build(deps): bump the github-actions group with 4 updates (#1075)\n\nBumps the github-actions group with 4 updates: [github/codeql-action/upload-sarif](https://github.com/github/codeql-action), [actions/setup-dotnet](https://github.com/actions/setup-dotnet), [github/codeql-action/init](https://github.com/github/codeql-action) and [github/codeql-action/analyze](https://github.com/github/codeql-action).\n\n\nUpdates `github/codeql-action/upload-sarif` from 4.39.1 to 4.39.3\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...33d7b85da1a04171e211befe2c739303b9a4c066)\n\nUpdates `actions/setup-dotnet` from 6.0.0 to 6.1.0\n- [Release notes](https://github.com/actions/setup-dotnet/releases)\n- [Commits](https://github.com/actions/setup-dotnet/compare/a98b56852c35b8e3190ac28c8c2271da59106c68...0f4a354dd5547a28c70b7853dbd95d5b67886e73)\n\nUpdates `github/codeql-action/init` from 4.39.1 to 4.39.3\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...33d7b85da1a04171e211befe2c739303b9a4c066)\n\nUpdates `github/codeql-action/analyze` from 4.39.1 to 4.39.3\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...33d7b85da1a04171e211befe2c739303b9a4c066)\n\n---\nupdated-dependencies:\n- dependency-name: github/codeql-action/upload-sarif\n  dependency-version: 4.39.3\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n- dependency-name: actions/setup-dotnet\n  dependency-version: 6.1.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: github-actions\n- dependency-name: github/codeql-action/init\n  dependency-version: 4.39.3\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n- dependency-name: github/codeql-action/analyze\n  dependency-version: 4.39.3\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>\nCo-authored-by: Chris Wolfgang <210299580+Chris-Wolfgang@users.noreply.github.com>",
          "timestamp": "2026-11-07T20:37:35-05:00",
          "tree_id": "26ee44c12b2cd3906b2ae5db9647184091e82c83",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/a613f53b8dd42194af29ae3108fdb144cb895a13"
        },
        "date": 1794102466755,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 556.0760014851888,
            "unit": "ns",
            "range": "± 2.6685863537735623"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 78.02099837859471,
            "unit": "ns",
            "range": "± 1.0275008066701066"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 264.383563041687,
            "unit": "ns",
            "range": "± 1.641021570129919"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 351923.271484375,
            "unit": "ns",
            "range": "± 2681.012122217938"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 460042.09554036456,
            "unit": "ns",
            "range": "± 8404.136184126384"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "469be701357c5832e0bb241cfd2d696c0912ba02",
          "message": "fix(engine)!: the top number bid is 11; all twelve tricks is the Hawsey bid (#1092)\n\nGameState.MaximumBid was 12, so the engine accepted a number bid for all twelve\ntricks and the Blazor page offered \"Bid 12\", while the MAUI app stopped at 11 and\nSimpleAiStrategy never bids above 11. Bidding all twelve is what the Hawsey bid is\nfor, so MaximumBid is now 11 and PlaceBid refuses 12. The Blazor page reads the\nconstant, so it stops at 11 with no change of its own.\n\nRefs #1079\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-08T16:16:09-05:00",
          "tree_id": "a1cc7c503c93606e1b0335847d3e0803f000e733",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/469be701357c5832e0bb241cfd2d696c0912ba02"
        },
        "date": 1794172649444,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 440.2407925923665,
            "unit": "ns",
            "range": "± 0.2892719928366245"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 63.78591559330622,
            "unit": "ns",
            "range": "± 1.486981026836264"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 204.76422810554504,
            "unit": "ns",
            "range": "± 0.8074063192590987"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 282935.10856119794,
            "unit": "ns",
            "range": "± 2967.234172464235"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 375947.65380859375,
            "unit": "ns",
            "range": "± 2936.2565054073593"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "a98b31dc47b976b1b179cb746ddd0d0be06cec2c",
          "message": "test(blazor): add Wolfgang.Hawsey.UI.Blazor.Tests.Unit (#1124)\n\n* test(coverage): allow [ExcludeFromCodeCoverage] on the Blazor host's Main (#1122)\n\nComment-only change to coverlet.runsettings: the WebAssembly host's\nProgram.Main creates and runs the host and throws outside a browser, so\nit joins infrastructure detection as the second allowed exclusion.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* test(blazor): add Wolfgang.Hawsey.UI.Blazor.Tests.Unit (#1122)\n\nMove the host's root components and GameSession registration out of\nProgram.cs into HawseyHost.Configure, and test it plus App.razor's\nrouting (the game page in MainLayout at /, NotFound for an unknown\naddress) with bUnit. Program.Main keeps only the browser-only create,\nconfigure and run, marked [ExcludeFromCodeCoverage].\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-10T18:45:06-05:00",
          "tree_id": "6b54f2725720ea61f839d7d6405ef7ff813b6831",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/a98b31dc47b976b1b179cb746ddd0d0be06cec2c"
        },
        "date": 1794354549842,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 346.5290387471517,
            "unit": "ns",
            "range": "± 3.7697583541759436"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 37.728287855784096,
            "unit": "ns",
            "range": "± 0.08871399726585168"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 138.50928982098898,
            "unit": "ns",
            "range": "± 0.8608959910783697"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 176987.50773111978,
            "unit": "ns",
            "range": "± 2711.16062590174"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 221390.2775065104,
            "unit": "ns",
            "range": "± 3246.8255214966493"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "c784506eb5a5cfbd92574780f1eae44a42c0a50f",
          "message": "ci: install the .NET 11.0.x SDK and keep net11.0 in every test stage (#1129)\n\nPorts repo-template#831 to Hawsey: 11.0.x beside 10.0.x in every\nactions/setup-dotnet step (including the Hawsey-only aot-smoke, coyote,\nfuzz, differential, reproducible-build, pr-benchmarks and release-apps\nsteps and the ARM64 stages), and 11\\.0 in the pr.yaml TFM filters and\nthe build-pr.ps1 Windows mirror.\n\nRefs #1121\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-14T09:05:16-05:00",
          "tree_id": "50f97366cdfd51fb2f0e57bc4944c68ea86776d0",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/c784506eb5a5cfbd92574780f1eae44a42c0a50f"
        },
        "date": 1794665562615,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 386.48707389831543,
            "unit": "ns",
            "range": "± 3.7690212076594447"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 40.71894290049871,
            "unit": "ns",
            "range": "± 0.6069904265770407"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 163.54888900121054,
            "unit": "ns",
            "range": "± 2.0965082598027953"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 199914.95768229166,
            "unit": "ns",
            "range": "± 816.4798887169645"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 251920.99641927084,
            "unit": "ns",
            "range": "± 10137.622462498939"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "49699333+dependabot[bot]@users.noreply.github.com",
            "name": "dependabot[bot]",
            "username": "dependabot[bot]"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "914a1acedcba662d99661c516282c2cdbf8c0976",
          "message": "Bump the dotnet-dependencies group with 12 updates (#1131)\n\nBumps bunit from 2.14.0 to 2.15.2\nBumps dotnet-reportgenerator-globaltool from 5.5.12 to 5.6.0\nBumps dotnet-stryker from 5.0.0 to 5.1.0\nBumps jetbrains.resharper.globaltools from 2026.2.4.1 to 2026.3.0\nBumps Meziantou.Analyzer from 3.0.321 to 3.0.340\nBumps Microsoft.AspNetCore.Components.Web from 10.0.14 to 10.0.15\nBumps Microsoft.AspNetCore.Components.WebAssembly from 10.0.14 to 10.0.15\nBumps Microsoft.AspNetCore.Components.WebAssembly.DevServer from 10.0.14 to 11.0.0\nBumps microsoft.cst.devskim.cli from 1.0.100 to 1.0.103\nBumps Microsoft.SourceLink.GitHub from 10.0.403 to 11.0.100\nBumps PolySharp from 1.16.0 to 1.17.1\nBumps SonarAnalyzer.CSharp from 10.35.0.4138 to 10.36.0.15337\n\n---\nupdated-dependencies:\n- dependency-name: bunit\n  dependency-version: 2.15.2\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: bunit\n  dependency-version: 2.15.2\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: dotnet-reportgenerator-globaltool\n  dependency-version: 5.6.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: dotnet-stryker\n  dependency-version: 5.1.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: jetbrains.resharper.globaltools\n  dependency-version: 2026.3.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.340\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.Web\n  dependency-version: 10.0.15\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.WebAssembly\n  dependency-version: 10.0.15\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.AspNetCore.Components.WebAssembly.DevServer\n  dependency-version: 11.0.0\n  dependency-type: direct:production\n  update-type: version-update:semver-major\n  dependency-group: dotnet-dependencies\n- dependency-name: microsoft.cst.devskim.cli\n  dependency-version: 1.0.103\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.SourceLink.GitHub\n  dependency-version: 11.0.100\n  dependency-type: direct:production\n  update-type: version-update:semver-major\n  dependency-group: dotnet-dependencies\n- dependency-name: PolySharp\n  dependency-version: 1.17.1\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: SonarAnalyzer.CSharp\n  dependency-version: 10.36.0.15337\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>",
          "timestamp": "2026-11-14T14:58:32-05:00",
          "tree_id": "c7756f60afa7221f8e6740d20d2eea7c035c1d9c",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/914a1acedcba662d99661c516282c2cdbf8c0976"
        },
        "date": 1794686393764,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 545.4964056015015,
            "unit": "ns",
            "range": "± 6.18836999011565"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 78.71026198069255,
            "unit": "ns",
            "range": "± 0.2946976882510785"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 240.11785777409872,
            "unit": "ns",
            "range": "± 0.9476093873244826"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 447499.0771484375,
            "unit": "ns",
            "range": "± 1530.0719074566837"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 629093.0919596354,
            "unit": "ns",
            "range": "± 1918.6395117932275"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "369582b5d30166ae73d6cd4df6f5bb30aec36929",
          "message": "build: add net11.0 to the engine and its unit tests, pin SDK 11 (#1121, part 2) (#1130)\n\n* ci: install the .NET 11.0.x SDK and keep net11.0 in every test stage\n\nPorts repo-template#831 to Hawsey: 11.0.x beside 10.0.x in every\nactions/setup-dotnet step (including the Hawsey-only aot-smoke, coyote,\nfuzz, differential, reproducible-build, pr-benchmarks and release-apps\nsteps and the ARM64 stages), and 11\\.0 in the pr.yaml TFM filters and\nthe build-pr.ps1 Windows mirror.\n\nRefs #1121\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* build: add net11.0 to the engine and its unit tests, pin SDK 11\n\n- Wolfgang.Hawsey.Engine: netstandard2.0;net10.0;net11.0\n- Engine unit tests: net11.0 appended (picks up the net8.0+ package slot)\n- global.json: 11.0.100 with latestFeature (latestFeature never crosses\n  a major, so the 10.0.100 pin cannot build net11.0)\n- changelog fragment net11-target.md\n\nRefs #1121\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* build: compile net11.0 against the NuGet targeting pack\n\nSDK 11.0.100 bundles a different build of Microsoft.NETCore.App.Ref on Linux\nand Windows: the facade reference assemblies carry other MVIDs. The IL is\nidentical, but the PDB's referenced-assembly records differ, so the cross-OS\ncompare failed for net11.0 only. Restore now downloads the pack from NuGet,\nwhich is one artifact for every OS. Same fix as IEnumerable-Extensions#653\n(787521b), where the compare went green.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* build: keep the net11.0 targeting-pack block apart from the PolySharp comment\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-14T18:20:33-05:00",
          "tree_id": "6e25809ba23dae57fe2e0f41725c1758982207c3",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/369582b5d30166ae73d6cd4df6f5bb30aec36929"
        },
        "date": 1794698521719,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 489.5241912206014,
            "unit": "ns",
            "range": "± 3.907886688425748"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 89.7288361787796,
            "unit": "ns",
            "range": "± 0.4380306377211771"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 277.8013240496318,
            "unit": "ns",
            "range": "± 2.116296547370897"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 380008.2718098958,
            "unit": "ns",
            "range": "± 1716.3438368117318"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 523703.3616536458,
            "unit": "ns",
            "range": "± 7529.034395300725"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "f5ff1ead50c54c26551ada2b5d8665b803dbec8d",
          "message": "fix: drop unused netstandard2.0 deps, keep Blazor DevServer on 10.0 (#1135) (#1138)\n\nThe engine's netstandard2.0 slot referenced System.Memory and\nMicrosoft.Bcl.HashCode without using either, so both shipped as package\ndependencies. The grouped Dependabot bump lifted the WebAssembly DevServer\nto 11.0.0 beside a net10.0 app; put it back on 10.0.15 and ignore\nsemver-major updates for Microsoft.AspNetCore.*.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-19T16:50:15-05:00",
          "tree_id": "7d1abab3cd2520f87ed41b36740406c78a31cd4e",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/f5ff1ead50c54c26551ada2b5d8665b803dbec8d"
        },
        "date": 1795125282025,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 432.0915452639262,
            "unit": "ns",
            "range": "± 0.9058079024829001"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 60.27670476833979,
            "unit": "ns",
            "range": "± 0.4416843138820411"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 204.94685367743173,
            "unit": "ns",
            "range": "± 0.8294600772575572"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 261800.5880533854,
            "unit": "ns",
            "range": "± 1791.75794673671"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 343333.4641927083,
            "unit": "ns",
            "range": "± 2924.715980008725"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "101e99f61fc4d65804f959e499ba2e213394e2d3",
          "message": "refactor(engine): one source for rule constants, null guards, doc gaps (#1137) (#1139)\n\n- SimpleAiStrategy caps its bid with GameState.MaximumBid instead of its\n  own copy; Deal sizes hands with TricksPerRound and a CardsPerDeal const.\n- New GameState.HawseyExchangeCardCount replaces the literal 2 in the\n  engine, GameSession and the Blazor page.\n- GameState/TrickResult constructors and PlaceHumanBid throw\n  ArgumentNullException; PlaceHumanBid/PlayHumanCard get param/returns docs;\n  GameState's summary names CurrentTrick as read-only too.\n- AotSmoke no longer counts the unexercised-Hawsey check as a failed game.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-19T20:28:24-05:00",
          "tree_id": "76d8e4a667a69ff6108ef5e9ff2c3b375bd2bd26",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/101e99f61fc4d65804f959e499ba2e213394e2d3"
        },
        "date": 1795138331304,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 421.3718099594116,
            "unit": "ns",
            "range": "± 1.7712781646875255"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 58.97468304634094,
            "unit": "ns",
            "range": "± 0.21101796701237038"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 185.12027939160666,
            "unit": "ns",
            "range": "± 0.8821515093693756"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 367836.4108886719,
            "unit": "ns",
            "range": "± 2441.4438590187215"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 504670.07047526044,
            "unit": "ns",
            "range": "± 1732.6618843986228"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "189714e59c355d5ed5c9ea01dd835ca8bc1ef01a",
          "message": "build(engine): turn off implicit usings in the multi-targeted projects (#1137, part 2) (#1140)\n\n* refactor(engine): one source for rule constants, null guards, doc gaps (#1137)\n\n- SimpleAiStrategy caps its bid with GameState.MaximumBid instead of its\n  own copy; Deal sizes hands with TricksPerRound and a CardsPerDeal const.\n- New GameState.HawseyExchangeCardCount replaces the literal 2 in the\n  engine, GameSession and the Blazor page.\n- GameState/TrickResult constructors and PlaceHumanBid throw\n  ArgumentNullException; PlaceHumanBid/PlayHumanCard get param/returns docs;\n  GameState's summary names CurrentTrick as read-only too.\n- AotSmoke no longer counts the unexercised-Hawsey check as a failed game.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* build(engine): turn off implicit usings in the multi-targeted projects (#1137)\n\nThe engine (3 TFMs) and its unit tests (14 TFMs) now write their System.*\nusings out, per the fleet rule for multi-targeted projects. No code change.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-20T08:47:23-05:00",
          "tree_id": "1abff74d0caf3cb4a070b477870fe077a8ced054",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/189714e59c355d5ed5c9ea01dd835ca8bc1ef01a"
        },
        "date": 1795182557177,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 357.02365223566693,
            "unit": "ns",
            "range": "± 4.84072209062937"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 39.22131568193436,
            "unit": "ns",
            "range": "± 0.10261247058760518"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 136.42301003138223,
            "unit": "ns",
            "range": "± 5.093060314895486"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 181689.20475260416,
            "unit": "ns",
            "range": "± 2805.541401401121"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 260025.43294270834,
            "unit": "ns",
            "range": "± 3658.3816795879347"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "6b3fd9840ecb9d7ea08961fc61c6c77df8eaa585",
          "message": "docs: net11.0 target, SDK 11 pin, Blazor host tests and GameSession (#1134) (#1141)\n\nREADME, package readme, docfx pages, CONTRIBUTING and copilot-instructions\nnow list net11.0 and the 11.0 SDK prerequisite, the five-leg test matrix\nreaches net11.0, the project tables gain the Blazor host test project, and\nthe README/introduction name GameSession and its companions. CHANGELOG's\n0.1.0 entry names the dev/maui branch correctly.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-20T09:27:19-05:00",
          "tree_id": "9d65729df07b652676c0b4a19a7bc1459027f2ce",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/6b3fd9840ecb9d7ea08961fc61c6c77df8eaa585"
        },
        "date": 1795185101214,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 487.5304180781047,
            "unit": "ns",
            "range": "± 1.2711670889316022"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 95.17963832616806,
            "unit": "ns",
            "range": "± 0.7977876076246704"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 288.9533888498942,
            "unit": "ns",
            "range": "± 6.9286528708385555"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 385125.82893880206,
            "unit": "ns",
            "range": "± 4398.1925510801975"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 530787.5218098959,
            "unit": "ns",
            "range": "± 1150.7414828344472"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "380ebcbfea773adc6f55ae32102dd45115cfb3b8",
          "message": "fix(blazor): make the game playable by keyboard and screen reader (#1136) (#1142)\n\n* refactor(engine): one source for rule constants, null guards, doc gaps (#1137)\n\n- SimpleAiStrategy caps its bid with GameState.MaximumBid instead of its\n  own copy; Deal sizes hands with TricksPerRound and a CardsPerDeal const.\n- New GameState.HawseyExchangeCardCount replaces the literal 2 in the\n  engine, GameSession and the Blazor page.\n- GameState/TrickResult constructors and PlaceHumanBid throw\n  ArgumentNullException; PlaceHumanBid/PlayHumanCard get param/returns docs;\n  GameState's summary names CurrentTrick as read-only too.\n- AotSmoke no longer counts the unexercised-Hawsey check as a failed game.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* fix(blazor): make the game playable by keyboard and screen reader (#1136)\n\n- Hand cards are role=\"button\" with tabindex, an aria-label naming the\n  card, aria-disabled/aria-pressed, and Enter/Space act as a click.\n- The four pickers are role=\"dialog\" with aria-labelledby (aria-modal on\n  all but the Hawsey exchange, which needs the hand) and take focus once\n  when they open.\n- The status bar is a polite live region; played cards and the dealer\n  puck have text alternatives; the page and not-found page get a\n  visually hidden <h1> for FocusOnNavigate; :focus-visible ring in CSS.\n- 8 bUnit tests cover the new behaviour.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-20T12:57:06-05:00",
          "tree_id": "0f3b88c25d9431864cf4d837fec32235a9035569",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/380ebcbfea773adc6f55ae32102dd45115cfb3b8"
        },
        "date": 1795197633138,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 437.3063669204712,
            "unit": "ns",
            "range": "± 6.487540574134082"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 60.53792532285055,
            "unit": "ns",
            "range": "± 1.7973485365961994"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 207.53892596562704,
            "unit": "ns",
            "range": "± 6.597855965527441"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 258266.29296875,
            "unit": "ns",
            "range": "± 2226.5153767096863"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 351659.80745442706,
            "unit": "ns",
            "range": "± 6169.395161258779"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "f0af93e23dac9c14ed16c2b8ef8e9a5a04d49ab9",
          "message": "chore(engine): mark the equivalent Stryker mutants with disable-once comments (#875) (#1167)\n\n* chore(engine): mark the equivalent Stryker mutants with disable-once comments\n\nEvery survivor left in #875 after the killing tests below this PR is an\nequivalent mutant already classified in docs/MUTATION-TESTING.md\n(ConfigureAwait, the pause guards, the generation counter, null guards\nanother call repeats, the AI's rank ties, CountInHand, the one-legal-card\nand empty-hand shortcuts, bestScore, GameState.Winner's final ternary).\nEach now carries a `// Stryker disable once <Mutator> : <reason>`.\n\nThree expressions held a killed mutant beside the equivalent one, so the\nequivalent comparison or subtraction moves into its own local first\n(LowestCardThatBeats, GetLowestCard, IsSureWinnerWhenLed, OutcomeOf);\nbehaviour is unchanged.\n\nRefs #875\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* docs: record the 2026-12-04 survivor pass in MUTATION-TESTING.md\n\nRefs #875\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-04T13:58:16-05:00",
          "tree_id": "3cfcb576da4fa38ea7e10555ec0109a37b0089dd",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/f0af93e23dac9c14ed16c2b8ef8e9a5a04d49ab9"
        },
        "date": 1796410788059,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 430.2471675872803,
            "unit": "ns",
            "range": "± 3.5633537438787775"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 60.82250032822291,
            "unit": "ns",
            "range": "± 0.18372822903252975"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 210.85222260157266,
            "unit": "ns",
            "range": "± 0.6383174416782977"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 264030.2158203125,
            "unit": "ns",
            "range": "± 2744.044194542148"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 375374.3192545573,
            "unit": "ns",
            "range": "± 3188.2432969551005"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "02310513484041f33458d151755a37f904b3d54c",
          "message": "chore(engine): mark CountInHand's equivalent loop-bound mutant (#875) (#1175)\n\nThe weekly Stryker run on main (run 47616091108, 34f7f07) listed one\nsurvivor: SimpleAiStrategy.cs:344, CountInHand's loop bound i < hand.Count\nbecoming i > hand.Count. The loop then never runs and the count stays 0,\nthe already-accepted removed-increment case, so the for statement gets a\nStryker disable once Equality comment like the rest of the method.\n\nRefs #875\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T10:31:49-05:00",
          "tree_id": "75fac74e88e1b56d93f15c39dec411174411e859",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/02310513484041f33458d151755a37f904b3d54c"
        },
        "date": 1796657598653,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 509.3974157969157,
            "unit": "ns",
            "range": "± 3.9133212587993076"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 83.8058652083079,
            "unit": "ns",
            "range": "± 0.3338752824038604"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 269.77258618672687,
            "unit": "ns",
            "range": "± 1.6270166816527707"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 437863.97542317706,
            "unit": "ns",
            "range": "± 4916.89691928795"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 621140.41015625,
            "unit": "ns",
            "range": "± 1146.0296618869518"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "a6c19afd3f950647a63dc718d93f7d947d1d2a2d",
          "message": "Release v0.2.0 — top bid 11, sealed GameSession, keyboard play, net11.0 (#1176)\n\n* release: v0.2.0\n\nMINOR bump from v0.1.0 under the 0.x release policy. Includes breaking\nchanges: the top number bid is 11 (#1092) and GameSession /\nSimpleAiStrategy are sealed (#1063). Assembles the 25 changelog\nfragments into CHANGELOG.md and bumps <Version> to 0.2.0 in the engine,\nUI.Blazor and UI.Shared csprojs (AssemblyVersion stays pinned at 1.0.0.0\nper ADR 0006).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci: re-run checks with the no-changelog label\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-07T12:43:15-05:00",
          "tree_id": "c4cdc1d33a83814ee7fdc2895906ddb085939338",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/a6c19afd3f950647a63dc718d93f7d947d1d2a2d"
        },
        "date": 1796665484209,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 375.64300775527954,
            "unit": "ns",
            "range": "± 3.920029318468743"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 42.69320613145828,
            "unit": "ns",
            "range": "± 0.601596032369119"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 173.59234054883322,
            "unit": "ns",
            "range": "± 12.535916213921402"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 197606.43969726562,
            "unit": "ns",
            "range": "± 6807.697194897074"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 255991.37060546875,
            "unit": "ns",
            "range": "± 4778.521965392063"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "f551c1e83dba93d949f537b9ae5679db6a221a30",
          "message": "fix(deps): ASP.NET Core 10.0.16 for CVE-2026-136568 (#1181)\n\nMicrosoft.AspNetCore.Components.Web/WebAssembly 10.0.15 pull in\nMicrosoft.Extensions.Validation 10.0.15, which GHSA-rqwp-67g9-2w53 (published\n2026-12-10) flags as high severity. NU1903 is an error here, so restore fails\non main until this lands.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-11T09:15:45-05:00",
          "tree_id": "72901d61f6e65b81eba8b3f552b2b190e48603e5",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/f551c1e83dba93d949f537b9ae5679db6a221a30"
        },
        "date": 1796998633778,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 437.0674264431,
            "unit": "ns",
            "range": "± 0.680764964711111"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 61.56059847275416,
            "unit": "ns",
            "range": "± 0.3713958974446505"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 201.9285628000895,
            "unit": "ns",
            "range": "± 0.8392927870507119"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 255602.9158528646,
            "unit": "ns",
            "range": "± 2287.1818927960585"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 352031.9007161458,
            "unit": "ns",
            "range": "± 5913.797949014493"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "589905bd3f5cd7b1922618b8774803f5c91cc9f9",
          "message": "ci: bring develop's protected files to main (#1317)\n\nThe 20 files the Protected Files guard keeps apart from other changes, exactly\nas they are on develop (000d256). The rest of develop follows in its own PR.\n\nCo-authored-by: Claude Opus 5.6 <noreply@anthropic.com>",
          "timestamp": "2026-12-28T21:17:01-05:00",
          "tree_id": "4a0e01cca771026b255442ebbdb7d4f6948bf219",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/589905bd3f5cd7b1922618b8774803f5c91cc9f9"
        },
        "date": 1798510709211,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 523.0675090154012,
            "unit": "ns",
            "range": "± 3.049360813690231"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 73.88491547107697,
            "unit": "ns",
            "range": "± 0.38355542962047495"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 243.21633545557657,
            "unit": "ns",
            "range": "± 1.8203299999341136"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 427487.62288411456,
            "unit": "ns",
            "range": "± 1010.8960961268003"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 609772.5016276041,
            "unit": "ns",
            "range": "± 407.62400749122367"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "89a198dcf5078f35b0e9981fbc021e1aca08c0f3",
          "message": "feat(blazor): let players choose their house rules, and remember them (#1309) (#1315)\n\nCo-authored-by: Claude Opus 5.6 <noreply@anthropic.com>",
          "timestamp": "2026-12-29T11:29:59-05:00",
          "tree_id": "a0fcfcc6f4b14fb868244f1d0197515ecd7d9dac",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/89a198dcf5078f35b0e9981fbc021e1aca08c0f3"
        },
        "date": 1798562011256,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 438.16219886144,
            "unit": "ns",
            "range": "± 1.8756032604715793"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 61.90946080287298,
            "unit": "ns",
            "range": "± 0.4299645716952432"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 207.01807387669882,
            "unit": "ns",
            "range": "± 1.0803245859942956"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 256415.85302734375,
            "unit": "ns",
            "range": "± 6365.278792429397"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 360235.9625651042,
            "unit": "ns",
            "range": "± 2630.5091825683844"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "committer": {
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com",
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang"
          },
          "distinct": true,
          "id": "4d097a7a7e3dcfb23c8570ff42d9843070ff7d28",
          "message": "release: v0.3.0\n\nMINOR bump from v0.2.0 under the 0.x release policy. Includes a breaking\nchange: HouseRules.MustBeat is true by default (#1297). Assembles the 10\nchangelog fragments into CHANGELOG.md and bumps <Version> to 0.3.0 in the\nengine, UI.Blazor and UI.Shared.\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>",
          "timestamp": "2026-12-29T12:39:49-05:00",
          "tree_id": "f387fe44f45c1162aac87748e4a2eab6cb8c970d",
          "url": "https://github.com/Chris-Wolfgang/Hawsey/commit/4d097a7a7e3dcfb23c8570ff42d9843070ff7d28"
        },
        "date": 1798566083851,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.Shuffle",
            "value": 556.3932269414266,
            "unit": "ns",
            "range": "± 2.5972561129764347"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.GetLegalPlays",
            "value": 77.68981822331746,
            "unit": "ns",
            "range": "± 1.031221807717863"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.SortHandByStrength",
            "value": 250.81514279047647,
            "unit": "ns",
            "range": "± 1.8333352949482884"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGame",
            "value": 451780.07796223956,
            "unit": "ns",
            "range": "± 3479.938948372414"
          },
          {
            "name": "Wolfgang.Hawsey.Engine.Benchmarks.EngineBenchmarks.PlayFullGameWithSimpleAi",
            "value": 628295.8561197916,
            "unit": "ns",
            "range": "± 217.14045455943128"
          }
        ]
      }
    ]
  }
}