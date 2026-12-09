# SBGVR test plan

For each build, with SteamVR running and SteamVR set as the OpenXR runtime:

1. Start the game from r2modman. In `LogOutput.log`, `SBGVR Redirect` says `VR runtime files are read from:` the mod's `VrRuntime` folder, then `The game folder has no copies of the VR runtime` (or a `WARNING` listing copies left by version 1.3.2 or earlier), `SBGVR <version> loaded` appears, and every SBGVR feature line starts with `[ok]` (none with `[FAILED]` or `[skipped]`). `Player.log` (in `%USERPROFILE%\AppData\LocalLow\Brimstone\Super Battle Golf`) has no exception with `SBGVR` in its stack trace: Unity writes errors from SBGVR's components there and not to `LogOutput.log`. `Super Battle Golf_Data` gets no new files: no `UnitySubsystems` folder, no `StreamingAssets\SteamVR` and no VR libraries in `Plugins`.
2. Main menu:
   - The game shows in the headset and follows your head.
   - The menu stays readable while the background scenes change, and each scene holds still.
   - The fade between scenes darkens the whole view behind the menu.
   - The mouse cursor is visible, and clicks land where it points.
3. Settings, lobby and match setup menus work, and item effects don't show through them. In Match Setup → Courses, both course lists stay inside their boxes while you scroll them. Joining or leaving a match fades the whole view.
4. Play a hole: teeing off, aiming, the swing power bar, the ball flight camera, the hole overview, spectating and the golf cart. Camera moves between views use the game's own sweep (`CameraTransitions` = `Game`).
5. Markers:
   - Your ball's and the hole's icons sit on their targets at every distance, including close up, without doubling. So do name tags and the interaction reticle.
   - Icons for targets behind you show as arrows at the edge of the floating screen.
   - Opening a menu (Match Setup, say) covers the markers behind it, including interaction prompts such as Set Up Match.
   - A player character, including yours, covers the parts of markers behind it, and markers in front of a character stay on top of it. Hills and trees still don't hide markers.
   - Name tags aren't covered by their own players.
   - In an online match with other players, the game's `Player.log` (`%USERPROFILE%\AppData\LocalLow\Brimstone\Super Battle Golf`) has no `NullReferenceException` from `WorldMarker`, and names with characters from other alphabets draw on top like the rest.
   - A shield or emblem on a character stays steady while markers pass behind it.
6. Weapon reticles:
   - Every weapon reticle sits on what you're aiming at, single and sharp, not doubled: dueling pistol, elephant gun, rocket launcher, freeze bomb, flash camera, thunderstorm and railgun.
   - Sweeping the aim from near to far moves them smoothly in depth.
   - No scenery, character (including yours) or effect ever covers any part of them; menus and fades still do.
   - The orange lock-on reticle (full-power swings, rocket launcher) sits on its target, single. So do airhorn target indicators, the giant-form timer and pop-up text.
   - The railgun's zoomed reticle sits on the aim, and the view zooms while its scope is locked to the aim (step 16).
   - With `AimLine` on (it's off by default): while aiming the dueling pistol, elephant gun, rocket launcher or freeze bomb, a thin white line runs from your character's hand to the reticle. The railgun, thunderstorm and flash camera show no line. It stays attached to both as you move, turn and change the aim, looks single and steady in the headset at any distance, and disappears when you stop aiming. With `AimLine` off (the default), there's no line.
7. Ambient occlusion:
   - No black areas cover nearby scenery or your character when you look around or move.
   - Ambient occlusion (soft shading where surfaces meet, under your character and in corners) looks the same in both eyes, and doesn't smear or flicker when you turn your head.
   - The log says `Ambient occlusion: draws for each eye in VR` and `drawn for each eye at 2528x2704` (your headset's eye size).
   - With `AmbientOcclusion` off, the frame rate goes up.
8. Explosions near you don't flash the view, and shake the camera only a little (a quarter of the game's shake, `ScreenShake` = 0.25). Another player's flash camera does blind you (`FlashFrames`). The pause menu and the settings opened from it are sharp, not blurred.
9. F4 recentres the view.
10. The frame rate lines in the log are close to the headset's refresh rate.
11. Motion controls, with `MotionControls` on (and once with it off, to check nothing changes):
    - The log shows `[ok] OpenXR controller profiles`, then `Motion controls: reading the controllers.` and, when you pick up each controller, `Motion controls: left/right controller connected` with its inputs.
    - Every button in the [Motion controls](README.md#motion-controls) table does what it says, in a match, the golf cart, spectating, the emote wheel and the menus (with the gamepad cursor).
    - A real gamepad, keyboard and mouse still work, before and after using the controllers.
    - Start the game once with `Preferred VR APi` = `OpenVr`: VR starts and the headset shows the game, and `SBGVR Redirect` logs `XRSDKOpenVR.dll`, `openvr_api.dll`, `OpenVRSettings.asset` and `actions.json` read from the mod's folder. Controllers are known not to work with OpenVR; nothing more to test there until that's fixed.
12. Controller aiming, with `MotionControls` on:
    - Aim each weapon (dueling pistol, elephant gun, rocket launcher, railgun, freeze bomb, thunderstorm): the reticle sits where the right controller points, and shots go there. The log says `Controller aiming: aiming with the right controller` and which pose it uses.
    - The rocket launcher's orange lock-on picks the target you point at. A full-power golf swing's homing target still follows the camera.
    - Golf swings, the flash camera and the airhorn behave as without motion controls.
    - Aim a weapon with a gamepad or the mouse while holding the controllers: it aims along the camera. Press a controller button and aim again: it aims with the controller.
    - With `DominantHand` = `Left`, the left controller aims and the buttons stay put. With `MirrorButtons` on, every button is mirrored as in the mirrored table, and the Menu button is still the left one (through SteamVR it opens SteamVR's menu; pause with the right grip button + X). With `ControllerAiming` off, weapons aim along the camera again.
    - If the aim sits above or below where the controller points, note which headset and the `ControllerAimPitch` that fixes it.
13. Motion camera, with `MotionControls` on:
    - Aim a golf club swing, then turn the right controller and move it sideways: the camera turns a little, smoothly, your character turns with it, and the trajectory preview follows. The ball goes where the preview showed.
    - Holding the controller still while aiming doesn't drift the camera. Pulling the trigger to swing doesn't move it. The thumbstick still turns the camera while aiming.
    - The rocket club and the Jumbo Burger's giant swing work the same way. Walking and in menus, the controller doesn't turn the camera; aiming weapons turns it 1:1 (step 16).
    - Stopping aiming leaves the camera where it is; aiming again starts from how you hold the controller then.
    - Tilting the controller doesn't move the camera unless `MotionCameraMaxPitch` is above 0.
    - With `MotionCamera` off, the camera only turns with the thumbstick, as before.

14. First person (`FirstPerson`; once with it off, to check nothing changes from the previous version):
    - F5 and holding the left grip button + pressing the right thumbstick both switch views, and the log says `First person: on` / `off`. Restart the game: it starts in the view you left. Pressing the right thumbstick alone still drops your item.
    - The log has one `First person: eyes … m above the feet` line; it should say 1.50 m with `FirstPersonEyeOffset` at 0; note whether that feels right, and the `FirstPersonEyeOffset` that fixes it if not.
    - Your own body, head and held item aren't visible. Another player sees you as usual.
    - The thumbstick's up and down does nothing, and the horizon never tilts. The thumbstick turns smoothly; with `FirstPersonTurn` = `Snap` it turns 30° per push. Switching views doesn't move the world.
    - Walking goes where your head looks, also looking nearly straight down.
    - Aim, charge and hit golf club and rocket club swings: when you start aiming, the trajectory preview points where you're looking (the view doesn't jump; the log says `First person: shot aim starts where you're looking`); after that it doesn't move when you turn your head; the thumbstick turns the aim smoothly (also with `FirstPersonTurn` = `Snap`). The ball goes where the preview showed. Outside swings, walking and weapons still follow your head.
    - With the controllers, while aiming a golf club or rocket club swing, turning the right controller or moving it sideways fine-tunes the aim (the view and the trajectory preview turn a little, as in third person), and it stops when you swing. Tilting the controller doesn't move anything. With `MotionCamera` off, only the thumbstick turns the aim.
    - Each weapon with the controllers aims where the controller points; with a gamepad or the mouse, where you look (the reticle follows your head). The rocket launcher's lock-on follows the same aim.
    - The railgun's scope keeps the way you face and returns to first person when it ends.
    - The hole overview plays and returns to first person. Getting knocked out, drowning and respawning show third person and return to first person afterwards (`First person: third person while …` in the log). Spectating stays in third person.
    - In the golf cart (driving and as a passenger), the view faces the cart's front and turns with it as you steer, without lagging, drifting or jittering through turns; the thumbstick and mouse don't turn it. Getting out leaves you facing the same way.
    - The Jumbo Burger's giant form in first person: note how it feels.
    - Markers, name tags and reticles look right; with `AimLine` on, note how the line looks.

15. Controller layout in the menus (`MenuControls`):
    - As soon as the main menu appears, look down: the controller layout is just below the floating screen, tilted towards you, and readable. The log says `Menu controls: controller layout shown in the main menu, below the floating screen`.
    - It doesn't cover any part of the menu, also in the settings, lobby and match setup screens, and every menu item can still be pointed at and used.
    - It stays fully visible, without dimming or flicker, while the main menu's background scenes fade between each other and while the menu fades in or out; the rest of the view still fades as before. It disappears once the main menu is gone (joining a match).
    - In a match, opening the pause menu shows the layout in the same place at once (the log says `Menu controls: controller layout shown in the pause menu` the first time), and closing it (Resume, or the pause menu closing for any other reason) hides it at once. Every pause menu button, the settings and match setup it opens, and the rules pages stay fully visible and usable.
    - With `MenuControlsSide` = `Left` or `Right` it's beside the screen instead; with `MenuControls` = `false`, or `MotionControls` off, it isn't shown.
    - With `MirrorButtons` on, it shows the mirrored layout (subtitled "Mirrored buttons"), and every label matches the README's mirrored table; the log says `controller layout (mirrored, MirrorButtons) shown`. If you can change `MirrorButtons` while the game runs (with an in-game config editor), the image switches at once.
    - Try a different `VR UI Scale` or window size: it still stays clear of the screen.

16. Weapon aiming, the railgun's scope and the smoke bomb (1.3.2), with `MotionControls`, `ControllerAiming` and `MotionCamera` on:
    - Gun crosshairs (dueling pistol, elephant gun, rocket launcher, railgun) sit where each shot lands: on near walls, far terrain and the sky, through foliage and fences, and with your back to a wall in third person.
    - Point at a target and start aiming: the crosshair eases onto where the controller points (the log says `Motion camera: aim starts where the controller points`). Sweeping the controller slowly and quickly moves the aim exactly as far as your hand, without jitter or lag, held high and low.
    - With `ControllerAimSensitivity` at 0.5 and then 2, in third and first person: aiming starts where the controller points, then moves half or twice as far as your hand; after a shot the aim carries on from where it is, with no jump; the tilt still eases back when you stop aiming. Back at 1, everything below is as before.
    - Fire a few times while still aiming: during each shot the tilt holds; after it, the aim goes back to where the controller points (`after the shot, the aim goes back to where the controller points`). Stop aiming: the camera's tilt eases back to where it was before you aimed. Repeat many times: nothing creeps.
    - Railgun in third person: holding aim keeps the third-person camera, with no scope or zoom, like the elephant gun; the crosshair follows the controller and your head moves the view as usual. The same with a gamepad and the mouse. On a flat screen the game's scope opens as before.
    - Railgun in first person: once the camera has moved into the scope, the view locks to the aim and zooms (the log says `Railgun: view and aim locked to the camera` and, with Diagnostics on, `[diag] Railgun scope: … magnifies`). Turning or nodding your head doesn't move the view or the crosshair; tilting your head toward a shoulder keeps the horizon level. The floating screen, markers and crosshairs keep their size. Charging and firing work, and closing the scope brings normal head tracking back at once (`Railgun: aiming ended; head tracking is back`).
    - During the camera's move into the scope, in a golf cart and with `MotionCamera` off, the view isn't locked or zoomed, and the controller aims as usual.
    - Throw a smoke bomb: the view turns purple, and the floating screen has no purple frame around it.
    - The controller layout panel shows the left Menu button as Steam Menu and the motion box as Dominant Controller.

17. Button prompts, with `MotionControls` on and Meta Quest Touch controllers:
    - Once you use a controller, the log says `Meta Quest button prompts: 32 of 33 gamepad icons replaced` and `Button prompts: showing Meta Quest Touch icons`.
    - Every prompt shows the button that does it: A jump, B dive, the left thumbstick press for interact and leaving the golf cart, Y swing angle, the left trigger aim, the right trigger swing, the grip buttons cycling items, the thumbsticks moving and turning the camera, the left grip button with the right thumbstick for the D-pad (emotes, push to talk, votes, restart) with B for the scoreboard and with A for pause. Left-controller icons are blue, right ones orange, and none is swapped. Check the tutorial and info prompts, the hold-to-restart prompt (its fill still fills), the item cycle icons, text chat, vote kick, the spectator prompts and the controls in the settings.
    - Prompts are sharp and readable on the floating screen at their usual size and place, and appear, animate and fade as before.
    - With `MirrorButtons` on: X jump, Y dive, the right thumbstick press for interact and leaving the golf cart, B swing angle, left and right swapped for the thumbsticks, triggers and grip buttons, the right grip button for the D-pad, with Y for the scoreboard and with X for pause.
    - The button layout agrees everywhere, once with `MirrorButtons` off and once on: for each row of the README's Motion controls table (or the mirrored table), the button named there does that action in the game, the controller layout panel in the main menu labels that button with it, and the action's prompt shows that button.
    - Use the keyboard or mouse: the prompts switch to keyboard icons; use a controller again: back to Meta icons. With a gamepad plugged in, using it shows Xbox icons, and a controller brings Meta icons back. Stopping VR brings the game's icons back.
18. Camera distance: in VR, Settings → Graphics shows the Field of View slider as Camera Distance (100% on a fresh config, 50% to 175% in 5% steps, with the mouse and the controllers). Moving it moves the third-person camera closer or further while you watch, the value is kept after a restart (`CameraDistance`), and the flat-screen field of view is unchanged. With VR off, the slider is Field of View with its own value.
19. Haptics (`HapticStrength`), with OpenXR controllers:
    - Charge and hit a golf swing: light rising rumble while charging, and a hit pulse on both controllers that scales with power (stronger when overcharged).
    - Fire weapons (pistol, elephant gun, rocket launcher, railgun, freeze bomb, fireball, switcheroo): aiming hand (`DominantHand`) kicks on each shot, with rising charge rumble while charging the railgun or fireball.
    - Place a wall, plant a landmine, trigger explosions nearby (also with `ScreenShake` at 0), get knocked out, and sink a putt (short double pulse).
    - With `HapticStrength` = 0, no vibration plays; with Diagnostics on, `[diag] Haptics:` lines appear in `LogOutput.log`.
20. Super Battle Golf 1.5.0 items and fixes:
    - Fireball: world-space reticle and aim line sit at the aim point; pitch steering stays active while charging (including on an airhorn reaction) and holds during post-launch recovery.
    - Switcheroo: lock-on picks targets around the controller/head aim, and the world-space reticle and aim line match the shot.
    - Wall: placement preview follows the controller/head aim, the wall reticle sits at the preview's distance, and no aim line is drawn.
    - World-space timer bars (`TimerBarUi`, e.g. Jumbo Burger giant form) appear in the world over the player without doubling.
    - In Match Setup → Courses, the new-course notification dot animates as a clean ring with no diagonal white lines.

Send `LogOutput.log` from the session with notes on each step.
