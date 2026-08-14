# Magicio

A 2D side-scrolling adventure game built solo in Unity — code, art, and narrative.

You play Magicio, a mage in a cloak of stars, making his way home through a
Russian-flavoured neighbourhood: crossing a Khruschevka block, dodging Babkas, and
running an errand for a wandering merchant in exchange for supplies.

**Unity 2022.3.18f1** · Universal Render Pipeline (2D) · C#

Start scene: `Assets/Scenes/Part0/P0Lvl1.unity`

> **This is a public copy, not the full game.** Licensed third-party assets have been
> removed so that everything published here is my own work. The code, the art, and the
> level design are complete and unchanged, but the game runs without sound and two visual
> effects are missing — see [Removed third-party assets](#removed-third-party-assets).

## Systems

Everything under `Assets/Scripts/` is written from scratch.

- **Behaviour-tree enemy AI** — a hand-rolled behaviour tree (`Assets/Scripts/Behaviour Tree/`:
  `Node`, `Selector`, `Sequence`, `Tree`) with a shared blackboard, driving enemies through
  patrol → field-of-view detection → pursuit → attack (`Assets/Scripts/BaseEnemyBehaviourTree/`).
- **Dialogue** — [Ink](https://www.inklestudios.com/ink/)-driven branching conversation with a
  custom tag layer for speaker name, portrait animation, panel layout, and audio cues, plus
  external functions bridging Ink back into game state (`Assets/Scripts/Dialogue/`).
- **Quests** — quest state initiated from dialogue and completed on item pickup.
- **Shop** — merchant inventory with hover tooltips and a modal purchase UI, wired to the
  same dialogue system (`ShopManager`, `ShopItemButton`, `Tooltip`).
- **Abilities** — data-driven abilities (`AbilityTemplate` ScriptableObjects) composed from
  interchangeable effects: heal, shield, firebolt, spray, area-of-effect zone
  (`Assets/Scripts/Abilities/`, `Assets/Scripts/Effect/`).
- **Targeting, health, and damage** — reusable `TargetingComponent`, `HealthCompomemt`, and
  `HealthBarController` shared by the player and every enemy.
- **Traps and hazards** — trigger-driven damage traps.
- **Parallax background** — multi-layer scrolling tied to camera movement.
- **Input** — Unity's new Input System with a custom action map and an `InputManager` façade.
- **Visual effects** — particle-driven spell effects authored against hand-drawn sprites.

## Art

All character, enemy, and environment art in `Assets/Art/` is hand-drawn by me in Procreate,
including the player's full animation set, the Babka enemy, the Khruschevka apartment block,
and the layered parallax backgrounds. Tile palettes and animation clips are authored in Unity.

## Removed third-party assets

Two downloaded asset packs — a cartoon VFX pack and an audio pack — were removed from this
repository (and from its history) because their licences do not permit redistribution.
As a result:

- **The game runs silent.** `Assets/Prefabs/LevelPack/AudioManager.prefab` still references its
  audio clips, but the clips themselves are gone, so Unity reports them as missing.
- Two VFX prefabs have missing references:
  `Assets/Prefabs/VisualEffects/Fire 8 Ray Shot Up.prefab` and
  `Assets/Prefabs/VisualEffects/EyesOfFireVizualEffect.prefab`.

These prefabs are kept rather than deleted, since they document the integration work.
Everything else compiles and plays.

## Third-party code included

- **[Ink](https://github.com/inkle/ink-unity-integration)** — narrative scripting runtime, MIT, © inkle Ltd.
- **TextMesh Pro** — Unity Technologies; bundled fonts under the SIL Open Font License.

## Licence

My own code and art are released under the MIT License — see [LICENSE](LICENSE).
Third-party components listed above remain under their original licences.
