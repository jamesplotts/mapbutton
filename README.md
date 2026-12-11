# Map Button

**Download:** [railroadermods.com/mod/mapbutton](https://railroadermods.com/mod/mapbutton) (virus-scanned releases), or install and keep it updated with the [Switchyard mod manager](https://github.com/jamesplotts/switchyard).

Source: https://github.com/jamesplotts/mapbutton
Download: https://github.com/jamesplotts/mapbutton/releases
Mod Catalog: https://jamesplotts.github.io/railroader-mods/#mod=mapbutton

A Railroader 0.6 mod. It puts a small, see-through map symbol in the upper-left corner of the screen. Click it and the map window opens. The symbol is hidden while the map is open, and it brightens when the mouse is over it.

## Install

Copy this folder (`MapButton.dll`, `Info.json`) to `Documents\Railroader\Mods\MapButton\`. It's a DLL mod, so turn on **Preferences > Features > Experimental > Allow Unsafe DLL Mods** and restart, then enable it under **Mods** on the main menu.

## How it works

The symbol is drawn in code (no image file), with Unity's immediate-mode GUI, scaled to the screen height. A click calls the game's own `MapWindow.Show()`. No Harmony patches.

## Licence

MIT.
