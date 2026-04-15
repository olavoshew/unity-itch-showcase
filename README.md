**Play it:** [itch.io URL](https://olavoshew.itch.io/counterweight-pipeline)

# Counterweight Pipeline

A first-person pipe-building puzzle where routing slime through your construction changes its weight, deforms the structure, and can break the connections you just built. Built in Unity 2023 LTS with URP.

## Tech Stack

- Unity 2023 LTS (C#, no third-party plugins)
- Universal Render Pipeline (URP)
- Event-driven architecture with C# events
- Socket-based dynamic connection system
- Object-pooled liquid blob physics

## Architecture

All scripts use C# namespaces under `CounterweightPipeline`:

| Namespace | Purpose |
|-----------|---------|
| `Core` | GameManager state machine, GameEvents broadcast |
| `Building` | Pipe placement, socket connections, network graph |
| `Physics` | Weight-from-fill, structural joints, physics tuning |
| `Slime` | Blob emitter, flow tracking, object pooling |
| `Player` | First-person controller, build input |
| `UI` | HUD, success feedback, tutorial cards |

## How to Build

1. Open `src/Counterweight Pipeline/` in Unity 2023 LTS
2. Switch platform to WebGL (File > Build Settings)
3. Build to `build/` folder
4. Upload to itch.io via butler or web UI

## Links

- [DECISIONS.md](docs/DECISIONS.md) for mechanic choice and architecture rationale
