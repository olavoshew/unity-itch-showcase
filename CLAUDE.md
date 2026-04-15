# CLAUDE.md — Unity itch.io Showcase

<!-- .claude-governance-start -->
## .claude Governance (Mandatory)

**Do NOT start coding until this boot sequence is complete.**

1. Read `c:\Code\.claude\GOVERNANCE.md` -- rules, skill resolution, boundaries
2. Read `c:\Code\.claude\skills-registry.md` -- per-project skill mappings
3. Read `c:\Code\.claude\vault\CHANGELOG.md` -- what evolved since last session

For first session on this project, also read:
4. `c:\Code\.claude\vault\04-projects\02-unity-itch-showcase.md` -- current phase, session log
5. Each SKILL.md listed below
6. `c:\Code\.claude\vault\03-patterns\` -- reusable patterns from earlier projects

All rules, skill resolution, evolution protocol, and session end protocol are in GOVERNANCE.md.
<!-- .claude-governance-end -->

## Skills to Read Before Starting
```
c:\Code\Skills\antigravity-awesome-skills\skills\unity-csharp\SKILL.md
c:\Code\Skills\antigravity-awesome-skills\skills\shader-graph\SKILL.md
c:\Code\Skills\antigravity-awesome-skills\skills\webgl-build\SKILL.md
```

## Phase 1 — Setup (~1hr)

**Goal:** Unity project initialised with URP, folder structure committed, TestRunner ready.

**Prompt:**
```
I'm starting a Unity itch.io Showcase project — a small polished WebGL game. Phase 1 is project setup only, no gameplay yet.

Project path: c:\Code\Portfolio\02-unity-itch-showcase\src\ (Unity project root)

Provide step-by-step Unity setup instructions:
1. New Unity 2023 LTS project in src/ using URP template
2. Folder structure to create inside Assets/: Scripts/, Shaders/, Scenes/, Prefabs/, Tests/
3. Enable Unity Test Runner (Window > General > Test Runner), create an EditMode test assembly in Assets/Tests/
4. Create a placeholder EditMode test that always passes (just to verify TestRunner is wired)
5. Initial commit message

Also: before Phase 2 starts, I need to lock the mechanic. Give me 3 options ranked by how fast they can be built as a WebGL game in 3 hours, using only Unity primitives + Shader Graph (no art assets). Each option: one sentence mechanic description + the one hard technical problem I'll need to solve.
```

## Phase 2 — Core Mechanic (~3hr)

**Goal:** One complete game loop: start state, gameplay, win/lose state. No placeholder art.

**Prompt:**
```
Continue the Unity itch.io Showcase. Phase 1 is done — URP configured, folder structure ready, mechanic chosen: [INSERT MECHANIC CHOICE HERE].

Project path: c:\Code\Portfolio\02-unity-itch-showcase\src\Assets\Scripts\

Create C# scripts for the core mechanic. Requirements:
- No monolithic MonoBehaviours — separate concerns: input handling, game state, mechanic logic
- Use UnityEvents or C# events for state transitions (no direct method calls between unrelated objects)
- Game states: Start, Playing, GameOver. One GameManager.cs drives state machine.
- The mechanic should be understandable in 10 seconds of play
- Win state and retry state both work

Provide: file names, class structure, key methods. Keep each script under 150 lines.

Also create a Unity TestRunner EditMode test in Assets/Tests/ that instantiates the core mechanic logic class and asserts the expected initial state.
```

## Phase 3 — Shader + Polish (~2hr)

**Goal:** Looks intentional. One Shader Graph shader active. All screens present.

**Prompt:**
```
Continue the Unity itch.io Showcase. Core mechanic works. Phase 3 is polish and shaders.

Project path: c:\Code\Portfolio\02-unity-itch-showcase\src\

Tasks:
1. Describe one Shader Graph shader appropriate for this mechanic that: (a) is achievable in 30 minutes, (b) uses only Shader Graph nodes (no HLSL), (c) adds visual interest without needing art assets. Give me the exact node graph structure.
2. Create a StartScreen scene with: title text, "Press Space / Tap to Start" instruction, transition to game scene on input
3. Create a GameOver panel in the game scene: shows score (if applicable) and Retry button that reloads the game scene
4. List any changes needed to GameManager.cs to support the new screens

Performance check: what are the 3 most common causes of Unity WebGL performance issues, and how do I check each one before building?
```

## Phase 4 — Publish (~1hr)

**Goal:** WebGL build live on itch.io. DECISIONS.md written. README links to itch.io.

**Prompt:**
```
Final phase for Unity itch.io Showcase. Core mechanic, shaders, and screens are done.

Project path: c:\Code\Portfolio\02-unity-itch-showcase\

Tasks:
1. Pre-build checklist for WebGL in Unity 2023 LTS (compression format, memory size, exceptions, colour space) — give me the exact settings to use and why
2. How to verify the build works on Chrome, Firefox, and mobile Safari before uploading
3. Create `docs/DECISIONS.md` with three sections:
   - "Mechanic Choice" — why I picked this over alternatives
   - "One Hard Technical Problem" — what broke, how it was fixed
   - "What I Would Do Differently" — honest postmortem
4. Update `README.md`:
   - Line 1: "**Play it:** [itch.io URL]" (placeholder)
   - 2-sentence description
   - Tech stack line
   - Link to DECISIONS.md

Rules: no em dashes, no AI vocabulary.
```
