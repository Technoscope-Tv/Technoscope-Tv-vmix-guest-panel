# Technoscope vMix Guest Panel · Handbuch {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Hauptfenster](../ekran/panel-de-acik.png)

## Wofür ist es? {#ne}

Eine fertige vMix-Grafik für Live-Sendungen mit drei Gästen und ein kleines Programm, das sie steuert. Die Grafik hat drei Kamerarahmen, eine Namens- und Funktionsbauchbinde pro Gast, unten eine Leiste mit Logo, Thema, Laufschrift, Uhr, Datum und Ort sowie oben ein LIVE-Badge und ein Label.

Die Grafik wird in vMix als **Web Browser**-Eingang hinzugefügt. Alle Texte werden im Programm eingegeben; nach **Auf Sendung** ändert sich die Grafik in vMix in etwa 1 Sekunde. Kein Reload in vMix, kein Flackern.

## Schnellstart {#hizli}

1. Zip herunterladen, entpacken, exe doppelklicken. Keine Installation nötig.
2. Unter **Logo und vMix** auf **…** klicken und einen Ordner für die Vorlage wählen (z. B. `D:\vMix\Technoscope`). Das Programm installiert die Vorlage dort.
3. **vMix-Adresse kopieren** drücken.
4. In vMix **Add Input → Web Browser** öffnen. Adresse in **URL** einfügen, **Width 3840**, **Height 2160** eintragen (im 1080p-Projekt 1920 × 1080), **OK**.
5. Namen und weitere Angaben im Programm eintragen und **Auf Sendung** (F5) drücken.

> Zeigt Windows „Unbekannter Herausgeber“: **Weitere Informationen → Trotzdem ausführen**.

## vMix-Einstellungen {#vmix}

- **Eingangstyp:** Web Browser. Browser Version kann bleiben, das CSS-Feld bleibt leer.
- **Width / Height:** wie die **Auflösung** im Programm: 3840 × 2160 für 2160p, 1920 × 1080 für 1080p. Den von vMix vorgeschlagenen Wert 4096 auf 3840 ändern, sonst ist die Grafik verschoben.
- **Kameras:** Grafik auf die oberste Ebene legen (Overlay oder oberste Ebene eines Multi View). Die Kamerarahmen sind transparent; Kameras darunter platzieren.
- **Ordner:** URL in vMix und Ordner im Programm müssen übereinstimmen. Eine anderswohin kopierte Vorlage wird vom Programm nicht aktualisiert.
- Die Schriften (Chakra Petch, Inter) werden aus dem Internet geladen. Ohne Internet wird eine Windows-Schrift verwendet.

## Gäste {#konuklar}

- Die drei Zeilen entsprechen den drei Kamerarahmen von links nach rechts.
- **Name** und **Funktion** erscheinen genau wie eingegeben (Groß- oder Kleinschreibung). **Funktion** ist optional.
- **Zeigen** blendet die Bauchbinde des Gastes ein oder sanft aus. Ohne Name und Funktion blendet sie sich selbst aus.
- **Gästeliste:** regelmäßige Gäste speichern.
  - **+** speichert Name und Funktion der Zeile (bei gleichem Namen wird die Funktion aktualisiert).
  - Eine Person aus der Liste wählen schreibt Name und Funktion in die Zeile.
  - **−** löscht die gewählte Person aus der Liste.

## Sendungsangaben {#yayin}

| Feld | Wo es erscheint |
|---|---|
| Themen-Label | Blaue Box in der unteren Leiste (z. B. THEMA). Leer = ausgeblendet. |
| Thema | Große Schrift in der unteren Leiste |
| Laufschrift | Laufende Zeile in der unteren Leiste. Leer = ausgeblendet. |
| Laufschrift-Tempo | Sekunden pro Durchlauf. Kleiner = schneller. |
| Oberes Label | Label oben rechts |
| LIVE-Badge | Badge mit rotem Punkt oben links; Text änderbar |
| Uhr und Datum | Unten rechts (Uhr des Computers) |
| Ort | Unter der Uhr, z. B. MAINZ oder STUDIO 2 |

- **Auf Sendung (F5 oder Strg+Enter)** sendet die Änderungen an vMix.
- **Bei jeder Änderung automatisch senden** sendet eine halbe Sekunde nach dem Tippen. Ausgeschaltet lassen, wenn sich Texte nicht Buchstabe für Buchstabe auf Sendung ändern sollen.
- Ein oranger Hinweis unten rechts bedeutet: nicht gesendete Änderungen.
- Das Datum wird in der Programmsprache geschrieben (Türkçe, English, Deutsch).

## Logo {#logo}

- **technoscope · rund** und **technoscope · breites Banner** sind in der Vorlage enthalten.
- **Eigenes Logo:** mit **Datei wählen…** eine PNG, JPG, WEBP, SVG oder GIF wählen. Eine PNG mit transparentem Hintergrund ist am besten. **Rund** oder **Breit** wählen (das Programm schätzt anhand des Seitenverhältnisses).
- Das Programm kopiert das Logo als `ozel_logo` in den Vorlagenordner. Wird dieselbe Datei geändert und erneut gesendet, erscheint die neue Version.

## Probleme {#sorunlar}

**Die Grafik in vMix ändert sich nicht.** Zeigen Ordner im Programm und URL in vMix auf denselben Ordner? Adresse mit **vMix-Adresse kopieren** neu holen und vergleichen. Steht unten rechts „Gesendet“?

**Die Grafik ist verschoben oder abgeschnitten.** Width / Height des vMix-Eingangs müssen zur Auflösung im Programm passen (3840 × 2160 oder 1920 × 1080).

**Ich möchte die Vorlage aktualisieren.** Eine neue Programmversion bringt eine neue Vorlage mit. **Vorlage installieren** drücken; Namen und Einstellungen bleiben erhalten. Danach in vMix einmal mit Rechtsklick auf den Eingang **Reload** wählen.

**Das Logo erscheint nicht.** Die Datei wurde evtl. verschoben oder gelöscht; das Programm zeigt „Datei nicht gefunden“. Logo neu wählen.

**Fehler „Nicht gesendet“.** Keine Schreibrechte im Ordner oder die Datei ist in einem anderen Programm geöffnet. Anderen Ordner wählen.

Fragen und Feedback: Link **Kontakt** in der Kopfzeile oder info@technoscopetv.com
