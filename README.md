# Z2Randomizer Archipelago Edition
AP fork of the Zelda 2 Randomizer originally by Digshake ([Twitch](https://www.twitch.tv/digshake)\) and currently maintained by Ellendar ([Twitch](https://www.twitch.tv/ellendar)\).
AP fork maintained by Chadbert ([Twitch](https://www.twitch.tv/chadbert)\)

Original source is at https://bitbucket.org/digshake/z2randomizer/src/master/
Upstream source is at https://github.com/Ellendar/Z2Randomizer/

## AP Instructions

Here are the steps to generate the Z2R seed, ROM, and the needed YAML file:
1. You will need the latest AP world as well as the Z2Randomizer build for your particular operating system from the [releases](https://github.com/chadbert-dev/Z2Randomizer/releases) page. This version of the Z2Randomizer is a fully portable version so there is no Windows installer available.
1. Launch the Archipelago launcher
    1. Select the Misc section
    1. Click the Open button on Install APWorld
    1. Select the downloaded z2r.apworld
1. Launch the randomizer and pick the flags that you want. Most normal features have been validated. Currently Mario Mode and Flute Warp have not been.
1. Select the new Archipelago tab at the top
    1. Enable Archpelago Mode
    1. Change the default Slot name/player name
    1. Be sure to check the progression balancing setting.
    1. If you are playing with games that have a lot of checks, you can choose to select the "Prioritize palace items" option to set all palace locations as priority locations. This will likely be expanded in the near future to support other types of locations as well.
1. Make sure that you have changed the Seed with a new random seed.
1. Click Generate
    1. This will generate both the new ROM file and the necessary YAML file for generating the multiworld.
    1. The files are saved to the ROM save folder which you can change from the settings menu. The default location may be different based on your operating system. I would check the folder that you loaded your copy of Zelda 2 from as well as the folder that the randomizer is in. The safest thing to do is to set the ROM save folder.
    1. If you are the host and are generating locally, there is a Save to Players folder button which will save the generated YAML file which should save the file to your Archipelago/Players folder automatically based on default AP install locations or configuration locations depending on OS.

To generate the multiworld, the person generating will need to generate locally and will need to install the z2r.apworld from the first step above. The hoster will not need Zelda 2 nor will you need to send your randomized game. You only need to send the apworld (if they don't have it) and the generated YAML file. Once the host creates the room for the multiworld, you can then follow the steps below for playing the game. There will be no patch available in the multiworld room. The generated YAML file will contain the flags, seed, and randomizer version used to generate the locally randomized game. These can be used to generate a new copy if the previous one has been lost or deleted. You can validate the newly regenerated one using the hash provided in the YAML file.

To play the game once a multiworld has been created and started:
1. You will need to use Bizhawk. This has been tested with versions:
    - 2.11.1 on Linux (Omarchy - AMD64)
    - 2.8 on Windows 11
1. Launch Bizhawk
1. Launch the Archipelago Launcher
1. Open the Bizhawk client
1. Load your randomized Zelda 2 game generated from above
1. In Bizhawk go to Tools -> Lua Console
1. Open the connector_bizhawk_generic.lua file that is in your Archipelago/data/lua folder.
    - On Linux this is found at ~/.local/share/Archpelago/data/lua/
    - On Windows this is found at C:\ProgramData\Archpelago\data\lua\
    - On MacOS, this will be found at your cloned location of the AP repository under {repository}/data/lua
1. Make sure the URL in the AP Bizhawk client window is set to the location of the hosted multiworld.
1. Click connect
1. Play the game
1. Completion is when the player loses control of Link after defeating Dark Link

Additional notes:
> As an interesting option, if you go to the Hints tab and select Generate Spoiler, you will be provided with the overworld maps as well as any palace layouts with locations of items and bosses as long as the palace layout is not "Recontructed". This will not give you what AP items are located at those locations. This can be very useful for async multiworlds where you don't want to draw a paper map.

> The releases includes a modification of the emotracker tracker pack for Z2R that was originally developed by dududedude. This just fixes layout issues with Poptracker and enables the Poptracker AP based autotracking.

## AP implementation credits
Main developer: Chadbert
Additional development: TheGobOne

Playtesting:
- Jaylow
- Sawneyrath
- Von

## AI Disclosure
The Archipelago features were developed with the help of AI. Specifically we have used Anthropic's Claude Code and Opus 5.5 as well as Sonnet 5.5. The usage of this has been limited to AP features only. Code changes are reviewed by a software engineer with more than 20 years of experience.

AI is only used for writing code, fixing bugs, and writing patch notes. It is not going to be used to create art. We fully believe that art is inherently human.

[Download](https://github.com/chadbert-dev/Z2Randomizer/releases) - Download the latest version.

[Discord](https://discord.com/invite/BsK47Nsrde) - Questions? Requests? Memes? Come visit our discord server.

[FAQ](https://github.com/Ellendar/Z2Randomizer/blob/main/FAQ.md) - Check out the FAQ for this update.

[Options](https://github.com/Ellendar/Z2Randomizer/wiki/Flags-Reference) - What do all these flags mean? Detailed descriptions are available here.

[Changelog](https://github.com/Ellendar/Z2Randomizer/blob/main/PatchNotes.md) - See a list of the most recent updates to the base randomizer.

[Report A Bug](https://github.com/chadbert-dev/Z2Randomizer/issues/new) - Let us know about a problem.

[Thanks](https://github.com/Ellendar/Z2Randomizer/blob/main/Thanks.md) - These people helped make the randomizer possible...
