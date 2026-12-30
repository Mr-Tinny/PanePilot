# PanePilot

**[panepilot.app](https://panepilot.app/)** · [Open PanePilot Web](https://panepilot.app/web/) · [Try the interactive demo](https://panepilot.app/demo/) · [Quick start](https://panepilot.app/#setup)

**[Download PanePilot Portable 1.0.0.71 for Windows (ZIP)](https://github.com/Mr-Tinny/PanePilot/releases/download/portable-v1.0.0.71/PanePilot-1.0.0.71-Portable.zip)** · [Latest release](https://github.com/Mr-Tinny/PanePilot/releases/latest)

Watch multiple streams side by side on Windows. Give each pane its own volume, switch the main view without changing what you hear, or send the layout to a TV and control it from your phone.

The [browser demo](https://panepilot.app/demo/) uses three sample clips. Open [PanePilot Web](https://panepilot.app/web/) to watch your own streams in a browser. The Windows x64 app also supports phone controls and TV casting.

## [Auto Switch for Windows (Beta)](https://github.com/Mr-Tinny/PanePilot/releases/tag/portable-v1.0.0.71)

Open two or more playing streams. Choose **Menu → Listen → Auto Switch** or use **Listen** in Classic. Check the panes, drag your preferred game to the top and choose **Start**.

- Turn on **Move Focus with audio** to switch both the picture and sound. **Return to original stream** brings back your preferred game when coverage resumes. If the two games are both on break, PanePilot waits for confirmed coverage.
- An amber **AD** appears in the upper right of a monitored pane during a detected or manually marked commercial. Toggle it under **Listen → Show AD badge**. Hiding it leaves Auto Switch running.
- Use **Listen → Test switch for 6 seconds** with two ready games to check the handoff. This leaves the ad indicators alone. The first stream returns when it is safe.
- For local sports recognition, enable **Analyze sports video** and choose **Quick**. On first use, PanePilot asks to download an 89 MB model from Hugging Face. It verifies the model and analyzes video on your PC. Keep players visible. Quick uses more CPU.
- Quick compares recurring camera views, broadcast graphics and scoreboard readings to help distinguish edited highlights from sports promos. Sustained play can confirm a return after a camera change. A confirmed original can return immediately if the other pane goes to ads.
- **Ctrl+F9** marks a commercial on the listening pane. **Ctrl+F10** marks the last manually flagged game back. You can change both shortcuts in Settings. A forgotten mark expires after two minutes.
- **Listen → Share Auto Switch corrections** is off by default. Optional manual feedback uses seven coarse values and excludes pictures, audio, URLs, titles and account or device IDs. [Privacy details](https://panepilot.app/privacy/#corrections)
- Detection can be late or wrong. Interviews and long, steady shots can be hard to classify. Protected and cropped video depend on player signals. Unmarked commercials may be missed. **Listen → Break status and corrections** shows detection mode, readiness and break count. Use it to correct a missed or mistaken break. Manual Listen or Focus stops Auto Switch.

## Volume controls

- Hover over a volume slider and scroll to change just that pane by one percentage point per notch. No click is needed. Optional title, speaker and right-button scrolling use the same 1% step.

## Toolbar and settings

- Use the **star** beside Cast in Modern to open, save or manage bookmarks.
- Under **Settings**, choose which toolbar controls to show and customize shortcuts for 15 commands. **Always on top** starts off and remembers your choice.
- Open **Help → What’s new** for a tour or **Help → Performance monitor** to check CPU, private memory and GPU usage where Windows counters are available.

## PanePilot Web

[Open the browser workspace](https://panepilot.app/web/) to add up to eight streams. Choose **Grid** for equal panes or **Focus** to feature a stream. In **Settings → View**, set the focused pane on the left or right. Search settings with **Ctrl+,** or the Settings button.

For seekable direct videos and local files, use the **5** arrow to rewind and **Go live** or **Return** to catch up. The pane menu offers longer jumps and picture in picture in browsers that support it. Search for “health” to enable playback indicators for these videos. Use the original player’s controls for shared tabs and embedded sites.

The optional **Send to PanePilot** extension and installation guide are available in the browser workspace. You can also add links or videos without an extension.

## Windows replay and picture in picture

Click the circular **5** arrow beside the address to rewind five seconds. Click again to go farther back. **Go live** catches up to a live broadcast. **Return** takes you back to the original position in a recording. The pane menu also offers 10, 15, 30 and 60 seconds.

Automatic recovery waits during replay. If the player reports no rewind history, the replay button dims. On supported live players, **Go live** shows the estimated delay.

Replay uses the player’s own rewind history. PanePilot does not record streams. On DAZN, a matching player control can provide replay. If the available step is ten seconds, PanePilot tells you. Availability varies by player and event.

Choose **View → Picture in picture** or use the pane menu to move a stream into a resizable, always-on-top window. Choose **Return** or close that window to restore the pane.

## Find a setting

Press **Ctrl+,** to search settings and layout profiles. Try “4 streams large”, “resolution” or “health”. Optional **Show stream health indicators** starts off. Green means playing, amber means loading or buffering, red means stalled or failed, and gray means paused, ended or unknown.

Hover over the health indicator to see resolution, buffered time and dropped frames when available. The settings center also groups options by category. Resetting interface and playback preferences keeps your bookmarks and saved layouts.

## Modern or Classic

Modern puts **Add stream**, **Layouts**, the active pane’s volume, **Focus**, **Bookmarks**, **Cast** and fullscreen at the top. Click a pane to select it. Its outline uses your theme’s accent color. Edit its address and press **Enter** to change the stream. **Ctrl+N** opens the separate link bar for a new pane.

Right-click a page or click **⋯** on its header to adjust volume, listen, retry, focus, swap or rename it. Website commands appear under **Page options**. Open the top-right **☰** menu for File, Edit, View, Listen, Bookmarks and Help. In narrow windows, use the three-dot button on the top toolbar to reach hidden commands, including Menu and Settings.

Prefer the original toolbar and pane headers? Choose **Settings → Interface → Classic**. Switching keeps players open and your choice is saved on exit.

## Open PanePilot

1. Extract the entire portable ZIP to a folder you plan to keep.
2. Open the extracted `PanePilot` folder and run `PanePilot.exe`. Keep the other files alongside it.
3. Select **Add stream**, paste your link and open it. The first stream fills the workspace. Add another link to split the view, or drop several links on the empty workspace to review them together.

The `PanePilotSetup.exe` and `PanePilot.exe` files listed in the repository root belong to the older installer-based version. Use the portable ZIP linked above.

## Automatic tiling

Under **Layouts → Automatic layouts**, set a preference for each stream count from two to nine. With four streams, choose a 2×2 grid or place one large pane on either side with three stacked opposite. Select the main stream before choosing a large-pane layout.

By default on a wide screen, two streams sit side by side and the third joins a stack on the right. Two streams stack vertically on a tall screen. Larger groups fill a grid. Resizing the window or closing a stream refits the visible panes.

Drag the divider to adjust a split. Choose **Focus** to enlarge one stream and **Exit focus** to return. For manual placement, resize a pane or choose **View → Cascade panes**. Select **Tile** or add a stream to resume automatic tiling. Saved layouts preserve the pane order and split.

## Themes and address bars

Choose **Settings → Theme** for **Classic dark**, **Midnight blue**, or **Forest green**. PanePilot applies the colors to open panes and remembers the theme.

Click into either address bar to select the whole URL. Click again to place the caret, or drag to select a range. Start typing part of an address or page title to see up to six matches from the last 100 distinct web pages visited in PanePilot. Click a match, or press **Down** and **Enter**. **Esc** dismisses the list. The main address bar opens the page in a new pane. A pane’s address bar opens it in that pane. Use **Settings → Clear recent addresses** to clear this local history.

## Keyboard shortcuts and layout history

Press **F1** or choose **Help → Keyboard shortcuts** for the full reference. **Ctrl+Shift+T** reopens the most recently closed pane with its address, name, position, volume, and mute setting. You can reopen up to 20 panes from the current session.

Use **Edit → Undo layout** or **Redo layout** after swapping panes, tiling, cascading, or resizing the split. The command names show the action available. **Ctrl+Z** and **Ctrl+Y** work on PanePilot controls. While editing text or using a website, use the Edit menu for layout history.

## Swap two streams

Once the panes are arranged, choose **View → Lock layout**. This blocks title clicks, drags, pane resizing, tiling, Focus changes, and layout undo or redo. Choose the same item to unlock. The lock works in fullscreen and PanePilot remembers it the next time it opens. Volume, playback, and **Listen** stay available. Adding or closing a stream still refits the automatic grid. Opening a saved layout restores its arrangement.

Drag one pane's title onto the other stream and release when **Drop to swap** appears. All three panes keep their titles and address controls above the video. Swapping the two side streams keeps the main game and each side stream's audio settings in place. A swap with the main tile or focused pane uses the existing main and side volume levels.

In True Fullscreen, a one-pixel divider separates adjacent streams. Hover between columns to drag the wider resize handle.

In fullscreen, open **View → Swap panes** from the fading menu. Drag one of the temporary pane labels onto another stream. Press **Esc** to cancel.

## Open a lineup

Choose **Add stream** in Modern or **Open multiple streams** in Classic to paste a chat message. Uncheck unrelated links, enter optional player names, use **Move first** to pick the first new stream, and open the lineup. A link already open in PanePilot reuses that pane. The toolbar is also available at the top in fullscreen.

Hold **Alt** to see numbers and player names. Use **Alt+1** through **Alt+9** to focus a numbered pane. To limit shortcuts to the first three panes, turn off **Settings → Shortcuts → Enable Alt+4 through Alt+9**. You can change a name under **Edit → Rename pane**. Saved layouts and reopened sessions remember the names.

## Update a portable copy

Starting with 1.0.0.59, **Update available** appears at the right of the toolbar and hides in fullscreen. Click the link to download the new ZIP in your browser, then select it in PanePilot. The app verifies the ZIP and helps extract it into a new folder. Launch the new copy yourself and update any shortcuts that point to the old folder.

**Help → Test updates** checks the public feed and shows a test reminder for 12 seconds. Click it and choose **Verify ZIP only** to check a downloaded release without installing it.

### Manual update in the same folder

1. Download the portable ZIP from the latest release. Version 1.0.0.20 and later can also open the release page from an update notice.
2. If you want your open panes back, make sure **Settings → Reopen previous panes at startup** is enabled before closing PanePilot.
3. Open the folder for the copy you normally use.
   - **1.0.0.21 or later:** Choose **Help → Prepare this copy for update**, then **Open folder and close**. If Explorer cannot open the folder, paste the selected path into File Explorer's address bar after copying it, then choose **Close PanePilot**.
   - **Earlier portable versions:** Right-click your usual PanePilot desktop shortcut, choose **Open file location**, and close PanePilot.
4. Open the ZIP and its inner `PanePilot` folder. Copy the files inside it into the app folder you opened and select **Replace the files in the destination**. Copying the entire folder creates a nested copy and leaves the shortcut on the old version.
5. Launch your usual shortcut. The title bar shows the running version.

If you tried the Cast preview, the public build uses your regular PanePilot settings and sign-ins. The preview profile stays separate. The portable app requires Microsoft Edge WebView2. Keep all nine files from the ZIP together, including **CASTING.txt**.

## Restore a workspace

With **Settings → Reopen previous panes at startup** enabled, PanePilot saves changes locally every 15 seconds. After an interruption, reopen the app to recover your links, pane positions and volume levels. Each site controls the playback position. Turn off that setting to stop saving open panes for the next launch.

For common connection failures and missing pages, you can retry, reload or open the address in your browser.

## Recover a buffering stream

Select a pane and enable **Settings → Auto-recover this pane**, or right-click the page and choose **Auto-recover** in Modern. Each pane starts with recovery off. Saved layouts and reopened sessions remember the setting.

After five seconds of continuous buffering on a supported live video, PanePilot tries to resume at the live edge. If the video is still buffering five seconds later, it reloads that pane. The notice shows the attempt number. After five attempts, use **Retry stream** to try again. A site that requires a click to play after reloading will wait for you.

## Starting stream quality

In **Settings → Stream quality**, choose **Highest available** (the default), a resolution limit from 360p to 2160p, or **Use website default**. PanePilot applies the preference to open panes when you change it and to new streams as they load. If all available resolutions exceed the limit, it picks the lowest one.

On supported players, you can still change quality manually while watching. Some players keep control of quality or remember your last choice. YouTube and Twitch may briefly show the settings menu. If several streams are buffering, try a lower limit.

## Pane volume controls

Open **⋯** on a pane and select the headphones, or use the headphones beside the speaker in Classic, to hear just that pane at its current volume. Select them again to restore your mix. In fullscreen, move the pointer near the top and open **Listen** to choose any pane by name while your main stream stays in place. Closing the pane you are listening to also restores the mix.

Press **Ctrl+Shift** and a number from **1** to **9** on the top row to listen to that pane in windowed or fullscreen mode. Tap the same shortcut again to restore your mix. Hold the shortcut for at least 0.3 seconds to listen temporarily. Release the number to return to the previous mix or solo selection. In Classic, you can also hold the right mouse button on the headphones or the TV console's Listen button. Turn off **Settings → Shortcuts → Hold to Listen** if you prefer tap-only controls. Hold **Alt** to see the pane numbers.

In Modern view, a volume slider appears beside the address when the pane has room. Wider panes also show the percentage. The pane slider, top slider, right-click menu and supported player controls stay in sync. PanePilot keeps that level when a player reloads or tries to change it. Saved layouts keep their own volume levels. Switching Focus trades the main and selected pane levels. Other panes keep their levels.

Under **Settings → Volume memory**, choose how PanePilot restores levels when you open a page or enter a different address in a pane.

- **Channel or website** is the default. Recognizable channel links, including Twitch and Kick channels, YouTube handles and supported channel or stream IDs, keep separate levels. Other pages use the exact address when saved, then the most recent site level. A regular YouTube watch link does not identify the channel.
- **Website only** shares a level across the site.
- **Exact page only** remembers each complete address separately.

If nothing matches, a new pane starts at your default volume. A replacement keeps the current pane level.

## Transitions and mouse controls

Under **Settings → Transitions**, choose instant, 150 ms, 300 ms (default), or 500 ms for Focus and Listen. Crossfades work with supported media players. Slider changes and manual mute still take effect immediately. Turn **Animate Focus and swaps** off for instant layout changes.

**Settings → Mouse controls → Scroll over volume bars** starts on. Scroll up or down over a slider to adjust that pane in 1% steps. **Scroll over title or speaker for volume** is a separate option that starts off. **Double-click video** keeps the website’s default action until you choose Focus, Maximize, or Listen. Double-click again to return. Press Esc to restore a maximized pane. Sites with custom video controls may handle the clicks themselves. Lock layout keeps Listen available.

Enable **Right-button gestures** under **Settings → Mouse controls** to control a pane over its video. Hold the right button and drag toward another pane to focus it, swipe up to maximize, swipe down to restore, or scroll to adjust volume in 1% steps. A normal right-click opens the page menu. Layout lock prevents movement and leaves volume control available.

## Control PanePilot from a phone

1. Connect your phone and PC to the same trusted home network. The PC can use Wi-Fi or Ethernet.
2. Open **Cast → Phone remote** on the PC, select your connection, and choose **Start pairing**. If Windows prompts, allow access on private networks only.
3. Scan the QR code with your phone camera within five minutes. Keep the code private. One phone can connect at a time, with no installation.
4. Use the phone to replay, return, switch layouts, adjust volume, mute, Listen, Focus, maximize or toggle fullscreen. Turn on stream health indicators on the PC to see pane status on the phone. Select **Cast → Disconnect phone** on the PC to end the session.

The phone's **Reconnect automatically** switch starts on. After a temporary Wi-Fi interruption, the remote requests the current controls again without replaying earlier actions. Keep the tab open. If the session expires or your PC changes its network address, pair again.

The remote starts off. It uses a local IPv4 connection and signed commands over unencrypted HTTP. Avoid public and guest networks. The remote displays pane numbers and custom names. It does not send the phone your browsing addresses, site titles, video, or audio. The session ends when you disconnect, close PanePilot, lose contact for 30 minutes, or reach 12 hours.

## Ad blocking

**Settings → Ad blocking** shows a count of blocked requests for the active page. To troubleshoot a stream, choose **Allow ads on** for that host, then **Reload this pane**. Remove saved exceptions under **Sites with ads allowed**. The included AdAway hosts list, network filters, and rules for hiding common ad slots run locally. Some ads, including those baked into a broadcast, will still play. Popup and notification protections remain active independently.

## Cast your layout

### Roku, wireless TVs and extended displays

1. For a compatible Miracast receiver, choose **Cast → Roku or wireless TV** or press **Win+K**. Accept the connection on the TV. For HDMI, connect the screen directly.
2. Press **Win+P** and choose **Extend**. Duplicate can show your entire desktop and notifications.
3. Select the connected screen by name in **Cast** or use **Cast → Fullscreen on display**. Regular fullscreen is the default. Move the pointer to the top of that screen for controls.
4. Choose **Cast → Windows sound output** if the sound stays on the PC. Windows may send other PC audio to the TV as well.
5. Press **Esc** or **F11** to bring PanePilot back. Use **Win+K** to disconnect a wireless display in Windows.

Under **Cast → Casting settings**, **Automatically show on a new wireless display** optionally watches for a single new extended wireless screen for 90 seconds after you open the Windows picker. It starts off. PanePilot does not reconnect on launch.

### Dedicated TV mode

For separate PC controls, enable **Cast → Casting settings → Dedicated TV mode** before choosing an extended display. The same setting is available under **Settings**. It starts off and remembers your choice.

The existing players move to the TV. The PC console lets you edit an address, adjust volume, mute, Listen, Focus or fill the TV with one pane. Select **End TV mode**, close the console or press **Esc** or **F11** to return.

### Chromecast and Google TV with Google Cast (experimental)

Open a stream, choose **Cast**, wait for a nearby video receiver and select it by name. Confirm its identity and address before sharing. PanePilot sends its own window directly without Chrome. Allow time for buffering. Select **Cast → Stop casting** or press **Esc** to stop.

Use a trusted private network. The receiver fetches video over unencrypted local HTTP. Anything visible in the shared window may appear on the TV. Protected video may appear black. Performance depends on the PC, network and receiver. The sender targets up to 720p at 30 fps.

Window capture needs Windows 10 version 1903 or newer. Windows 11 is recommended for app audio. Under **Cast → Casting settings**, turn off **Send PanePilot audio to Chromecast** for silent casting, or choose **Test Chromecast capture on this PC** to check capture locally. See **CASTING.txt** in the ZIP for troubleshooting and privacy details.

## Windows audio and app names

PanePilot requests its own name and logo for its active audio sessions when Windows permits access. Some Windows mixers still show the name of the process playing audio. Task Manager can list Microsoft Edge WebView2 processes under the main PanePilot window.

## Share window audio in Discord

Starting in 1.0.0.43, **Settings → Discord window-share audio** is enabled by default. In Discord, share the **PanePilot** application window and turn on **Sound** for that share. The pane volume sliders, mute, and Audio follows Focus control the shared mix. You can use this setting with hardware acceleration on or off. To switch it off, clear the setting, close all PanePilot windows, and reopen the app. PanePilot remembers that choice across restarts. Older versions recorded only the enabled state, so an upgrade with no stored choice uses the new default.

## Troubleshoot black video when screen sharing

Under **Settings**, clear **Use hardware acceleration**, close every PanePilot window, and reopen the app. Share the PanePilot window again and compare the same video. To restore the default, check the setting and restart PanePilot again.

## Watch in fullscreen

In player fullscreen and F11, the pointer hides over the web player after 2.5 seconds of inactivity. Move the mouse to bring it back. Toggle this under **Settings → Mouse controls → Hide idle cursor in fullscreen**.

In player fullscreen, click the speaker beside the title-bar volume slider to mute that pane. Click again to hear it at the same level. The title-bar controls sit above the picture in all three panes. In **F11** fullscreen, move the pointer near the top of the screen or any pane to reveal the headers of every visible pane at once. Edit a stream address, mute a pane or drag its volume slider directly, including in the lower row. The headers stay visible while you drag or use a menu. This works in Modern and Classic. When **Audio follows Focus** controls the mix, the speaker shows the pane’s status.

Choose **View → Fullscreen (theater mode)** or press **F11**. Move the pointer over the visible top edge of PanePilot to reveal the controls, even while typing in another app or using a second monitor. Hovering keeps keyboard focus in the app you’re using. Under **Settings → Fullscreen menu hide delay**, choose **Immediately**, **1.1 seconds (default)**, **3 seconds**, or **5 seconds**. The delay starts after you leave the controls. The menu stays visible while you drag the volume slider or use a dropdown. Hold **Alt** to see the pane numbers over the videos. Release **Alt** to hide the numbers. Choose **Focus** or press **Alt+1** through **Alt+9** on the number row to feature a stream. The same shortcuts work in windowed mode. See the assignments under **View** → **Focus pane**. Each stream keeps its number when you switch Focus or reopen the layout. A new pane takes the lowest free number. Hover near the vertical split and drag to resize the columns. With three streams, the two smaller videos meet in the middle of the right column. Press **Esc** or **F11** to return to your previous window and layout.
