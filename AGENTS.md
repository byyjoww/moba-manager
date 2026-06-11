## Project Details

moba-manager is a management-style game made in Unity3D. It takes inspiration from `Teamfight Manager 2`, where you control a professional esports team playing a MOBA. The design target is League of Legends-style MOBA rules for the vertical slice. When implementing mechanics, clarify whether the task needs exact live-game values/content or prototype-equivalent behavior. Avoid inventing new mechanics where League-like behavior has already been specified.

## Current Goal

The current goal is working towards a vertical slice of the match simulation and replay. Matches will be simulated beforehand, and the results can be replayed as many times as necessary, and at any speed.

- This vertical slice does not include the management part of the game.
- This vertical slice does not include the drafting part of the match.
- Replay code should consume generated events and avoid recalculating match outcomes.
- Playback speed changes should affect presentation timing, not simulation results.
- Prefer append-only/serializable event data when adding replay features.

## Repository Layout Guidance

- `Assets/Scripts/App`: application and scene-level wiring.
- `Assets/Scripts/Battles`: match domain models such as teams, participants, roles, waves, and objectives.
- `Assets/Scripts/Simulation`: match simulation systems that produce precomputed results/events.
- `Assets/Scripts/Replays`: replay playback systems that consume simulation output.
- `Assets/Scripts/Maps`: map data, structures, objectives, zones, lanes, paths, and factories.
- `Assets/Scripts/Champions`, `Assets/Scripts/Spells`, `Assets/Scripts/Players`: game content and data factories.
- `Assets/Scenes`: Unity scenes. Current scenes include `App` and `Map`.
- `Assets/Config`: Unity input/rendering configuration.

## Architecture Guidelines

- Use the existing `Manager.*` namespace pattern.
- Keep simulation deterministic and independent from replay presentation.
- Simulation should generate replayable event/result data; replay systems should consume that data and should not recalculate match outcomes.
- Playback speed should affect replay timing only, not the simulated result.
- Prefer plain C# classes for simulation/domain logic and `MonoBehaviour` only for Unity scene/view integration.
- Preserve Unity `.meta` files when adding, moving, or deleting assets.
- Be cautious when editing `.unity`, `.prefab`, `.asset`, and `.inputactions` files because small scene/asset changes can create large YAML diffs.
- Avoid mixing simulation, replay playback, UI, and content factory responsibilities in one class.
- Avoid singletons and static classes where possible.

## Working Agreements

- Ask for confirmation before checking files outside of `Assets/Scripts`.
- Ask for confirmation before adding new dependencies.
- Warn and suggest refactors whenever a class starts having too many responsibilities (separation of concerns).
- Do not run Unity, compile, build, or run tests after changes unless explicitly asked.
- Before adding a new class check if any of the following packages (in `Library/PackageCache`) contain a ready solution and prioritize using it instead. Relevant namespaces include SLS.Core, SLS.Combat, SLS.Items, SLS.UI, SLS.Audio, SLS.Movement, SLS.States.
- Do not edit Library, Temp, Logs, obj, .vs, or generated project files unless specifically needed.