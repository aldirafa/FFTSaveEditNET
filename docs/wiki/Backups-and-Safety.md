# Backups and safety

## The .bak file

The first time you save over `card.mcd`, the editor copies the original to `card.mcd.bak`. Later saves leave that copy
alone, so it is always the card from before the first edit.

To go back, close the editor, delete the edited card and rename the `.bak` file to the original name. To start a new
backup, move the old `.bak` file away.

## What is written

The editor writes a complete new file and then swaps it in, so a failed write does not damage the card. Only the values
you changed are different. Saving without edits gives the same file, byte for byte; a test checks this.

## What is not checked

Edited cards have not been tested in the game yet. The editor also allows values the game would never produce, such as
equipment a job cannot wear. Try an edited card in an emulator, on a copy, before you rely on it.
