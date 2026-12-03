# PROJECT NAME (TBD)

> One-line pitch goes here. Example: "A VR space where you practise ____ with AI ____."

Built for the **Build with AI – PICO Space Program** hackathon (Devpost) · **Unity track**

![demo gif placeholder](docs/media/demo.gif)

- 🎥 **Demo video (YouTube, < 3 min):** _link_
- 📦 **APK:** see [Releases](../../releases)
- 🧪 **How to test:** [docs/TESTING.md](docs/TESTING.md)

---

## What it is

_2–3 sentences: the problem, who it's for, and why it only makes sense in 3D/VR._

## Key features

- [ ] Feature 1
- [ ] Feature 2
- [ ] Feature 3

## Tech stack

| Area | Tool |
|---|---|
| Engine | Unity 2022.3 LTS (C#) |
| XR | PICO Unity Integration SDK, XR Interaction Toolkit |
| Target | PICO headset / official PICO emulator (Android, ARM64) |
| AI in the app | _e.g. model + API, or "none"_ |
| AI used to build it | Claude Code + PICO CLI (see [docs/AI_WORKFLOW.md](docs/AI_WORKFLOW.md)) |

## Build & run

Full setup steps are in [docs/SETUP.md](docs/SETUP.md). Short version:

1. Install **Unity 2022.3 LTS** with **Android Build Support** (OpenJDK + SDK/NDK).
2. Clone this repo and open the folder in Unity Hub (**Add → Add project from disk**).
3. Make sure the PICO Unity Integration SDK is installed (Package Manager).
4. **File → Build Settings →** Android → open `Assets/_Project/Scenes/Main.unity` → **Build**.
5. Install the APK in the PICO emulator or on a headset.

## Project structure

```
Assets/_Project/
  Scenes/      Unity scenes (Main.unity = entry point)
  Scripts/     C# code
  Prefabs/     Reusable objects
  Materials/   Materials & shaders
  Models/      3D models
  Audio/       Sound effects & music
  UI/          UI sprites/fonts
docs/          Setup, testing, AI workflow log, submission checklist
```

## AI tools & models used

See [docs/AI_WORKFLOW.md](docs/AI_WORKFLOW.md) for the full log of how AI coding agents built this project.

## Team

- Kyara Avril Gamarra Videla — _role_

## License

[MIT](LICENSE)
