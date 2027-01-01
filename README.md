# ReviewPilot on unseen code

A test for [ReviewPilot](https://github.com/MOHAMEDAfrath/reviewpilot-app), a GitHub App that reviews C#
pull requests: how useful are its comments on real code that was never used to build or tune it?

In rounds 1 and 2, each pull request replays **one real commit** from an open-source app. In round 3, it
adds up to 20 whole files from one. Only C# source files are here, so the code doesn't build on its own.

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

**Round 3** has one question: how does ReviewPilot do on database code it has never seen? So its rules are
different. They were also written before the search:

1. Public C# apps with an MIT, Apache or BSD licence, 1 to 300 stars, updated since January 2025.
   No libraries, templates, tutorials, developer tools or apps that are insecure on purpose.
2. Four that use SQL Server directly, two with Dapper, two with SQLite, MySQL or PostgreSQL, and two with
   only Entity Framework. The first that fit in the search results, at most one per author.
3. At most 20 C# files from each, data access first. No tests, migrations or generated code.
4. ReviewPilot stays at version `97fb83d` until all ten are reviewed, and every result is kept.

One limit was known before the round: ReviewPilot doesn't know the SQLite and MySQL command types, so it
can miss problems there.

## Results

| | New lines | Comments | Useful | Debatable | False alarms |
|---|---|---|---|---|---|
| Round 1 | about 1,850 | 4 | 1 | 0 | 3 |
| Round 2 | about 1,350 | 1 | 0 | 0 | 1 |
| Round 3 | about 17,650 | 17 | 7 | 3 | 7 |

**Round 1.** The useful comment was about throwing `NullReferenceException` by hand (CA2201). The false
alarms had two causes: tasks that were awaited with `Task.WhenAll` before the object was disposed
(CA2025, twice), and a client from `IHttpClientFactory`, which doesn't have to be disposed (CA2000).
Both were fixed before round 2, and that is why round 2 needed new code. The round 1 pull requests are
no longer online.

**Round 2.** The false alarm was an empty `catch (OperationCanceledException)` after the code had
cancelled the work itself (RP0001). It was fixed after the round. The round 2 pull requests are no longer
online either.

**Round 3.** One useful comment was serious: a database login written in the code (RP0003). The other six
were small: blocking calls in async methods (CA1849) and a slow `Count() > 0` (CA1827). Six of the seven
false alarms were empty `catch` blocks (RP0001) that were harmless or had a backup plan right after them.
The seventh was about `app.Run()` at the end of `Program.cs` (CA1849). The debatable ones were errors
ignored while deleting a user's file. Five of the ten projects got no comments. The reviews are in the
[pull requests](https://github.com/MOHAMEDAfrath/reviewpilot-unseen/pulls).

There were no false alarms about SQL. But nobody saw a real SQL injection in this code either, so the round
doesn't show that ReviewPilot would find one.

After the round, RP0001 was changed to accept a named exception with a backup plan after the `catch`. On the
same code, that removes two of the false alarms. The table keeps the original numbers.

**What it missed.** Before round 2, Claude (an AI assistant) read the changes and wrote down every problem
it saw. There were three, all small: two logic mistakes and a comment in the wrong place. ReviewPilot found none
of them, because it looks for known mistake patterns and not for logic bugs.

Claude did the same before round 3 and listed 13 problems. **ReviewPilot found one of them**, the login in the
code. It had a rule for only one other: two objects that are never disposed, which the author had left that way
on purpose. The rest were mostly logic, design and security mistakes that it has no rules for. Claude didn't
read every line, so there may be more.

The samples are small, and the authors had already accepted this code, so these numbers say more about
false alarms than about how many bugs ReviewPilot finds. Claude also helped to judge the comments.

## Where the code comes from

All of it belongs to its authors and is used under the MIT licence, or Apache 2.0 where the table says so.
Each folder has the project's own licence file.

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

**Round 3**

| Folder | Project | Version | Licence |
|---|---|---|---|
| `ledgerline` | [AndriiMieshkov/ledgerline](https://github.com/AndriiMieshkov/ledgerline) | [`e4ca97c`](https://github.com/AndriiMieshkov/ledgerline/commit/e4ca97c94a3f91b1d583287d7690154c9617c668) | MIT |
| `infinitegpu` | [Scalerize/InfiniteGpu](https://github.com/Scalerize/InfiniteGpu) | [`762f114`](https://github.com/Scalerize/InfiniteGpu/commit/762f114579dff4003e2802389dd878fa19f7f32f) | MIT |
| `programx-webapi` | [ProgramX-NPledger/ProgramX-WebApi](https://github.com/ProgramX-NPledger/ProgramX-WebApi) | [`f3fddf5`](https://github.com/ProgramX-NPledger/ProgramX-WebApi/commit/f3fddf5a000c0f21f1a093d483c1f074ffe06539) | MIT |
| `datarelay` | [Neolympia/DataRelay](https://github.com/Neolympia/DataRelay) | [`7e5cdbc`](https://github.com/Neolympia/DataRelay/commit/7e5cdbcfdc7d7bb9d4ae1bee4d6d7d7c442e600c) | Apache 2.0 |
| `stockmarketsimulator` | [HilthonTT/StockMarketSimulator](https://github.com/HilthonTT/StockMarketSimulator) | [`32cb8c3`](https://github.com/HilthonTT/StockMarketSimulator/commit/32cb8c3127b917d2e457787f1bbe0cd21f431327) | MIT |
| `lotteryapp` | [bgard68/LotteryApp](https://github.com/bgard68/LotteryApp) | [`a5bc2e0`](https://github.com/bgard68/LotteryApp/commit/a5bc2e0652e3b3fb45bd3f7b209a18a1442aa791) | MIT |
| `panificadora` | [LMicah/Panificadora](https://github.com/LMicah/Panificadora) | [`564e18e`](https://github.com/LMicah/Panificadora/commit/564e18e4fa56f5e1ba1ca1e804cd68926363077d) | Apache 2.0 |
| `study-os` | [SavasYt01/Study-OS](https://github.com/SavasYt01/Study-OS) | [`d25ee35`](https://github.com/SavasYt01/Study-OS/commit/d25ee351c17874cf0cb46109d66225f5d3b969c1) | MIT |
| `flowtr` | [mduu/Flowtr](https://github.com/mduu/Flowtr) | [`5f88398`](https://github.com/mduu/Flowtr/commit/5f88398c210db30eb1df1537d8ac79d4fcbcbf85) | MIT |
| `ticketautomation` | [ahmetcoder55/TicketAutomation](https://github.com/ahmetcoder55/TicketAutomation) | [`f6bfd7a`](https://github.com/ahmetcoder55/TicketAutomation/commit/f6bfd7ad4bc702d4435c6b0d4e1c05f063f094f7) | MIT |

The comments are written by a tool and can be wrong. They test ReviewPilot, and say nothing about the
quality of these projects.
