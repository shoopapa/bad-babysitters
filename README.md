# Bad Babysitters

<!-- download -->
![Bad Babysitters](Best/1.jpg)

## Download
**[Windows](https://github.com/shoopapa/bad-babysitters/releases/latest/download/BadBabysitters-Windows.zip)** or **[Mac](https://github.com/shoopapa/bad-babysitters/releases/latest/download/BadBabysitters-Mac.zip)**. Everybody needs the same version.

- **Windows:** unzip the whole folder, run `Bad Babysitters.exe`. If Windows warns about an unknown app: More info, Run anyway. Allow it on private networks when the firewall asks.
- **Mac:** unzip, open the app. If macOS blocks it: System Settings, Privacy & Security, Open Anyway. Allow the local network when it asks.
- **Together:** one person picks Host a game. Everybody on the same network sees it in the list, or types the host's IP (shown in the host's pause menu). There is no built-in internet play.

The builds are unsigned, and were made and tested on a Mac: the Windows version has not been run on a PC yet.
<!-- /download -->
Co-op horror comedy for 1-8 players. You babysit a grown man in a suit who is a baby. Feed him, pick him up, and fire him at whatever comes for him. Five places, five bosses, about 20-30 minutes.

## How to play
1. The food he wants floats above his head. Carry it to his mouth.
2. Food loads him. Pick him up, aim his mouth at the boss and press right mouse.
3. A boss gets used to a food and glows in its colour. That food now bounces off: feed him the other one.
4. If he cries, monsters come. Pick him up to calm him.
5. Torchlight burns monsters away. Someone should carry one.

The line at the top of the screen always says the next step, with a small marker on the thing it means. Hold TAB to read it again. With friends, a smaller blue line tells you your own job. Level 1 teaches all of this before anything attacks.

| Food | Glow | He does |
|---|---|---|
| Bananas | yellow-green | vomit |
| Cake | pink | scream |
| Tin cans | blue | drool that pulls |
| Gas can | orange | fire burp |

## Controls
WASD walk, Space jump, hold **left mouse** to grab (things, him, friends), **right mouse** to use (fire him, switch a torch, throw anything else), **E** throws him to a friend, TAB shows the goal, Esc is the menu. The host can jump to a level with F1-F5.

## The bosses
1. **The house, a man living in a clock.** He leans back before he charges. Break the glass, then fill the works. In the second half the bell turns back time: fire right after it rings.
2. **The hospital, the night nurse.** She can't see, she listens. Throw something noisy, and fire when she puts her ear down. Later, when her mouth opens. When the lights go out, stand still.
3. **The theatre, a coat rack of people.** Drool pulls them off, fire scatters them. They climb back on unless a torch shines on it.
4. **The cabin, another babysitter.** Her baby is bigger. Fire into his mouth when it flashes, then at her while she swings him.
5. **Home, his parents.** They take the roof off. Fire at their hands, then put him to bed: music on, him in the crib, and lure the hands somewhere else. Lift him out when a hand comes for him.

## For developers
`./build.sh win` builds Mac and Windows. `./test.sh name -level 2 -bots 3 -quit 60 -fast 3 [-friend]` plays a hidden, silent copy with bots; pictures and logs land in `Shots/name`. Never start the app itself for tests.

Credits: see [CREDITS.md](CREDITS.md).
