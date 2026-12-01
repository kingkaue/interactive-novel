# Interactive Novel (working title)

A 2D pixel-art story set at a train station and on board a train, built solo in **Unity (C#)** with **Cinemachine** as a class project (February 2026). The player walks the station, talks to the other passengers, and boards the train through scripted cutscenes.

**Case study:** [kingkaue.github.io/interactivenovel.html](https://kingkaue.github.io/interactivenovel.html)

This repository contains the gameplay scripts only. The full Unity project (scenes, sprites, tilesets) is kept private because some of its art is third-party.

## Systems

| System | What it does | Where |
|---|---|---|
| Branching dialogue | Each conversation is a ScriptableObject: lines, speaker name and portrait, typing speed, per-line auto-advance, player choices that jump to other lines, and end markers. Lines type out character by character and can be completed early. | [`NPC_Dialogue.cs`](Scripts/NPCs/NPC_Dialogue.cs), [`NPC.cs`](NPC.cs), [`Controller_Dialogue.cs`](Controller_Dialogue.cs) |
| Dialogue events | A line can trigger another NPC's conversation. The current speaker pauses, the other one talks, then the first conversation resumes where it left off. | [`NPC.cs`](NPC.cs) |
| Scripted cutscenes | Coroutine-driven sequences: a Cinemachine spline-dolly camera move, fades, NPCs walking to marks with matching animations, player control locked and restored, and the scene change at the end. | [`TrainStationSequenceController.cs`](Scripts/Cutscene%20Sequences/TrainStationSequenceController.cs), [`TrainStartSequenceController.cs`](Scripts/Cutscene%20Sequences/TrainStartSequenceController.cs) |
| Interaction | An `IInteractable` interface with trigger-based range detection, a prompt icon, and room switching on the train. | [`IInteractable.cs`](Scripts/IInteractable.cs), [`Player_InteractionDetect.cs`](Scripts/Player/Player_InteractionDetect.cs), [`RoomSwitcher.cs`](Scripts/RoomSwitcher.cs) |
| Input | Unity's Input System, wired through one input manager. | [`Player_InputManager.cs`](Scripts/Player/Player_InputManager.cs) |

---
Kaue King, Gameplay Programmer. [Portfolio](https://kingkaue.github.io) · [LinkedIn](https://www.linkedin.com/in/kaue-king-13a681304)
