# Technoscope vMix Guest Panel · User manual {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Main window](../ekran/panel-en-acik.png)

## What does it do? {#ne}

A ready-made vMix graphic for live shows with 1 to 9 guests, plus a small program that controls it. The graphic has one camera frame per guest, a name and title strap for each guest, a bottom bar with logo, topic, ticker, clock, date and location, and a LIVE badge and a label at the top.

The graphic is added to vMix as a **Web Browser** input. You type everything in the program; after **Send to air** the graphic in vMix changes in about 1 second. No Reload in vMix, no flicker.

## Quick start {#hizli}

1. Download the zip, unzip it, double-click the exe. No installation needed.
2. In **Logo and vMix**, press **…** and choose a folder for the template (e.g. `D:\vMix\Technoscope`). The program installs the template there.
3. Press **Copy vMix address**.
4. In vMix open **Add Input → Web Browser**. Paste the address into **URL**, set **Width 3840**, **Height 2160** (1920 × 1080 in a 1080p project) and press **OK**.
5. On the **Guests** tab choose the number of guests and the layout, type the names and press **Send to air** (F5).

> If Windows shows "unknown publisher": **More info → Run anyway**.

## vMix settings {#vmix}

- **Input type:** Web Browser. Browser Version can stay as it is, leave the CSS box empty.
- **Width / Height:** must match the program's **Resolution**: 3840 × 2160 for 2160p, 1920 × 1080 for 1080p. Change vMix's suggested 4096 to 3840, otherwise the graphic is shifted.
- **Cameras:** put the graphic on the top layer (overlay, or top layer of a Multi View). The camera frames are transparent; place the cameras underneath.
- **Folder:** the URL in vMix and the folder in the program must be the same. If you copy the template elsewhere, the program does not update that copy.
- The fonts (Chakra Petch, Inter) are loaded from the internet. Without internet the graphic uses a Windows font.

## Guests {#konuklar}

- **Guests:** 1 to 9. Changing the number arranges the windows automatically.
- **Layout:** different arrangements for the same number (e.g. 5 guests: one row, 3 + 2 or 2 + 3). The small picture on the right shows the choice.
- **Frames:** *Fill the area* uses the whole screen; *16:9 camera ratio* makes the frames match the camera picture, so no cropping in vMix.
- **Window positions…** asks for each guest's camera resolution and gives the values to enter in vMix: on the graphic input's **Layers** tab select the layer and enter X, Y, Width, Height under **Move**; on the **Position** tab enable **Cropping** and enter Crop X1, Y1, X2, Y2. **Easiest: Copy for vMix.** Press the blue button in the guest's row, then in vMix on the graphic input's **Position** tab pick that camera's layer in the list at the top and press **Paste**; zoom, pan and crop arrive in one go. This works for 16:9 cameras (1920×1080, 3840×2160, 1280×720). Set a non-16:9 camera such as 4096×2160 to 3840×2160 in vMix, or enter the numbers one by one. Each number is a button: clicking it copies just that number, which you paste into the matching box in vMix (Ctrl+V). The camera fits the window exactly; the overflow is cropped equally from the edges.
- The rows match the windows left to right, top to bottom.
- **Name** and **title** appear exactly as typed (upper or lower case). **Title** is optional.
- **Show** shows or smoothly hides that guest's strap. If name and title are empty the strap hides itself.
- **Guest list:** save regular guests.
  - **+** saves the row's name and title (updates the title if the name exists).
  - Picking a person writes the name and title into that row.
  - **−** removes the selected person from the list.

## Broadcast details {#yayin}

| Field | Where it appears |
|---|---|
| Topic label | Blue box in the bottom bar (e.g. TOPIC). Hidden when empty. |
| Topic | Large text in the bottom bar |
| Ticker | Scrolling line in the bottom bar. Hidden when **Show** is off or it is empty. |
| Ticker speed | Seconds per pass. Smaller = faster. |
| Top label | Label at the top right |
| LIVE badge | Badge with red dot at the top left; text can be changed |
| Clock and date | Bottom right (computer clock) |
| Location | Under the clock, e.g. LONDON or STUDIO 2 |

- **Send to air (F5 or Ctrl+Enter)** sends the changes to vMix.
- **Send automatically on every change** sends half a second after you stop typing. Keep it off if you don't want viewers to see text change letter by letter.
- An orange note at the bottom right means there are unsent changes.
- The date is written in the program's language (Türkçe, English, Deutsch).

## Appearance {#gorunum}

**Colours:** nine colours can be changed separately: accent (corners, clock), frames and lines, bar background, name strap background, name strap stripe, name text, title text, ticker text and LIVE dot.

- Type the colour code (e.g. `#00A8FF`) or click the colour box to pick. An invalid code turns red.
- The darker shades of the bar and strap backgrounds are calculated automatically.
- **Default colours** returns to the technoscope colours.

**Window frame:** colour ("Window frame" in the colour list), thickness (0 = no frame) and corner radius (0 = square); corner accents and glow can be switched off. The frame is drawn around the camera, so it stays visible even when the camera layer is on top; camera positions don't change.

**Fonts:** separate fonts for name and title; **Name size** scales the names, **Ticker size** the ticker in the bottom bar (60–150 %).

- Fonts in the list are loaded from the internet (Google Fonts) and support Turkish and German characters.
- You can also type the name of an installed font (e.g. Segoe UI, Bahnschrift). No internet needed then; the font must be installed on the vMix computer.

## Logo {#logo}

- **technoscope · round** and **technoscope · wide banner** are built into the template.
- **My own logo:** choose a PNG, JPG, WEBP, SVG or GIF with **Choose file…**. A PNG with transparent background works best. Pick **Round** or **Wide** (the program guesses from the image proportions).
- The program copies the logo into the template folder as `ozel_logo`. If you change the same file and send again, the new version appears.

**Reset settings…** (Logo and vMix tab) returns the program to its first-run state: guest names and list, broadcast details, colours, logo, template folder, YouTube link, API key and comments are cleared. Language and theme are kept. Use it before handing the program to someone else or before a screen recording.

## YouTube comments {#yorumlar}

![YouTube comments](../ekran/yorumlar-en.png)

See the YouTube comments of your live stream in the program, approve the ones you like and add them to the ticker. Nothing appears on air without your approval.

1. On the **YouTube comments** tab paste the stream link into **Live stream link** (e.g. `https://www.youtube.com/live/…` or `https://www.youtube.com/watch?v=…`; the YouTube Studio link works too).
2. Enter the **YouTube API key** once (see below).
3. Press **Get comments**. Comments arrive every 10 seconds, newest on top.
4. Select a comment and press **Add to ticker** (or double-click, or Enter). It is sent to air at once and appears on the ticker's next pass: the name in the accent colour, the comment in the name text colour.

- **In the ticker:** the comments on air. **Edit** fixes the name or text, **Remove** takes it off.
- **At most:** how many comments stay in the ticker (1–20). When a new one is added the oldest drops out.
- With **Show in ticker** off the comments leave the screen but stay in the list.
- **Remove from list** (or Delete) hides an unwanted comment from the incoming list.
- The longer the ticker, the longer a pass, so the speed stays the same.
- Pressing **Get comments** with a different stream's link removes the approved comments of the previous stream from the ticker.
- When the stream ends the program says so and stops. Changing language or theme does not stop it.

**How to get an API key** (once, free)

1. Sign in at [console.cloud.google.com](https://console.cloud.google.com) with your Google account and create a **New project** (e.g. *Technoscope vMix*).
2. Under **APIs & Services → Library** find **YouTube Data API v3** and press **Enable**.
3. **APIs & Services → Credentials → Create credentials → API key**. Copy the key (starts with `AIza…`) into the program.
4. Optionally restrict it: **Restrict key → API restrictions → YouTube Data API v3**.

> Quota: YouTube allows 10,000 units a day; asking every 10 seconds lasts about 5.5 hours of streaming. The quota resets at midnight Pacific time. The stream must be public or unlisted; chats of private and members-only streams can't be read.

## Question card {#kart}

![Question card](../ekran/kart-en.png)

Shows a viewer question or your own text as a large card just above the bottom bar. The name appears in the accent colour, the question in the name text colour. YouTube comments carry the YouTube icon, your own texts a **QUESTION** label.

- On the **YouTube comments** tab select a comment and press **Show on question card**; the card goes to air at once.
- On the **Question card** tab you can type a name and question yourself and press **Show on screen**.
- **Next approved comment** cycles through the comments you added to the ticker.
- When **Time on screen** runs out the card closes by itself (0 = stays until you press **Remove card**). The remaining time is shown on the tab.

## Stream Deck / Companion {#companion}

The program can be controlled from Stream Deck or Bitfocus Companion buttons. On the **Logo and vMix** tab, **Stream Deck / Companion…** shows the addresses and settings.

1. In Companion add a **Generic HTTP** connection with `http://localhost:8099/` as base URL.
2. Give each button a **GET** action with a command. Commands go to air immediately.

| Command | What it does |
|---|---|
| `isimlik/1/gizle`, `isimlik/1/goster`, `isimlik/1/degistir` | Guest 1 strap (1–9): hide, show, toggle |
| `isimlik/hepsi/gizle`, `isimlik/hepsi/goster` | All straps |
| `kart/sonraki` | Next approved comment on the question card |
| `kart/goster`, `kart/kaldir` | Show the Question card tab text / remove the card. `kart/goster?ad=Anna&metin=Hello` sends text too |
| `canli/degistir` (goster, gizle) | LIVE badge |
| `kayan/degistir` (goster, gizle) | Ticker |
| `yorumlar/degistir` (goster, gizle) | YouTube comments in the ticker |
| `gonder` | Send to air (F5) |

- By default only this computer can reach the address. If Companion runs elsewhere, tick **Allow other computers on the network** and use this computer's IP instead of `localhost`; Windows Firewall may ask once.
- If the port is in use, a red note appears; choose another port.
- Opening `http://localhost:8099/` in a browser lists all commands as clickable links.

## Problems {#sorunlar}

**The graphic in vMix does not change.** Do the folder in the program and the URL in vMix point to the same folder? Copy the address again with **Copy vMix address** and compare. Does the bottom right say "Sent"?

**New features (number of guests, colours) don't show in vMix.** The template in the folder is an older version; the program says so at the bottom right. Press **Install / refresh template** and **Reload** once in vMix.

**The graphic is shifted or cut off.** Width / Height of the vMix input must match the program's resolution (3840 × 2160 or 1920 × 1080). If the size is wrong, a red warning with the input's actual size appears in the middle of the graphic; it disappears once fixed.

**I want to update the template.** A new program version comes with a new template. Press **Install / refresh template**; names and settings are kept. Then right-click the input in vMix once and choose **Reload**.

**The logo does not appear.** The file may have been moved or deleted; the program shows "File not found". Choose the logo again.

**"Not sent" error.** No write permission for the folder, or the file is open in another program. Choose another folder.

Questions and feedback: the **Contact** link in the header or info@technoscopetv.com
