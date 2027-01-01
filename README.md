# ReviewPilot on unseen code

A test for [ReviewPilot](https://github.com/MOHAMEDAfrath/reviewpilot-app), a GitHub App that reviews C#
pull requests: how useful are its comments on real code that was never used to build or tune it?

Each open pull request replays **one real commit** from an open-source app. Only the C# source files of
that commit are here, so the code doesn't build on its own.

## How the code was chosen

The rules were set before running ReviewPilot on any of it:

1. GitHub search for small ASP.NET Core projects (2 to 50 stars, MIT licence, created after June 2025),
   in the order GitHub listed them on 1 January 2027, at most one per owner.
2. Only apps that people run, no libraries, templates or developer tools.
3. From each one, the newest commit that adds 80 to 400 lines of C# in 1 to 10 files, without tests,
   migrations and generated code. Projects without one in their newest 60 commits were skipped.
4. The first 10 that matched. Nothing is swapped afterwards, and ReviewPilot isn't changed until the
   test is finished.

## Where the code comes from

All of it belongs to its authors and is used under the MIT licence. Each folder has the project's own
licence file.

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

The comments are written by a tool and can be wrong. They test ReviewPilot, and say nothing about the
quality of these projects.
