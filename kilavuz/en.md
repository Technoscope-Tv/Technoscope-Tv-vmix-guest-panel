# Technoscope vMix Guest Panel · User manual {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Main window](../ekran/panel-en-acik.png)

## What does it do? {#ne}

A ready-made vMix graphic for live shows with three guests, plus a small program that controls it. The graphic has three camera frames, a name and title strap for each guest, a bottom bar with logo, topic, ticker, clock, date and location, and a LIVE badge and a label at the top.

The graphic is added to vMix as a **Web Browser** input. You type everything in the program; after **Send to air** the graphic in vMix changes in about 1 second. No Reload in vMix, no flicker.

## Quick start {#hizli}

1. Download the zip, unzip it, double-click the exe. No installation needed.
2. In **Logo and vMix**, press **…** and choose a folder for the template (e.g. `D:\vMix\Technoscope`). The program installs the template there.
3. Press **Copy vMix address**.
4. In vMix open **Add Input → Web Browser**. Paste the address into **URL**, set **Width 3840**, **Height 2160** (1920 × 1080 in a 1080p project) and press **OK**.
5. Type the names and other details in the program and press **Send to air** (F5).

> If Windows shows "unknown publisher": **More info → Run anyway**.

## vMix settings {#vmix}

- **Input type:** Web Browser. Browser Version can stay as it is, leave the CSS box empty.
- **Width / Height:** must match the program's **Resolution**: 3840 × 2160 for 2160p, 1920 × 1080 for 1080p. Change vMix's suggested 4096 to 3840, otherwise the graphic is shifted.
- **Cameras:** put the graphic on the top layer (overlay, or top layer of a Multi View). The camera frames are transparent; place the cameras underneath.
- **Folder:** the URL in vMix and the folder in the program must be the same. If you copy the template elsewhere, the program does not update that copy.
- The fonts (Chakra Petch, Inter) are loaded from the internet. Without internet the graphic uses a Windows font.

## Guests {#konuklar}

- The three rows match the three camera frames from left to right.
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
| Ticker | Scrolling line in the bottom bar. Hidden when empty. |
| Ticker speed | Seconds per pass. Smaller = faster. |
| Top label | Label at the top right |
| LIVE badge | Badge with red dot at the top left; text can be changed |
| Clock and date | Bottom right (computer clock) |
| Location | Under the clock, e.g. LONDON or STUDIO 2 |

- **Send to air (F5 or Ctrl+Enter)** sends the changes to vMix.
- **Send automatically on every change** sends half a second after you stop typing. Keep it off if you don't want viewers to see text change letter by letter.
- An orange note at the bottom right means there are unsent changes.
- The date is written in the program's language (Türkçe, English, Deutsch).

## Logo {#logo}

- **technoscope · round** and **technoscope · wide banner** are built into the template.
- **My own logo:** choose a PNG, JPG, WEBP, SVG or GIF with **Choose file…**. A PNG with transparent background works best. Pick **Round** or **Wide** (the program guesses from the image proportions).
- The program copies the logo into the template folder as `ozel_logo`. If you change the same file and send again, the new version appears.

## Problems {#sorunlar}

**The graphic in vMix does not change.** Do the folder in the program and the URL in vMix point to the same folder? Copy the address again with **Copy vMix address** and compare. Does the bottom right say "Sent"?

**The graphic is shifted or cut off.** Width / Height of the vMix input must match the program's resolution (3840 × 2160 or 1920 × 1080).

**I want to update the template.** A new program version comes with a new template. Press **Install / refresh template**; names and settings are kept. Then right-click the input in vMix once and choose **Reload**.

**The logo does not appear.** The file may have been moved or deleted; the program shows "File not found". Choose the logo again.

**"Not sent" error.** No write permission for the folder, or the file is open in another program. Choose another folder.

Questions and feedback: the **Contact** link in the header or info@technoscopetv.com
