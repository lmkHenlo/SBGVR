# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and version numbers use Thunderstore's `Major.Minor.Patch` format.

1.0.0 is the first public release. Versions 0.1.0 to 0.2.17 are pre-release test builds that were never published; each was built from the commit that set its version number. Dates are in US Central time.

## [1.6.0] - 2026-12-09

### Added

- **OpenXR controller haptics** (`VR Controls` → `HapticStrength`, default `1`, range `0` to `2`; `0` turns vibration off). Vibrates OpenXR controllers for swing hits, weapon shots, knockouts, nearby explosions and impacts (even with `ScreenShake` at 0), item uses, freezing/chilling, sinking a putt, and rising rumble while charging a swing, the railgun or the fireball.
- **Super Battle Golf 1.5.0 item support:** VR motion aiming, world-space reticles, aim points, motion camera and haptics for the Fireball (including pitch aiming and charge rumble during charge-up), Switcheroo (including controller/head lock-on aiming) and Wall (including controller/head placement and reticle distance matching the wall preview).

### Fixed

- With Meta Quest Touch controllers, the pause prompt shows the left grip button + A (the right grip button + X with `MirrorButtons`) instead of the Menu button. Through SteamVR the Menu button opens SteamVR's menu, so the prompt showed a button that didn't pause; the grip button + A pauses with every runtime.
- World-space timer bars work again on Super Battle Golf 1.5.0 (`TimerBarUi`, which replaced `JumboBurgerGiantFormTimerUi`).
- UI particle effects on screen-space menus (such as the Match Setup → Courses new-course notification badge ring) no longer stretch into diagonal lines in VR: `UIParticle`'s hidden baking camera is now kept non-stereo.

## [1.5.0] - 2026-11-18

### Added

- **Camera distance in VR.** While VR runs, the game's Field of View slider (Settings → Graphics) becomes **Camera Distance**, from 50% to 175% of the game's default distance in 5% steps, saved as `VR Comfort` → `CameraDistance`. In VR the field of view only moved the camera closer or further, the wrong way round for a slider labelled Field of View. In VR the camera now works from the default field of view (60°) and the slider sets its distance directly; walls still pull it in. Your flat-screen field of view isn't changed, and with VR off the slider is the game's own. The railgun scope's zoom in VR also starts from 60°, so it zooms the same for everyone.
- `VR Controls` → `ControllerAimSensitivity` (1): with `MotionCamera` and `ControllerAiming`, how far the aim moves for each degree you turn or tilt the controller while you aim an item, from 0.25 to 3. At 1 nothing changes: the crosshair stays where the controller points. Otherwise aiming still starts where the controller points and moves that many times as far as your hand, and after a shot the aim carries on from where it is.

### Changed

- In VR third person the railgun aims from the third-person camera like the other guns, instead of switching to its zoomed scope; your head moves the view as usual while you aim it. In first person, and on a flat screen, it opens its scope as before.
- The motion camera (`MotionCamera`) works for the Jumbo Burger's giant swing too: while you aim and charge it with the controllers, turning or moving the controller turns the camera, as for the golf club and rocket club.

### Fixed

- Scrolling lists in the menus are clipped to their boxes in VR. The Match Setup course lists ran over the rest of the menu: in VR the screen the menus are drawn on has no stencil buffer, which the game's list masks need. While VR runs, those masks clip to their rectangle instead, so a list box with rounded corners clips square.

## [1.4.3] - 2026-11-18

### Fixed

For Super Battle Golf's 1.4.0 update:

- VR controllers work again. The game's newer Input System starts SBGVR before it's ready itself, so motion controls failed to start, though the log said `[ok] Motion controls`. They now start a moment later, and the log says `Motion controls: reading the controllers.` once they do.
- Weapon reticles are in the world at the aim again, not on the floating screen, and so are icons, name tags, the interaction reticle, the lock-on reticle, airhorn targets, the giant-form timer and text popups. The game moved the code that lays them out, which turned off SBGVR's world-space markers. The weapon reticles and the aim line no longer depend on the icon patch, so a change there can't take them out too.
- The weapon reticles and the aim line are placed after the game moves its camera, which it now does later in the frame, so they don't trail the view by a frame.
- First person reads the character's size from the game's new method; the old one was removed.

### Changed

- If a feature is turned off because one it needs failed, the log says so with a `[skipped]` line.

## [1.4.2] - 2026-11-06

### Changed

- The Meta Quest button prompt icons are redrawn to be easier to read at the size the game shows them: white letters and outlines in the left (blue) or right (orange) controller's colour, with a dark edge for bright scenes. Thumbsticks are a double ring with L or R, triggers are the trigger paddle with LT or RT, grip buttons are a pill with LG or RG, and A, B, X, Y and Menu are round buttons; the grip button combinations show the grip button above the other control. They're SBGVR's own drawings, so `THIRD_PARTY_NOTICES.md` credits Meta's artwork for the controller layout images only.
- SBGVR is on [Thunderstore](https://thunderstore.io/c/super-battle-golf/p/lmkHenlo/SBGVR/). The README and the Thunderstore README say to install and update it with r2modman from there; the GitHub zips still work with **Import local mod**.
- The README's mirrored button table says that through SteamVR the Menu button opens SteamVR's menu, so you pause with the right grip button + X, as the normal table already said for the left grip button + A.

## [1.4.1] - 2026-11-06

### Changed

- The VR runtime files in the mod's folder moved from `patchers\SBGVR\CopyToGame` to `patchers\SBGVR\VrRuntime`, since nothing is copied to the game any more. Nothing else changes. r2modman replaces the folder on update; after a manual update, the old `CopyToGame` folder isn't used and can be deleted.
- The `MotionControls` setting's description and the Thunderstore README say that through SteamVR the Menu button opens SteamVR's menu (pause with the left grip button + A), as the README's table and the controller layout already did, and the `MotionCameraStrength` description says the camera turns about 2° for 8°, since a small dead zone comes first. The README, the Thunderstore README and `THIRD_PARTY_NOTICES.md` have other small corrections.

### Fixed

- In online matches, other players' name tags no longer throw an error every frame. A name tag whose name needed a fallback font (characters TextMeshPro draws as a separate piece) failed to set up, so it tried again every frame; one session's `Player.log` grew to 48 MB. Those pieces are left to TextMeshPro and still draw on top.
- The controller layout panel in the main menu and pause menu follows `MirrorButtons`: with it on, the panel shows the mirrored layout (subtitled "Mirrored buttons"), with each button's mirrored action and the combinations on the right grip button, and with an in-game config editor it switches as soon as the setting changes. Before, it always showed the normal layout, so every label was wrong with `MirrorButtons` on.
- If one feature fails as VR starts or stops, the others still switch on or off; before, the features after it were skipped for the whole session. The log names the feature that failed.

## [1.4.0] - 2026-11-05

### Added

- **Meta Quest button prompts.** While you play with Meta Quest Touch controllers (`MotionControls`), the game's button prompts show the controllers' own buttons instead of an Xbox controller's: Meta's A, B, X, Y and Menu buttons, and Meta's drawings of the thumbsticks, triggers and grip buttons, blue for the left controller and orange for the right one. Each prompt shows the button that does that action, following `MirrorButtons`; interacting (and leaving the golf cart) shows pressing the left thumbstick, which does it like the X button, and the D-pad and the scoreboard show the grip button held with the thumbstick or button. The prompts appear, move and fade as before; only their icons change, and they go back to the game's icons as soon as you use a gamepad, keyboard or mouse. Pressing the left thumbstick sends X rather than the gamepad's left stick press, so a prompt for that (the golf cart's honk) keeps the game's icon. Other VR controllers keep the game's icons. The icons are drawn from Meta's Meta Quest Touch Plus line art under Meta's Art Attribution License 1.0 (see `THIRD_PARTY_NOTICES.md`).

### Changed

- **Nothing is written to the game folder any more.** UUVR's VR runtime (the OpenXR and OpenVR libraries, their Unity subsystem manifests and SteamVR's settings) stays in the mod's own folder: instead of copying it into `Super Battle Golf_Data` each time the game starts, UUVR's patcher points the game's lookups of those files at the mod's copies (`GameFolderRedirect` in `uuvr/Uuvr.Patcher`), and logs each one as `SBGVR Redirect`. Copies an earlier version put in the game folder aren't used, and aren't removed either: delete them as described under Uninstalling in the README.
- `THIRD_PARTY_NOTICES.md` credits the Meta Quest Touch Plus controller artwork in the controller layout image under Meta's [Art Attribution License 1.0](https://developers.meta.com/vr/licenses/art-1.0/), with its copyright notice, lists the files that contain it, and says that licence doesn't cover Meta's names, trademarks or logos and that SBGVR isn't affiliated with, sponsored by or endorsed by Meta. Both READMEs, the controller layout tool's README and the artwork file itself point to it. The mod itself is unchanged.

## [1.3.2] - 2026-10-30

### Changed

- The controller layout panel (main menu and pause menu) shows the left Menu button as opening the Steam menu, which is what it does through SteamVR (pause with the left grip button + A), calls the motion controller the dominant controller (the one `DominantHand` picks), spells out the left grip button's combinations, and leaves out the artwork credit line (Meta's artwork is still credited in `THIRD_PARTY_NOTICES.md`).

- With `MotionCamera` and `ControllerAiming` on, while you aim an item with the controllers, in third or first person, turning or tilting the controller turns the camera by the same angle (1:1, with no limit, and smoothed so hand tremor doesn't shake the view while quick turns still follow closely), and weapons aim along the camera, as the golf club's swing does. Before, weapons aimed along the controller and the camera stayed put. While a shot fires the tilt holds still (not while the railgun charges); after each shot, if you're still aiming, the aim goes back to where the controller points, and when you stop aiming, the camera's tilt eases back to where it was before you aimed, exactly, however often you aim and fire. Left and right stays where you turned it. In first person the tilt eases back to level, and while you aim your character faces the camera rather than your head. The railgun's scope from third person works the same way, and closing it eases the third-person camera back to its tilt from before. Golf swings, the rocket club, the Jumbo Burger and gamepad, keyboard and mouse aiming are unchanged.

### Fixed

- Weapon aiming with the controllers (`MotionCamera` and `ControllerAiming`) starts where the controller points: when you start aiming, the camera turns to it over 0.15 s, then follows the controller 1:1 as before. Before, the aim started wherever the camera faced, as far from your controller as you happened to hold it, and because the aim then sat at a different height than your hand, the same turn of your hand moved the aim further or less far than the controller (1.16 times as far with the controller held 30° down, 1.41 times at 45°). Now the aim moves exactly as far as the controller does, and after each shot it goes back to where the controller points. When you stop aiming, the tilt still eases back to where it was before you aimed. All weapons, in third and first person and the railgun's scope; golf swings are unchanged.

- Gun crosshairs (dueling pistol, elephant gun, rocket launcher, railgun) sit exactly where the shot will go: at the game's own aim point, with the gun's own range and the surfaces it can hit. SBGVR's separate raycast could put them on a surface the shot passes through, on something between the camera and your character in third person, or at a fixed 50 m in the sky, which from your eyes is a different place, since the aim starts at your hand. Aiming far to the side of your character shows where the shot goes after the game turns your character. Other crosshairs are unchanged.
- The railgun's scope zooms in VR again, by the same magnification as on a flat screen: the game narrows the camera's field of view from your Field of View setting to the scope's, which a headset ignores, so the scope didn't zoom at all. SBGVR now narrows each eye's view by the same ratio, following the game's own zoom-in, and stops the moment the scope closes. Your whole view zooms, as on a flat screen. It zooms only while the scope's view is locked to the aim (below), so your head never turns a zoomed view. The floating screen, markers, crosshairs (including the scope's own) and the aim line keep their size and place. Other weapons don't zoom and are unchanged.
- While you aim the railgun and the camera is its aim (with the controllers, while the motion camera steers it; or the scope from third person), in third or first person, your headset no longer moves the view or the aim: its turn and up and down tilt are left out of the view, so it looks exactly where the shot goes, while tilting your head toward a shoulder only turns the picture around the line of sight, as in normal VR, so the horizon stays level with the room and the crosshair stays put, and moving your head no longer shifts the aim (the railgun's aim starts at the camera, as on a flat screen, rather than at your hand placed relative to your head). The controller (with `MotionCamera`), thumbstick or mouse turns it. This holds from the frame the camera becomes the aim, through the shot, and normal head tracking returns on the frame it stops; during the camera's move into the scope, in a golf cart or with `MotionCamera` off, the controller aims and your head looks around as usual. Only how the view is drawn and where the aim starts change: no camera is turned and your character isn't moved, so repeated aiming can't build up a turn, and the headset's own tracking is untouched. In SBGVR's first person without the motion camera your head still aims (and looks up and down), so it isn't locked there. Other weapons and the golf cart are unchanged.
- While your smoke bomb hides you, the floating screen no longer has a purple frame around it. The game draws the smoke bomb's purple look on every camera that uses its main renderer, including the UUVR camera that draws the floating screen's picture, so the effect's noisy purple edge was painted around the floating screen. That camera now skips it; your view is still tinted purple as before.

## [1.3.1] - 2026-10-29

### Fixed

- With `FullViewFades` on, the game's fade from black into the main menu now shows in VR (the game uses it when it starts by joining a Steam lobby, for example from an invite). The game's own fade was hidden and its replacement was never drawn. The controller layout panel still isn't dimmed by it.
- `MarkersOnTop` draws markers over scenery and characters again, as the game draws its HUD on a flat screen: the ball and hole icons, name tags, distance labels and the other world-space markers were covered by terrain and player characters even with it on. The copies of their materials that SBGVR draws them with only set "ignore depth" when the shader declared that setting, which Unity's UI and TextMeshPro shaders don't. They're also drawn after the game's see-through effects and glows now (such as the glow around item boxes), which no longer show over them. With `MarkersOnTop` off, scenery and effects cover markers as before.
- A controller that reports an unset (all-zero) pointing pose can no longer make weapons aim along a fixed world direction for that frame.

### Changed

- If a game update moves the check behind `MarkerViewAngle`, only that wider view angle is lost; world-space markers, reticles, the aim line and lock-on markers keep working.
- World-space markers, and `PlayersCoverMarkers`, no longer allocate memory every frame, which means fewer garbage collection pauses.
- `SBGVR.dll` no longer records the folder it was built in, so builds of the same commit are identical.

## [1.3.0] - 2026-10-29

### Added

- The main menu and the pause menu show the VR controller layout (`VR HUD` → `MenuControls`, on with `MotionControls`): every button on both controllers and what it does, on a panel just below the floating screen, from the moment the game starts and whenever the pause menu is open. It never covers the menu, and the menu's fades don't dim it. `MenuControlsSide` moves it to the left or right of the screen.

## [1.2.0] - 2026-10-29

### Added

- First person in VR (`VR First Person` → `FirstPerson`, off by default): see the game through your character's eyes. Switch with F5 (`FirstPersonKey`) or, with the controllers, by holding the left grip button and pressing the right thumbstick (`FirstPersonControllerToggle`); the choice is remembered.
  - You look up and down with your head; the thumbstick only turns you, smoothly by default (`FirstPersonTurn` = `Smooth`, or `Snap` with `SnapTurnAngle`).
  - Walking goes where your head looks. Without the controllers, weapons aim where you look.
  - Golf swings aim like in third person: the aim starts where you're looking when you start aiming, then your head doesn't move it, and the thumbstick turns it smoothly, even with snap turning.
  - The motion camera (`MotionCamera`) fine-tunes golf club and rocket club swings in first person too, by turning or moving your controller, as in third person. Tilting the controller does nothing in first person.
  - Your own character is hidden while in first person, as the game does for the railgun's scope. Nothing is sent to other players.
  - The view goes back to third person while you're knocked out, respawning or spectating, and the hole overview plays as usual, each returning to first person afterwards.
  - In a golf cart, the view faces the front of the cart; the thumbstick doesn't turn it.
  - Your eyes are 1.5 m above your character's feet; `FirstPersonEyeOffset` raises or lowers them.

### Changed

- New defaults: `VR Comfort` → `ScreenShake` is `0.25` (a quarter of the game's shake; was `0`), `VR Comfort` → `CameraTransitions` is `Game` (the game's own camera moves; was `Fast`) and `VR HUD` → `PlayersCoverMarkers` is `false` (markers stay on top of player characters; was `true`). A settings file you already have keeps its values; change them there, or delete those lines to get the new defaults.
- Pressing the right thumbstick while holding the left grip button now switches first person instead of dropping your item (pressing it alone still drops it). Turn `FirstPersonControllerToggle` off to keep the old behaviour.
- The weapon aiming patches are now always applied, so first person can aim with your head; while neither controller aiming nor first person applies, weapons aim along the camera exactly as before.

## [1.1.1] - 2026-10-25

### Changed

- `VR Controls` → `MotionControls` is on by default, so VR controllers work as a gamepad, aim weapons and turn the camera while aiming swings without changing any settings (OpenXR only; with OpenVR the controllers still don't work).
- `VR HUD` → `AimLine` is off by default. Turn it on to draw the white line from your hand to the weapon reticle.
- A settings file you already have keeps its values; change them there, or delete those lines to get the new defaults.
- Controller aiming and the motion camera only work while you're playing with the controllers. After you use a gamepad, keyboard or mouse, weapons aim along the camera and the controllers don't turn it, until you use a controller again. Before, a held or awake controller could aim weapons while you played with something else.

### Fixed

- Changing `DominantHand` while the game runs (with a config editor) now switches the aiming controller straight away; it used to keep the old hand until that controller disconnected.
- If setting up OpenXR controller input ever fails, VR still starts, without controllers, and the error is logged. Before, such a failure would have stopped VR from starting.

## [1.1.0] - 2026-10-24

Motion controls are tested on Meta Quest 3 with OpenXR, not yet on Valve Index or Steam Frame. They don't work with OpenVR.

### Added

- Motion controls, off by default: `VR Controls` → `MotionControls`. They work with UUVR's default runtime, OpenXR; with `Preferred VR APi` = `OpenVr` the controllers don't work (a known issue). While VR runs, your VR controllers work like a gamepad, so the game's gamepad controls, menus and your gamepad rebinds all apply; a real gamepad, keyboard and mouse still work. Holding the left grip button turns the right thumbstick into a D-pad and A and B into pause and scoreboard. Pressing the left thumbstick interacts, like X; the golf cart's honk has no controller input. Controllers without face buttons use touchpad clicks. The README lists every button.
- OpenXR reports controllers again. UUVR's copy of the Unity OpenXR plugin left out the code that asks the OpenXR runtime for controller input; SBGVR restores it from the plugin's 1.4.2 source, with the Oculus Touch, Valve Index, HTC Vive, Windows Mixed Reality and Khronos simple controller profiles. It's only used with `MotionControls` on.
- Aiming with your controller: `VR Controls` → `ControllerAiming` (on), `DominantHand` (`Right`) and `ControllerAimPitch` (0). With `MotionControls` on, weapons aim where your dominant hand's controller points while you aim or use them: the dueling pistol, elephant gun, rocket launcher and its lock-on, railgun, freeze bomb and thunderstorm. The world-space reticle follows the same aim, and your character turns to face it when you fire. Golf swings still follow the camera.
- Motion camera: `VR Controls` → `MotionCamera` (on), `MotionCameraStrength` (0.25), `MotionCameraMovement` (2° per 10 cm), `MotionCameraMaxYaw` (30°) and `MotionCameraMaxPitch` (0°). With `MotionControls` on, while you aim and charge a golf club or rocket club swing, turning or moving your dominant controller sideways turns the camera left or right, like the right thumbstick; with `MotionCameraMaxPitch` above 0, tilting it also looks up or down. Your character faces the camera while aiming, so this fine-tunes the swing through the game's own aiming. It stops when you swing.
- `VR Controls` → `MirrorButtons` (off): mirrors the motion controls button layout left to right, for example for left-handed play with `DominantHand` = `Left`. The Menu button stays on the left controller.
- `VR HUD` → `AimLine` (on): while you aim the dueling pistol, elephant gun, rocket launcher or freeze bomb, a thin white line runs from your character's hand to the reticle. It follows both as they move, is drawn at the right depth for each eye, keeps the same thickness near and far, and is hidden by scenery in between.

### Changed

- `VR Comfort` → `FlashFrames` is on by default, so a flash camera blinds you in VR as it does on a flat screen. Turn it off to keep the view clear. A settings file you already have keeps its value; change it there, or delete the line to get the new default.

### Removed

- The F3 key that turned VR off and on. It didn't work in this game, so VR now stays on from when the game starts until it closes. To play on a flat screen, disable SBGVR in your mod manager.

## [1.0.2] - 2026-10-24

### Changed

- Install instructions point to [GitHub Releases](https://github.com/lmkHenlo/SBGVR/releases) instead of Thunderstore.

## [1.0.1] - 2026-10-24

### Changed

- New package icon: a player character from the game.

## [1.0.0] - 2026-10-24

### Changed

- First public release. The mod itself is unchanged from 0.2.17, the last pre-release test build, which players tested on Steam Frame, Valve Index and Meta Quest 3.
- The READMEs no longer call SBGVR experimental, and they list the tested headsets.
- Install instructions start with installing from Thunderstore; installing a local build is still described.

### Added

- Credits: UUVR's modified copy (version, upstream commit and licence), the testers, and how Claude, an AI model made by Anthropic, was used to develop SBGVR.
- `THIRD_PARTY_NOTICES.md` says what was changed in SBGVR's copy of UUVR, by whom and when, as UUVR's licence (GPL-3.0) asks of modified copies.
- The source is public at <https://github.com/lmkHenlo/SBGVR>, linked from the Thunderstore page, as UUVR's licence asks of anyone distributing the compiled mod. Questions and bug reports can go to its issues.

## [0.2.17] - 2026-10-23

### Removed

- The game's field of view in VR (`VR Graphics` → `FieldOfView` and `RailgunZoom`, added in 0.2.16). Values above 60 stretched the view enough to cause nausea in the headset. The headset sets the field of view again, as in 0.2.15, and the railgun's aim doesn't zoom in VR. Those two settings stay in `com.sbgvr.cfg` until you delete them, but nothing reads them.
- The flat-screen fix from 0.2.16 is undone with it: after turning VR off with F3, the Field of view slider again doesn't change the view.

## [0.2.16] - 2026-10-23

### Added

- The game's field of view in VR. `VR Graphics` → `FieldOfView` (`Setting` by default) makes the game's Field of view slider work in VR. At the game's default of 60 you get the headset's own view; higher values show more of the world, squeezed into the headset, and lower ones magnify it. `Headset` keeps the headset's view, and `Game` also follows the game's own changes, such as the overview camera. The floating screen, markers and reticles keep their size, and icons turn into edge arrows at the new edge of the view.
- `VR Graphics` → `RailgunZoom` (on by default): the railgun's aim zooms the view in VR, as it does on a flat screen. While the view is magnified, the eyes are drawn closer together by the same amount, so it stays easy to focus.

### Fixed

- After turning VR off with F3, the Field of view slider didn't change the view on the flat screen. UUVR blocked every field of view change, not only while VR runs.

## [0.2.15] - 2026-10-23

### Added

- This changelog.

### Changed

- The package description is shorter and matches the README's.
- The README follows the [Standard Readme](https://github.com/RichardLitt/standard-readme) specification. It now has install and usage examples, how to update and uninstall, and how to contribute.

## [0.2.14] - 2026-10-23

### Fixed

- Weapon reticles and the orange lock-on reticle could be partly hidden. Player characters in front of them covered them, including your own character in third person. With `MarkersOnTop` off, they also sank into the surface they sit on. They're now always drawn on top of scenery, characters and effects. Menus and fades still cover them.

## [0.2.13] - 2026-10-23

### Added

- The orange lock-on reticle (homing shots from a full-power swing, and the rocket launcher) is drawn in the world on its target, instead of doubled on the floating screen. So are the airhorn's target indicators, the Jumbo Burger giant-form timer and pop-up text. When the game stops updating one of them, it goes back to the HUD and is hidden there, rather than staying where it was in the world.

## [0.2.12] - 2026-10-23

### Added

- Weapon reticles are drawn in the world at the point you're aiming at, instead of doubled on the floating screen. This covers the dueling pistol, elephant gun, rocket launcher, freeze bomb, flash camera, thunderstorm and railgun reticles, and the "can't use here" one. The reticle sits where the aim meets something: 50 m away when it meets nothing, and always between 2 m and 150 m. It glides between distances and keeps its floating-screen size.
- `VR HUD` → `WorldSpaceReticles` (on by default) turns this off.

## [0.2.11] - 2026-10-23

### Fixed

- Player characters and their faces flickered, and parts of them disappeared, while markers moved behind them. Characters are drawn once again, as usual. They now cover the markers behind them through a stencil mask instead of being drawn a second time.

## [0.2.10] - 2026-10-23

### Added

- Diagnostics log the game's RenderObjects renderer feature: when it draws, what it draws and its depth settings.

### Fixed

- Item effects showed through menus on the floating screen and through full-view fades. The floating screen (a change to UUVR) and the fades are now drawn after every other see-through object.

## [0.2.9] - 2026-10-23

### Added

- Known issue in both READMEs: how to stop the SteamVR menu opening when the game starts or a match begins, by turning off Steam's Desktop Game Theatre for the game.

### Fixed

- See-through parts of player characters, such as the shield on the chest, flickered while markers moved behind the character.

## [0.2.8] - 2026-10-23

### Fixed

- Distance labels on markers still drew over the player characters in front of them.

## [0.2.7] - 2026-10-23

### Fixed

- Player characters didn't cover the ball and tee markers, or marker text, behind them.
- A ball's icon and name tag weren't covered by the ball's own player. Only a player's own name tag and teammate icons are exempt now.

## [0.2.6] - 2026-10-23

### Added

- `VR HUD` → `PlayersCoverMarkers` (on by default): a player character in front of a marker covers the part of the marker behind it, while scenery still doesn't hide markers. A name tag or teammate icon isn't covered by the player it belongs to.

### Removed

- `VR HUD` → `HideMarkersOverPlayers`, replaced by `PlayersCoverMarkers`. Markers stay visible instead of fading out.

## [0.2.5] - 2026-10-23

### Added

- `VR HUD` → `HideMarkersOverPlayers` (on by default): a marker fades out while it's drawn over a player character, and back in afterwards. Markers for targets behind a player no longer cover that player. A name tag or teammate icon isn't hidden by the player it belongs to.

## [0.2.4] - 2026-10-23

### Added

- `VR Graphics` → `AmbientOcclusion` (on by default). Turn it off for a higher frame rate in VR.

### Changed

- Ambient occlusion is drawn in VR again, correctly for each eye: at the eye's size, with its off-centre view. If the fix can't be applied (after a game update, say), ambient occlusion stays off in VR, as in 0.2.3.

## [0.2.3] - 2026-10-22

### Fixed

- Black areas covered nearby scenery and your character, moving with you and the headset. The game's ambient occlusion was sized for the game window rather than each eye, so it's now off in VR.

## [0.2.2] - 2026-10-22

### Fixed

- Markers, including interaction prompts such as Set Up Match, showed through menus on the floating screen, such as Match Setup.

## [0.2.1] - 2026-10-22

### Fixed

- The pause menu, and the settings opened from it, were blurred and unreadable in VR. The game's menu blur is now off while VR runs.

## [0.2.0] - 2026-10-22

### Added

- `VR Comfort` settings, which only apply while VR runs:
  - `ScreenShake`: camera shake as a share of the game's own setting. 0 by default: no shake.
  - `ImpactFrames` and `FlashFrames`: the game's full-screen flashes, off by default. The CRT effect is always off in VR.
  - `CameraTransitions`: camera moves between views play as in the game (`Game`), in about a third of the time (`Fast`, the default) or as a cut (`Instant`).
  - `MenuBackground`: `Still` (the default) holds the main menu's background scenes still; `Moving` keeps the game's pans.
  - `FullViewFades` (on by default): the game's fades darken your whole view, not just the floating screen.
  - `RecenterKey` (F4 by default): turns the view so the direction you're facing becomes straight ahead.
- World-space markers: icons (your ball, the hole), name tags and the interaction reticle are drawn in the world at their target, at the right depth for each eye, instead of doubled on the floating screen. Their settings are in `VR HUD`: `WorldSpaceMarkers`, `MarkersOnTop`, `MarkerScale` and `MarkerViewAngle`.
- Each SBGVR feature is applied on its own. If one fails to load (after a game update, say), it's turned off and logged, and the rest keep working.

### Fixed

- The main menu disappeared from the headset when its background scene changed. UUVR kept following a camera that had stopped rendering.
- UUVR rebuilt itself while the game was quitting.

## [0.1.0] - 2026-10-22

### Added

- First test build. It packages Raicuparta's Universal Unity VR (UUVR) v0.4.0 as a BepInEx 5 Thunderstore mod for Super Battle Golf, built against the game's own assemblies. It starts VR with the game (F3 turns VR off and on), follows the headset, and shows the game's 2D interface on a floating screen.
- Changes to UUVR for this game:
  - Its Canvas redirect UI mode works with the game's UI library.
  - Its patcher removes leftover copies of `ucrtbased.dll` and `OVRPlugin.dll` from the game folder.
  - The package includes only the 64-bit VR libraries the game loads.
- The `com.sbgvr` plugin, which logs VR, camera, renderer and frame rate details for bug reports. The `Diagnostics` → `Enabled` and `PerformanceLogInterval` settings control it.
- `build.ps1` and `SBGVR.proj`, which build everything and make the Thunderstore zip.
- `THIRD_PARTY_NOTICES.md`, with the licences of the bundled VR libraries.
