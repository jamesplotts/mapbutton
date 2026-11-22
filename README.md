# Map Button

Source: https://github.com/jamesplotts/mapbutton
Download: https://www.nexusmods.com/railroader/mods/2398 (or the GitHub releases)

A Railroader 0.6 mod. It puts a small, see-through map symbol in the upper-left corner of the screen. Click it and the map window opens. The symbol is hidden while the map is open, and it brightens when the mouse is over it.

## Install

Copy this folder (`MapButton.dll`, `Info.json`) to `Documents\Railroader\Mods\MapButton\`. It's a DLL mod, so turn on **Preferences > Features > Experimental > Allow Unsafe DLL Mods** and restart, then enable it under **Mods** on the main menu.

## How it works

The symbol is drawn in code (no image file), with Unity's immediate-mode GUI, scaled to the screen height. A click calls the game's own `MapWindow.Show()`. No Harmony patches.

## Licence

MIT.
