# How the game is put together

## Languages

- `GameLanguage` keeps the choice (`PlayerPrefs`, key `language`). The first time, it follows the language of the computer: Portuguese, or English for everything else.
- **New text:** Create > The Island > Localized Text, fill in both languages, then add `Localized Label` to a TextMesh Pro text and choose it.
- **Something drawn in the scene** (tiles, pictures): make one object for each language and put `Language Objects` on their parent. Level 4 and the ending work like this.
- **Sound:** the button of level 1 has one clip for each language.

## Riddles

- Each level has a `Riddle` in `Data/Riddles` with the SHA-256 of both answers. Hash them in small letters, without spaces around them.
- Level 2 reads its taps from `Level 2 Tap Code`: row, column, row, column...
- The English riddles are solved the same way, in the same order, as the Portuguese ones. Only the words differ, and together they make the same sentence. Level 5 and its web page work for both.
- The answers are in `riddles.local.md`, only on the user's computer, because this repository is public.

## Menus

- `Prefabs/Menu Button` is every button of the game. Change its look there.
- Main menu: scene `MainMenu`, object `Title Menu`. Pause menu: prefab `MainManuManager`.
- Play and Restart forget the progress. There is no Continue button.

## Bugs fixed (2027-01-01)

| Bug | Cause |
|---|---|
| A scene could load two or more times | Nothing stopped a second answer, door or spin during the fade |
| Typing an answer moved and spun Shu | A, S, D and Z are letters of the answers and also keys of the game. `GameInput` decides now |
| Answers in capitals were refused | The text was compared exactly, but Morse and tap code have no capitals |
| Level 5 played its sound in every frame | It checked "13 spins" in every frame, not at the 13th spin |
| Two Morse messages at once | The button could be pressed again while playing |
| Walking diagonally was 41% faster | The two directions were added without a limit |
| Music faded at a different speed on each computer, and never finished | It was lowered by a step in each frame, and waited for an exact volume |
| New scenes appeared without a fade, and DOTween reported errors | The fade to the game ran in the old scene, which was already gone |
| Clicks on the pause menu also hit the barrels behind it | `OnMouseDown` doesn't know about menus. They check for the pause now |
| An invisible block on the grass of the island | Two plain grass tiles were on the layer that blocks Shu |
| Thin green and brown lines between tiles | Neighbors in the tile sheet showed at the edges. A sprite atlas keeps them apart |

## Upgrade: 2021.3.17f1 to 6000.3.10f1

- The old version was not installed any more. This is the one My-Game uses.
- All text turned into solid blocks: the project had the shaders of the old TextMesh Pro. The new ones were imported with TMP's own importer.
- Unity re-saved the scenes in a new format, so their diffs are long. The tiles of `2 - Island` were compared with the old file: the same.
- A build failed at first: URP's old Compatibility Mode was still on in `UniversalRenderPipelineGlobalSettings`. It is off now.
- Added package: `com.unity.pipeline`, as in My-Game, so Claude can work in the open editor.

## Sounds

- Each sound effect is an asset in `Data/Sounds`: a clip and its volume. To change a sound, put another file in `Sounds` and choose it there.
- **New sound:** Create > The Island > Sound Effect, then add a `SoundEffect` field to the script that needs it and call `Play()`.
- `SoundPlayer` plays them. It is inside the `LevelManager` prefab and stays when the scene changes, so the click of Restart is not cut off.
- Every menu button clicks because of `Button Sound` in the prefab `Menu Button`.
- The files in `Sounds` were made by a script for this game, so they need no credits.
- Shu has no footsteps on purpose: they could be confused with the taps of level 2.

## Volume

- `GameVolume` keeps the two volumes (`PlayerPrefs`): music and sound effects. The sounds of the riddles count as effects.
- Every `AudioSource` needs a `Volume Follower`. The volume set in the `AudioSource` is the loudest it gets. `SoundTests` finds the ones without it.
- The music slider starts in the middle, so the player can also make the music louder.
- The slider of both menus is the prefab `Volume Slider`.

## Cave doors

- Island: `Cave Entrance`, inside `LevelMoveForward`, appears when the barrel opens. Its picture is `Tileset/Cave entrance.png`, drawn for this game.
- Levels: the prefab `Cave Exit` has the doorway, two torches and a solid wall, made with the dungeon tiles. `Level_Move_Back` is in the doorway.
- Do not move the plants on the grass of the island: a riddle needs them (see `riddles.local.md`).
- After changing tiles of the layer `Stuff`, turn its `Tilemap Collider 2D` off and on before saving. Otherwise the old shape stays in the scene and blocks Shu.

## Level 2 reset button

`Reset Button` in the scene: when Shu steps on it, the taps start again from the first one. The word under it is `Data/Texts/Level 2 Reset`.

## Build for Windows

File > Build Profiles > Windows > Build, into `Treasure Island/Builds/Windows` (git ignores `Builds`). For itch.io, zip what is inside that folder, without any folder whose name ends in `DoNotShip`.

## Checked

- `RiddleTests` (13): solves each riddle from the sound, taps, tiles and texts in the scenes, in both languages.
- `SoundTests` (2): every scene can play sounds, and no sound is missing.
- In Play mode: Shu walks out of every level, into the cave and over the old invisible block. The sliders change the volume, also in the next scene.
- In Play mode: every new sound starts when it should, and the reset button, with real bumps and steps.
- In Play mode: doors, barrel, wrong answers, typing, button, boat, ending, pause and both menus. Pictures of every scene.
- A Windows build was made, and it opens on the main menu with no errors. It was not played to the end, and nobody has listened to the sounds.
