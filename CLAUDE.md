# CLAUDE.md — context for Claude Code

## Project
Unity XR app for the **Build with AI – PICO Space Program** hackathon (Unity track).
Deadline: **1 Feb 2027, 12:00 PM PST (21:00 Madrid)**. Must run on the official PICO emulator.

Idea: a VR simulator to practise NMUN. The player represents France in UNEA: speech, negotiation, working paper and vote.
Approved design (Spanish): https://claude.ai/artifact/DCMtyJf7QMH85qS8wVN6Qk
AI understands and writes speech; fixed rules in code decide every outcome.

## Tech
- Unity 6000.3.24f1 (LTS), C#, Android (ARM64), IL2CPP
- PICO Unity SDK for PICO OS 6 (`com.bytedance.pico.xr`), PICO XR mode, + XR Interaction Toolkit
- Entry scene: `Assets/_Project/Scenes/Main.unity`

## Conventions
- All project code/assets live under `Assets/_Project/`. Never edit `Library/`, `Packages/` caches, or third-party SDK folders.
- One MonoBehaviour per file; file name = class name. Namespace: `SpaceProgram`.
- Never hard-code API keys. Read them from a git-ignored file.
- Keep it simple and readable — the owner is learning Unity.

## Working style
- Explain what you change and why, in short bullet points.
- Ask before deleting files or adding new packages.
- After each feature, add an entry to `docs/AI_WORKFLOW.md` (prompt summary, what was generated, what was fixed by hand). This log is needed for the Agentic Workflow prize.
