# Progress

Everything the user asks for goes here as soon as they ask, and is updated as it moves.
Marks: `[ ]` to do, `[x]` in progress, `[x]` done and pushed.

## 2027-01-01

- [x] Use the Claude settings of My-Game here. Always answer in English.
- [x] Fix the bugs in this game.
- [x] Add a main menu.
- [x] In the menu, an option to switch between Portuguese and English.
- [x] Check the riddles (the Miro board is private, so Claude could not read it. All five were solved from the game and match the saved answers).
- [x] If possible, adapt the English version so its answers are in English.
- [x] While at it, give the game and the files a final polish.
  - The polish must not change how the riddles are solved (user, 2027-01-01). Same methods and order, and the Portuguese answers stay. Only the English version has English words.

Details: `docs/game.md`. Not checked: the sounds by ear, and a whole game with a real keyboard.

## Riddle page of level 5 on the user's own domain (2027-01-01)

- [x] Copy the page to the user's website (repository MyWebsite). Checked: the live page is the same as the old one.
- [x] The user made a new short link to it. Level 5 shows the new name, on one line. Checked: the link opens the page, a picture of the level after 13 spins, and the tests.
- [ ] Copies of the game made before this show the old name, which still goes to the old page. The user decides if they publish a new build.

## Windows build for itch.io (2027-01-01)

- [x] Build and zip it: `Treasure Island/Builds/The-Island-Windows.zip` (git ignores it). Checked: the game inside the zip opens on the main menu with no errors, and has the new short link.
- [ ] The user plays it once and uploads it to itch.io.

## More sound effects (2027-01-01)

- [x] Menu buttons (click), spin (whoosh), right answer, wrong answer, boat (splash). No footsteps: they could be confused with the taps of level 2. The sounds of the riddles stay as they are.
- [x] New Windows build with them.

## Notes from the user's board (2027-01-01)

- [x] Accept capital letters in the answers (done before, covered by a test).
- [x] Reset button in level 2, to hear the taps from the start.

## Take the old riddle page offline (2027-01-01)

- [x] The user took the GitLab page offline. Checked: it asks for a login.
- [ ] The GitLab project itself is still public. The user can make it private.
- [ ] Until the new build is on itch.io, the version there sends players of level 5 to the page that is offline.

## Codes, capitals and cave doors (2027-01-01)

- [x] Check the code of level 4 in both languages. Both were read by another program (ZXing) from pictures of the running game. They are light on dark, like the original, so simple scanners need the colors inverted.
- [x] Make sure the answers accept capital letters, in every level.
- [x] Tidy the tiles: nicer entrances and exits of the caves.
- [x] Island: remove the two grass tiles on the layer `Stuff` that blocked Shu and could not be seen (from the original scene, by mistake).
- [x] Volume sliders for the music and for the sound effects, in the menus.

## Start in English (2027-01-01)

- [x] The game starts in English on every computer, until the player changes it. New Windows build.
