# PROJECT.md — Unity itch.io Showcase

## Concept
A small, complete, polished Unity game published on itch.io as a WebGL build — playable in any browser in 30 seconds, with a clean GitHub repo showing real C# architecture.

## Target User / Problem
Recruiters who cannot verify Unity skills from a 7-year-old APK link from an unknown source. This gives them a live URL, working gameplay, and readable code in under a minute.

## Key Features
- One tight, well-designed mechanic (not a full game — one loop done perfectly)
- Shader Graph visual polish or procedural element (shows graphics awareness)
- WebGL build — no install, works on itch.io directly
- Clean C# architecture: no monolithic MonoBehaviours, clear separation of concerns
- DECISIONS.md documenting the mechanic choice and one hard technical problem solved

## Tech Stack
- Unity 2023 LTS
- C# (no third-party plugins — show pure Unity/C# capability)
- Universal Render Pipeline (URP)
- Shader Graph (at least one custom shader)
- itch.io (WebGL host)
- GitHub (source)

## File Structure
```
src/             Unity project root
  Assets/
    Scripts/     All C# logic — no scripts in root
    Shaders/     Shader Graph assets
    Scenes/
    Prefabs/
  ProjectSettings/
tests/           Unity Test Runner tests for game logic
docs/
  DECISIONS.md
```

## Define the Mechanic (pick one before starting)
Options ranked by build speed:
1. A physics-based puzzle where one rule creates emergent complexity
2. A spatial memory game with procedurally placed obstacles
3. A rhythm game with 3 levels and a clear progression feel

## Definition of Done
- [ ] itch.io page live with WebGL build
- [ ] GitHub repo public with readable C# code
- [ ] DECISIONS.md written — explains mechanic choice + one hard problem
- [ ] Game completes without crashes on Chrome, Firefox, and mobile Safari
- [ ] README links to itch.io page in first line

## Why This Impresses Recruiters
Instant demo, no friction. Shows current Unity (not 2019-era), clean code visible on GitHub. Postmortem doc signals professional maturity. Recruiters remember a game they actually played.

## Stand Out Further
Record a 2-minute Loom walkthrough: show one line of C# and explain the design decision behind it. Most devs don't do this.
