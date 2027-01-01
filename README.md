# ReviewPilot on unseen code

A test for [ReviewPilot](https://github.com/MOHAMEDAfrath/reviewpilot-app), a GitHub App that reviews C#
pull requests: how useful are its comments on real code that was never used to build or tune it?

Each pull request replays **one real commit** from an open-source app. Only the C# source files of
that commit are here, so the code doesn't build on its own.

## How the code was chosen

The rules were set before running ReviewPilot on any of it:

1. GitHub search for small ASP.NET Core projects (2 to 50 stars, MIT licence, created after June 2025),
   in the order GitHub listed them on 1 January 2027, at most one per owner.
2. Only apps that people run, no libraries, templates or developer tools.
3. From each one, the newest commit that adds 80 to 400 lines of C# in 1 to 10 files, without tests,
   migrations and generated code. Projects without one in their newest 60 commits were skipped.
4. The first 10 that matched. Nothing is swapped afterwards, and ReviewPilot isn't changed until the
   round is finished.

Round 2 uses the same rules and continues in the same list where round 1 stopped.

## Results

| | New lines | Comments | Useful | False alarms |
|---|---|---|---|---|
| Round 1 | about 1,850 | 4 | 1 | 3 |
| Round 2 | about 1,350 | 1 | 0 | 1 |

**Round 1.** The useful comment was about throwing `NullReferenceException` by hand (CA2201). The false
alarms had two causes: tasks that were awaited with `Task.WhenAll` before the object was disposed
(CA2025, twice), and a client from `IHttpClientFactory`, which doesn't have to be disposed (CA2000).
Both were fixed before round 2, and that is why round 2 needed new code. The round 1 pull requests are
no longer online.

**Round 2.** The false alarm was an empty `catch (OperationCanceledException)` after the code had
cancelled the work itself (RP0001). It was fixed after the round. The reviews are in the
[pull requests](https://github.com/MOHAMEDAfrath/reviewpilot-unseen/pulls).

**What it missed.** Before round 2, Claude (an AI assistant) read the changes and wrote down every problem
it saw. There were three, all small: two logic mistakes and a comment in the wrong place. ReviewPilot found none
of them, because it looks for known mistake patterns and not for logic bugs.

The sample is small, and the authors had already accepted this code, so these numbers say more about
false alarms than about how many bugs ReviewPilot finds. Claude also helped to judge the comments.

## Where the code comes from

All of it belongs to its authors and is used under the MIT licence. Each folder has the project's own
licence file.

**Round 1**

| Folder | Project | Commit |
|---|---|---|
| `TradeWatch` | [picfire/TradeWatch](https://github.com/picfire/TradeWatch) | [`6c83dc8`](https://github.com/picfire/TradeWatch/commit/6c83dc8406da9ff89729bfb21bff2f49ac3def0c) |
| `BAMF_Network_Monitor` | [rhc52980/BAMF_Network_Monitor](https://github.com/rhc52980/BAMF_Network_Monitor) | [`8adfbb4`](https://github.com/rhc52980/BAMF_Network_Monitor/commit/8adfbb49c754b2e7f3ce56dacdab9765e1ca1eb6) |
| `NetCommerce` | [NikaNats/NetCommerce](https://github.com/NikaNats/NetCommerce) | [`3b9072e`](https://github.com/NikaNats/NetCommerce/commit/3b9072e6e537081ffd5501d1c20a8e3ea0067499) |
| `OpenShort` | [emanueledeamicis/OpenShort](https://github.com/emanueledeamicis/OpenShort) | [`0b85f29`](https://github.com/emanueledeamicis/OpenShort/commit/0b85f29d775401ab80890856b1b83e5c2a77bae1) |
| `BlazeHarness` | [austins/BlazeHarness](https://github.com/austins/BlazeHarness) | [`ee1434f`](https://github.com/austins/BlazeHarness/commit/ee1434fbd70f2905a2dc0de9bde8d869949b764e) |
| `Cibdo` | [zeIbdo/Cibdo](https://github.com/zeIbdo/Cibdo) | [`ffe4ef2`](https://github.com/zeIbdo/Cibdo/commit/ffe4ef2adb7ea8dd1be7f8a94be0e3c74a5a896e) |
| `meety-nexus` | [russlank/meety-nexus](https://github.com/russlank/meety-nexus) | [`864f18f`](https://github.com/russlank/meety-nexus/commit/864f18f1aa928dec9e836d74af840c08eebf3a5a) |
| `goldfinch.me` | [liamgold/goldfinch.me](https://github.com/liamgold/goldfinch.me) | [`b3c7ae4`](https://github.com/liamgold/goldfinch.me/commit/b3c7ae4f088641d4d2b2778148d2ba664a2f65c9) |
| `MyPersonalGit` | [chrisdfennell/MyPersonalGit](https://github.com/chrisdfennell/MyPersonalGit) | [`96a96d2`](https://github.com/chrisdfennell/MyPersonalGit/commit/96a96d27e189517d1c57d7d5461e9947d2e45081) |
| `TO-DO-App-Web-API` | [ArGul-0/TO-DO-App-Web-API](https://github.com/ArGul-0/TO-DO-App-Web-API) | [`351dc40`](https://github.com/ArGul-0/TO-DO-App-Web-API/commit/351dc408f59afa6481d5a2a28d896d911cf81b8d) |

**Round 2**

| Folder | Project | Commit |
|---|---|---|
| `SharpPress` | [SharpPress/SharpPress](https://github.com/SharpPress/SharpPress) | [`e944019`](https://github.com/SharpPress/SharpPress/commit/e9440198f6cacaf4d86270647a036c7e412f60aa) |
| `AD-Passreset-Portal` | [phibu/AD-Passreset-Portal](https://github.com/phibu/AD-Passreset-Portal) | [`49e6281`](https://github.com/phibu/AD-Passreset-Portal/commit/49e628149bb38ea564108133132078bbb1cf9ff3) |
| `tuesday-com` | [djgene01/tuesday-com](https://github.com/djgene01/tuesday-com) | [`563eaf7`](https://github.com/djgene01/tuesday-com/commit/563eaf716f3e3d7fdf5f9ae6fe91c3559fce94b4) |
| `Subscribely` | [rianfuzinelli/Subscribely](https://github.com/rianfuzinelli/Subscribely) | [`3530416`](https://github.com/rianfuzinelli/Subscribely/commit/353041675715f7092647fb3b602c16e091a77d0a) |
| `Flare.Net` | [aminparsa18/Flare.Net](https://github.com/aminparsa18/Flare.Net) | [`41a3679`](https://github.com/aminparsa18/Flare.Net/commit/41a3679046267ab1550db6551225d24cd963da85) |
| `localdms` | [cbries/localdms](https://github.com/cbries/localdms) | [`dd2e9c1`](https://github.com/cbries/localdms/commit/dd2e9c1e85e91554d7264bcb113a188b5161602a) |
| `TBT5Star` | [lucduguaysita/TBT5Star](https://github.com/lucduguaysita/TBT5Star) | [`ade24ef`](https://github.com/lucduguaysita/TBT5Star/commit/ade24efc31f2a66933482d3094716d026dfb5369) |
| `octopus-solix-controller` | [Yokomoko/octopus-solix-controller](https://github.com/Yokomoko/octopus-solix-controller) | [`40a5720`](https://github.com/Yokomoko/octopus-solix-controller/commit/40a5720df5bd65efc298e362f3d8f0ba8be81095) |
| `autograt` | [organizedcanoe/autograt](https://github.com/organizedcanoe/autograt) | [`41bf666`](https://github.com/organizedcanoe/autograt/commit/41bf666971d705714c7eed7cbfaafb45290f2ef8) |
| `osuBasil` | [thnhmai06/osuBasil](https://github.com/thnhmai06/osuBasil) | [`917d43f`](https://github.com/thnhmai06/osuBasil/commit/917d43fe43c0d7f34b06d241ebed5a4641cc5159) |

The comments are written by a tool and can be wrong. They test ReviewPilot, and say nothing about the
quality of these projects.
