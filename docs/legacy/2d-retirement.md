# Sonder 2D Retirement Criteria

The 2D/GDScript implementation remains in the repository as a legacy reference until all criteria below are true:

- [x] `res://scenes3d/main_3d.tscn` is the default main scene.
- [ ] 3D M1 manual playtest passes.
- [x] C# logic tests pass.
- [x] Legacy GUT tests pass at the time of freeze.
- [x] The C# content loader consumes all production JSON content.
- [x] No new gameplay work is being added to 2D.
- [ ] A separate cleanup branch removes 2D files and confirms 3D still runs.

Deletion target:

- Delete 2D only after one stable 3D development cycle after the default-main-scene switch.
- Keep `data/content/` because it is shared production content, not legacy 2D content.
