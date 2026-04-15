# Decisions

## Mechanic choice: physics-based pipe puzzle ("Counterweight Pipeline")
Picked the physics puzzle over spatial memory and rhythm options because it creates emergent complexity from one rule: filling pipes with slime adds mass, which causes structural deformation, which can break socket connections. The core tension is that solving the puzzle changes the puzzle. This is harder to build than the other two options, but it produces the most interesting gameplay and the most showable C# architecture.

## Event-driven state machine over direct method calls
GameManager drives states (Idle, Building, FlowActive, Success) and broadcasts via static C# events in GameEvents.cs. No gameplay script calls GameManager directly. This keeps the dependency graph flat and makes it easy for a code reviewer to trace state transitions from a single file.

## Socket-based pipe connections re-evaluated each physics frame
PipeNetwork checks every socket pair on FixedUpdate against distance and angle thresholds, with separate (looser) thresholds for disconnection via a hysteresis multiplier. This is the core technical challenge: the connection graph is not static. As slime fills pipes and mass increases, joints deform, sockets shift, and connections can break mid-flow. The hysteresis prevents rapid connect/disconnect flickering.

## Object pooling for liquid blobs
BlobEmitter spawns physical blobs (Rigidbodies) that flow through pipes via gravity. LiquidBlobPool recycles them to avoid per-frame GC allocations. This matters for WebGL where GC pauses are visible.

## Namespace separation over folder-only organization
All scripts use C# namespaces (CounterweightPipeline.Core, .Building, .Physics, .Slime, .UI). This is cleaner than relying on folder structure alone and makes the codebase easier to navigate in GitHub without an IDE.

## First-person perspective over top-down
PlayerController uses CharacterController with mouse look. First-person adds spatial immersion to the pipe-building process and makes the structural deformation visible at human scale. Also demonstrates proficiency with FPS-style input handling.
