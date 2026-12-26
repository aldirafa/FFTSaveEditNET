# Backups and safety

## The .bak files

Every time you save over `card.mcd`, the editor first copies the card to a new file named after the date and time, such
as `card.mcd.20261226-232105.bak`. It never overwrites or deletes a backup, including `.bak` files made by other programs.

To go back, close the editor and the emulator, delete the edited card and rename the backup you want to the original name.
The oldest backup is the card from before the first edit. Each one is 128 KB; delete those you no longer need.

## What is written

The editor writes a complete new file and then swaps it in, so a failed write does not damage the card. Only the values
you changed are different. Saving without edits gives the same file, byte for byte; a test checks this.

## What is not checked

Edited cards have not been tested in the game yet. The editor also allows values the game would never produce, such as
equipment a job cannot wear. Try an edited card in an emulator, on a copy, before you rely on it.
