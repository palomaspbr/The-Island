# The Island

2D top-down puzzle game in Unity (URP). The Unity project is in `Treasure Island/`, not the repo root. Shu, a dog, solves one riddle per room to leave the island.

The rules below come from My-Game and are used here too.

## Working rules

- Always talk to the user in English.
- Document everything: record each change, the reason for it, and how it was verified in `.claude/docs/`. Update an existing doc before adding a new one.
- Write every request of the user in `.claude/progress.md` as soon as they make it, and update it after each step. Read it before choosing what to do next.
- Keep Claude-related project files (rules, docs) in this `.claude/` folder.
- After each step that works and passes its tests, commit and push, then continue. Do not ask for approval between steps.
- Use the terminal for repetitive tasks and to save tokens: script batch work, and filter command output instead of reading whole files or logs.
- **This repository is public.** Never write riddle answers in plain text in a committed file. They go in `.claude/docs/riddles.local.md`, which git ignores.

## Unity project structure

The user works on the game by hand too and must be able to build levels and riddles without touching code.

- Put objects in the scene hierarchy or in prefabs, clearly named and grouped. Do not create them from code at runtime when they can exist in the editor.
- Keep tuning values and content (texts, riddles) in ScriptableObjects, with tooltips and ranges.
- Scenes are named `N - Name`, in the order they are played.
- Prefer small components with one job, wired through visible Inspector references.
- Never delete or replace the user's art or scenes. Save a new version next to the old one.
- Never invent or change riddles, unless the user asks for it. The Portuguese riddles are the originals.
- Work in small steps. At the end, explain how to test everything in the editor.

## Code style

The user reads and extends the code, so it must be easy to understand and expand.

- One clear job per script, one class per file, plain descriptive names, short methods.
- Comment the reason, not the obvious. Give each class a one-line summary of what it does and what it needs.
- Add features by adding a component or a ScriptableObject, not by growing one large script.
- No magic numbers and no speculative systems. Remove code that is no longer used.
