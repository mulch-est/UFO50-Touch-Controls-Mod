## How to Use

1. Install [UFO50](https://store.steampowered.com/app/1147860/UFO_50/)
	- Locate your UFO50 installation folder. It will be in your `Steam/` folder under `/steamapps/common`
	- **Back up the entire `UFO 50/` folder** (ideally after you have ran UFO50 once)
	- This mod will use only the data.win file in `UFO 50/`, but the entire folder is required when packaging the game as an APK
2. Install [UTMT](https://github.com/UnderminersTeam/UndertaleModTool) CLI
    - GUI is not currently supported
3. Run `mod.csx` from UTMT
	1. Open a command prompt
	2. Navigate to the folder where UndertaleModCli is installed
	3. Execute the mod command
		- `UndertaleModCli.exe load <path to UFO50's data.win> -s <path to this project's mod.csx> -o out.win` (Windows)
    	- `./UndertaleModCli load <path to UFO50's data.win> -s <path to this project's mod.csx> -o out.win` (Linux/Mac)
		- Replace the content in angle brackets as required
4. Replace UFO50's original `data.win` with your new `out.win`
    - Note that it will need to be named `data.win` for UFO50 to function
5. Touch controls should be working at this point -- test them out by launching the game!

## Additional Use

This mod was developed primarily for use on mobile devices. Following the above steps, one may build an APK of their modded copy using the following project: [https://github.com/eboody/UFO50AndroidUnofficial](https://github.com/eboody/UFO50AndroidUnofficial).

Please also note that the above project expects the folder "Textures", not "textures" in your copy of UFO50. If this is not the case, it must be renamed.

## Preferences & Debugging

The file `config.gpp` defines some rudimentary macros which ultimately decide the positioning & collisions for the touch controls, as well as whether debugging information is displayed. This does allow you to adjust the UI layout and button hitboxes in a relatively straightforward manner.

To show debugging information, ensure the first line of `config.gpp` is `DEBUG_MODE = true`.

When editing the touch UI coordinates, note that `SURF_W` and `SURF_H` are the dimensions of the UFO50 display before scaling and should not be changed.

<details>

<summary>Technical note</summary>

These macros are implemented in a confusing manner. Because everything must be positioned relative to room space, "cx" and "cy" are added to every macro ending in "X" or "Y", respectively, which automatically happens at the end of reading `config.gpp`. However, in some cases this addition must occur before the entire file is loaded, which results in me inserting duplicate variables ending in "!" (though in the case of `START_PTS!`, the bang indicates that the value is exceptional -- it is a set of 4 points rather than a Real/Int, which is the case for every other value). Also, using "cx" and "cy" relies on those variables being declared in the current scope, as the camera coordinates, which is the case for the files in `Scripts/`, but is a potential source of errors when adopting this code.

Another important concept to address is `MX_CORRECTION`. This was the source of the main struggle with this project. There is a bug with the GML mouse functions when the scaled size of the game display deviates from the size of the window. It turns out that, while normal mouse input is correctly bounded, touch input can escape into the "black bar area" and is "corrected" by GameMaker by somehow scrunching it in towards the display. One can view this effect in debug mode by comparing the yellow dot (game maker's reading) with the green dot (corrected) in a UFO50 config such as "Fullscreen/Scale=3". "Scale=Fill" will solve the issue, as will Windowed mode since the window's size is reduced to the size of the display. However, when running on the APK build, there is no windowed mode, and "Fullscreen/Scale=Fill" does not function correctly. This may be due to an additional constraint by the game that I also had to discover, which was that the GUI size is set to a 16:9 aspect ratio based on the window height, and smartphones often have a wider aspect ratio. In other words, only when `window_size / lx_scaled_size != 1` OR when `window_w / window_h != 16/9` is there a required correction to GameMaker's reading.

</details>


## Further work

There was an idea to add a debug toggle to the pause menu, but I did not want to stall the project.

Another possibility would be to implement joystick directional input over the d-pad.

## Credit

This mod would not be possible without the incredible work done in this project: [https://github.com/UnderminersTeam/UndertaleModTool](https://github.com/UnderminersTeam/UndertaleModTool)

This mod was primarily created thanks to the following text in [https://github.com/Skyline969/UFO50AndroidUnofficial](https://github.com/Skyline969/UFO50AndroidUnofficial)'s README:

> Implement touch controls (may never happen, need to research injecting objects using UndertaleModTool)

Additionally, the following assets from the Noun Project were used to speed up development:

- d pad by Aurélien Dotpro from [Noun Project](https://thenounproject.com/browse/icons/term/d-pad/) (CC BY 3.0)
- Circle by Rockicon from [Noun Project](https://thenounproject.com/browse/icons/term/circle/) (CC BY 3.0)
- rectangle by Singlar from [Noun Project](https://thenounproject.com/browse/icons/term/rectangle/) (CC BY 3.0)

Finally, AI assistance was used in the form of Gemini and ChatGPT (free tiers).

## Additional Note

Licensed by GPLv3 due to the re-distribution of UTMT scripts, which were edited to avoid prompting the user.
