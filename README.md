# PanePilot

**[panepilot.app](https://panepilot.app/)** · [Try the interactive demo](https://panepilot.app/demo/) · [Quick start](https://panepilot.app/#setup)

**[Download PanePilot Portable 1.0.0.47 for Windows (ZIP)](https://github.com/Mr-Tinny/PanePilot/releases/download/portable-v1.0.0.47/PanePilot-1.0.0.47-Portable.zip)** · [Latest release](https://github.com/Mr-Tinny/PanePilot/releases/latest)

Watch multiple streams side by side on Windows. Give each pane its own volume, switch the main view without changing what you hear, or send the layout to a TV and control it from your phone.

The [browser demo](https://panepilot.app/demo/) uses three sample clips. Download the Windows x64 app to open your own links, pair a phone, or use a second display.

## Open PanePilot

1. Extract the entire portable ZIP to a folder you plan to keep.
2. Open the extracted `PanePilot` folder and run `PanePilot.exe`. Keep the other files alongside it.
3. Paste a stream URL and select **Open page**. Repeat for another stream, then select **Tile** to arrange them.

The `PanePilotSetup.exe` and `PanePilot.exe` files listed in the repository root belong to the older installer-based version. Use the portable ZIP linked above.

## Themes and address bars

Choose **Settings → Theme** for **Classic dark**, **Midnight blue**, or **Forest green**. PanePilot applies the colors to open panes and remembers the theme.

Click into either address bar to select the whole URL. Click again to place the caret, or drag to select a range. Start typing part of an address or page title to see up to six matches from the last 100 distinct web pages visited in PanePilot. Click a match, or press **Down** and **Enter**. **Esc** dismisses the list. The main address bar opens the page in a new pane. A pane’s address bar opens it in that pane. Use **Settings → Clear recent addresses** to clear this local history.

## Keyboard shortcuts and layout history

Press **F1** or choose **Help → Keyboard shortcuts** for the full reference. **Ctrl+Shift+T** reopens the most recently closed pane with its address, name, position, volume, and mute setting. You can reopen up to 20 panes from the current session.

Use **Edit → Undo layout** or **Redo layout** after swapping panes, tiling, cascading, or resizing the split. The command names show the action available. **Ctrl+Z** and **Ctrl+Y** work on PanePilot controls. While editing text or using a website, use the Edit menu for layout history.

## Swap two streams

Once the panes are arranged, choose **View → Lock layout**. This blocks title clicks, drags, pane resizing, tiling, Focus changes, and layout undo or redo. Choose the same item to unlock. The lock works in fullscreen and PanePilot remembers it the next time it opens. Volume, playback, and **Listen** stay available. Opening a saved layout or a new lineup still applies the arrangement you chose.

Drag one pane's title onto the other stream and release when **Drop to swap** appears. All three panes keep their titles and address controls above the video. Swapping the two side streams keeps the main game and each side stream's audio settings in place. A swap with the main tile or focused pane uses the existing main and side volume levels.

In True Fullscreen, a one-pixel divider separates adjacent streams. Hover between columns to drag the wider resize handle.

In fullscreen, open **View → Swap panes** from the fading menu. Drag one of the temporary pane labels onto another stream. Press **Esc** to cancel.

## Open a lineup

Use **Open multiple streams** on the toolbar or in **File** to paste a chat message. Uncheck unrelated links, enter optional player names, choose **Set main**, and open the lineup. A link already open in PanePilot reuses that pane. The toolbar is also available at the top in fullscreen.

Hold **Alt** to see numbers and player names. Use **Alt+1** through **Alt+9** to focus a numbered pane. To limit shortcuts to the first three panes, turn off **Settings → Shortcuts → Enable Alt+4 through Alt+9**. You can change a name under **Edit → Rename pane**. Saved layouts and reopened sessions remember the names.

## Update a portable copy

1. Download the portable ZIP from the latest release. Version 1.0.0.20 and later can also open the release page from an update notice.
2. If you want your open panes back, make sure **Settings → Reopen previous panes at startup** is enabled before closing PanePilot.
3. Open the folder for the copy you normally use.
   - **1.0.0.21 or later:** Choose **Help → Prepare this copy for update**, then **Open folder and close**. If Explorer cannot open the folder, paste the selected path into File Explorer's address bar after copying it, then choose **Close PanePilot**.
   - **Earlier portable versions:** Right-click your usual PanePilot desktop shortcut, choose **Open file location**, and close PanePilot.
4. Open the ZIP and its inner `PanePilot` folder. Copy the files inside it into the app folder you opened and select **Replace the files in the destination**. Copying the entire folder creates a nested copy and leaves the shortcut on the old version.
5. Launch your usual shortcut. The title bar shows the running version.

## Recover a buffering stream

Select a pane and enable **Settings → Auto-recover this pane**, or right-click the page and select **Auto-recover this pane**. Each pane starts with recovery off. Saved layouts and reopened sessions remember the setting.

After five seconds of continuous buffering on a supported live video, PanePilot tries to resume at the live edge. If the video is still buffering five seconds later, it reloads that pane. The notice shows the attempt number. After five attempts, use **Retry stream** to try again. A site that requires a click to play after reloading will wait for you.

## Pane volume controls

Select the headphones beside a pane's speaker to hear just that pane at its current volume. Select them again to restore your mix. In fullscreen, move the pointer near the top and open **Listen** to choose any pane by name while your main stream stays in place. Closing the pane you are listening to also restores the mix.

Press **Ctrl+Shift** and a number from **1** to **9** on the top row to listen to that pane in windowed or fullscreen mode. Tap the same shortcut again to restore your mix. Hold the shortcut for at least 0.3 seconds to listen temporarily. Release the number to return to the previous mix or solo selection. You can also hold the right mouse button on the headphones or the TV console's Listen button. Turn off **Settings → Shortcuts → Hold to Listen** if you prefer tap-only controls. Hold **Alt** to see the pane numbers.

Set the level with the pane slider or a supported player volume control. The two controls share the same level. PanePilot keeps that level when a player reloads or tries to change it. Saved layouts keep their own volume levels. Switching Focus trades the main and selected pane levels. Other panes keep their levels.

Under **Settings → Volume memory**, choose how PanePilot restores levels when you open a page or enter a different address in a pane.

- **Channel or website** is the default. Recognizable channel links, including Twitch and Kick channels, YouTube handles and supported channel or stream IDs, keep separate levels. Other pages use the exact address when saved, then the most recent site level. A regular YouTube watch link does not identify the channel.
- **Website only** shares a level across the site.
- **Exact page only** remembers each complete address separately.

If nothing matches, a new pane starts at your default volume. A replacement keeps the current pane level.

## Transitions and mouse controls

Under **Settings → Transitions**, choose instant, 150 ms, 300 ms (default), or 500 ms for Focus and Listen. Crossfades work with supported media players. Slider changes and manual mute still take effect immediately. Turn **Animate Focus and swaps** off for instant layout changes.

**Settings → Mouse controls** lets the wheel change volume in 5% steps over a pane title or speaker. This starts off. **Double-click video** keeps the website’s default action until you choose Focus, Maximize, or Listen. Double-click again to return. Press Esc to restore a maximized pane. Sites with custom video controls may handle the clicks themselves. Lock layout keeps Listen available.

Enable **Right-button gestures** under **Settings → Mouse controls** to control a pane over its video. Hold the right button and drag toward another pane to focus it, swipe up to maximize, swipe down to restore, or scroll to adjust volume in 5% steps. A normal right-click opens the page menu. Layout lock prevents movement and leaves volume control available.

## Control PanePilot from a phone

1. Connect your phone and PC to the same trusted home network. The PC can use Wi-Fi or Ethernet.
2. Open **Cast → Phone remote** on the PC, select your connection, and choose **Start pairing**. If Windows prompts, allow access on private networks only.
3. Scan the QR code with your phone camera within five minutes. Keep the code private. One phone can connect at a time, with no installation.
4. Use the phone to change pane volumes, mute, Listen, Focus, maximize, tile, or toggle fullscreen. Select **Cast → Disconnect phone** on the PC to end the session.

The phone's **Reconnect automatically** switch starts on. After a temporary Wi-Fi interruption, the remote requests the current controls again without replaying earlier actions. Keep the tab open. If the session expires or your PC changes its network address, pair again.

The remote starts off. It uses a local IPv4 connection and signed commands over unencrypted HTTP. Avoid public and guest networks. The remote displays pane numbers and custom names. It does not send the phone your browsing addresses, site titles, video, or audio. The session ends when you disconnect, close PanePilot, lose contact for 30 minutes, or reach 12 hours.

## Ad blocking

**Settings → Ad blocking** shows a count of blocked requests for the active page. To troubleshoot a stream, choose **Allow ads on** for that host, then **Reload this pane**. Remove saved exceptions under **Sites with ads allowed**. The included AdAway hosts list, network filters, and rules for hiding common ad slots run locally. Some ads, including those baked into a broadcast, will still play. Popup and notification protections remain active independently.

## Cast your layout

**Chromecast or Google TV** — Choose **Cast → Chromecast via Chrome**. PanePilot uses your existing Chrome window when possible. In the local Chrome tab, select **Share a window**, choose PanePilot and enable window audio. Verify the preview, then use Chrome's **Cast, save, and share → Cast → Sources → Cast tab** and select your TV. Click **Show layout with sound**. Keep the tab open. Press Esc in that tab to show the controls again. Stop sharing and stop casting in Chrome when finished. Use current Chrome on Windows with a receiver on the same Wi-Fi network. If Chrome doesn't offer window audio, the preview stops. Leave Discord window-share audio enabled for app audio capture.

**Miracast** — Choose **Cast → Windows wireless display** or press Win+K. Choose your TV, then press Win+P for Duplicate or Extend. Duplicate shows your whole screen. For Extend, select the TV under **Cast → Fullscreen on display**. Use **Cast → Windows sound output** to select the TV if necessary. Other PC sounds can play through the TV. Disconnect with Win+K.

Review any visible addresses before sharing. Protected video may appear black. Cast.html must stay beside PanePilot.exe.

## Dedicated TV mode

Use an extended Windows display, such as a TV connected over HDMI or a compatible wireless display. Choose **Extend** with **Win+P**. Enable **Settings → Dedicated TV mode**, then select the secondary screen under **Cast → Fullscreen on display**. PanePilot remembers the setting. You still choose the screen each time.

The existing players move to the TV. A separate console on the primary screen lets you select a pane, edit its address, adjust volume, mute, Listen, Focus, or fill the TV with a single pane. Select **End TV mode**, close the console, or press **Esc** or **F11** to return. To change where audio plays, use **Cast → Windows sound output**. Chrome tab casting uses its existing sharing flow.

## Windows audio and app names

PanePilot requests its own name and logo for its active audio sessions when Windows permits access. Some Windows mixers still show the name of the process playing audio. Task Manager can list Microsoft Edge WebView2 processes under the main PanePilot window.

## Share window audio in Discord

Starting in 1.0.0.43, **Settings → Discord window-share audio** is enabled by default. In Discord, share the **PanePilot** application window and turn on **Sound** for that share. The pane volume sliders, mute, and Audio follows Focus control the shared mix. You can use this setting with hardware acceleration on or off. To switch it off, clear the setting, close all PanePilot windows, and reopen the app. PanePilot remembers that choice across restarts. Older versions recorded only the enabled state, so an upgrade with no stored choice uses the new default.

## Troubleshoot black video when screen sharing

Under **Settings**, clear **Use hardware acceleration**, close every PanePilot window, and reopen the app. Share the PanePilot window again and compare the same video. To restore the default, check the setting and restart PanePilot again.

## Watch in fullscreen

In player fullscreen and F11, the pointer hides over the web player after 2.5 seconds of inactivity. Move the mouse to bring it back. Toggle this under **Settings → Mouse controls → Hide idle cursor in fullscreen**.

In player fullscreen, click the speaker beside the title-bar volume slider to mute that pane. Click again to hear it at the same level. The title-bar controls sit above the picture in all three panes. In **F11** fullscreen, move the pointer near the top to reach the active pane’s speaker and slider. The controls stay visible while you drag. When **Audio follows Focus** controls the mix, the speaker shows the pane’s status.

Choose **View → Fullscreen (theater mode)** or press **F11**. Move the pointer over the visible top edge of PanePilot to reveal the controls, even while typing in another app or using a second monitor. Hovering keeps keyboard focus in the app you’re using. Under **Settings → Fullscreen menu hide delay**, choose **Immediately**, **1.1 seconds (default)**, **3 seconds**, or **5 seconds**. The delay starts after you leave the controls. The menu stays visible while you drag the volume slider or use a dropdown. Hold **Alt** to see the pane numbers over the videos. Release **Alt** to hide the numbers. Choose **Focus pane** or press **Alt+1** through **Alt+9** on the number row to feature a stream. The same shortcuts work in windowed mode. See the assignments under **View** → **Focus pane**. Each stream keeps its number when you switch Focus or reopen the layout. A new pane takes the lowest free number. Hover near the vertical split and drag to resize the columns. With three streams, the two smaller videos meet in the middle of the right column. Press **Esc** or **F11** to return to your previous window and layout.
