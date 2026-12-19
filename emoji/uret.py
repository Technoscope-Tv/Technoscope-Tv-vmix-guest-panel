# Technoscope yüz emojileri: kendi çizimlerimiz (MIT). YouTube'un görselleri kullanılmaz.
# Çıktı: yuzler.txt (renkler + ifadeler, SVG parçaları) ve yuzler.png (satır = renk, sütun = ifade, 72 px kare).
# Kullanım: python emoji/uret.py "C:/Program Files/Google/Chrome/Application/chrome.exe"
import os, subprocess, sys, tempfile
K = "#1d2033"
RENK = [("blue", "#4aa8ff", "#1c62c4"), ("red", "#ff5a5a", "#b81f2e"), ("purple", "#a678ff", "#6234c9"), ("green", "#4fd17a", "#1b8a46"), ("orange", "#ff9f43", "#cc6210"),
        ("fuchsia", "#f25ad0", "#a81f8a"), ("pink", "#ff9cc2", "#d8578a"), ("turquoise", "#3ed6cf", "#158c8c"), ("yellow", "#ffd43b", "#d19a06")]
YUZ = ('<circle cx="32" cy="32" r="30" fill="{C}"/><path d="M3 39a30 30 0 0 0 58 0a34 34 0 0 1-58 0z" fill="{D}" opacity=".55"/>'
       '<ellipse cx="20" cy="12" rx="9" ry="3.5" fill="#fff" opacity=".4" transform="rotate(-32 20 12)"/>')
GOZ = f'<ellipse cx="22" cy="27" rx="4" ry="5.5" fill="{K}"/><ellipse cx="42" cy="27" rx="4" ry="5.5" fill="{K}"/><circle cx="23.5" cy="25" r="1.4" fill="#fff"/><circle cx="43.5" cy="25" r="1.4" fill="#fff"/>'
def cizgi(d, w=3.2, r=K): return f'<path d="{d}" fill="none" stroke="{r}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round"/>'
GULUS = cizgi("M19 40q13 12 26 0")
ACIK = f'<path d="M17 38h30a15 14 0 0 1-30 0z" fill="{K}"/><path d="M24 48q8-6 16 0q-8 6-16 0z" fill="#ff6b81"/>'
KAPALI = cizgi("M16 28q6-7 12 0M36 28q6-7 12 0")
def damla(x, y, b=1): return f'<path transform="translate({x} {y}) scale({b})" d="M0-8q6 8 6 12a6 6 0 0 1-12 0q0-4 6-12z" fill="#e4f6ff" stroke="#2b86d9" stroke-width="1"/>'
def kalp(x, y, b, r="#ff2f55"): return f'<path transform="translate({x} {y}) scale({b})" d="M0 9C-14-1-8-10-3-8Q-1-7 0-5Q1-7 3-8C8-10 14-1 0 9z" fill="{r}"/>'
def yildiz(x): return f'<path transform="translate({x} 26)" d="M0-9L2.6-3L9-2.6L4 1.6L5.6 8L0 4.5L-5.6 8L-4 1.6L-9-2.6L-2.6-3z" fill="#fff27a" stroke="{K}" stroke-width="1"/>'
def iri(x): return f'<circle cx="{x}" cy="27" r="9" fill="#fff"/><circle cx="{x}" cy="27" r="4" fill="{K}"/>'
# Sıra önemli: addaki ilk uyan ifade geçerli
IFADE = [
    ("heart-eyes", YUZ + kalp(21, 26, 1.05) + kalp(43, 26, 1.05) + ACIK),
    ("star-eyes", YUZ + yildiz(21) + yildiz(43) + ACIK),
    ("heart-shape", '<path d="M32 60C-8 34 2 4 19 5q9 1 13 9q4-8 13-9c17-1 27 29-13 55z" fill="{C}"/><path d="M32 60C18 51 10 42 6 33q10 14 26 18q16-4 26-18q-4 9-26 27z" fill="{D}" opacity=".5"/>' + GOZ + cizgi("M22 38q10 9 20 0")),
    ("three-eyes", YUZ + iri(16).replace('r="9"', 'r="7"') + iri(48).replace('r="9"', 'r="7"') + '<circle cx="32" cy="20" r="7" fill="#fff"/>' + f'<circle cx="32" cy="20" r="4" fill="{K}"/>' + GULUS),
    ("smiling-tears", YUZ + KAPALI + ACIK + damla(10, 38, .9) + damla(54, 38, .9)),
    ("crying", YUZ + cizgi("M15 26q6 5 12 0M37 26q6 5 12 0") + '<path d="M17 30h8v24q-4 4-8 1zM39 30h8v25q-4 3-8-1z" fill="#d4f0ff" stroke="#2b86d9" stroke-width="1"/>' + f'<ellipse cx="32" cy="46" rx="6" ry="7" fill="{K}"/>'),
    ("tears", YUZ + GOZ + cizgi("M23 46q9-8 18 0") + damla(18, 43) + damla(46, 43)),
    ("fangs", YUZ + GOZ + cizgi("M14 18l12 4M50 18l-12 4") + f'<path d="M16 38h32a16 13 0 0 1-32 0z" fill="{K}"/><path d="M21 38h6l-3 7zM37 38h6l-3 7z" fill="#fff"/>'),
    ("sweating", YUZ + GOZ + GULUS + damla(52, 18, 1.1)),
    ("covering-eyes", YUZ + GULUS + '<g fill="{C}" stroke="{D}" stroke-width="2"><path d="M8 34V21q0-4 3.500-4t3.500 4v-4q0-4 3.500-4t3.500 4v4q0-4 3.500-4t3.500 4v13q-10 8-21 0z"/><path d="M35 34V21q0-4 3.500-4t3.500 4v-4q0-4 3.500-4t3.500 4v4q0-4 3.500-4t3.500 4v13q-10 8-21 0z"/></g>'),
    ("biting-nails", YUZ + iri(21) + iri(43) + f'<rect x="19" y="41" width="26" height="9" rx="4" fill="#fff" stroke="{K}" stroke-width="2"/>' + cizgi("M26 41v9M32 41v9M38 41v9", 1.6) + '<g fill="{C}" stroke="{D}" stroke-width="2"><rect x="13" y="47" width="7" height="14" rx="3.500"/><rect x="21" y="48" width="7" height="14" rx="3.500"/><rect x="36" y="48" width="7" height="14" rx="3.500"/><rect x="44" y="47" width="7" height="14" rx="3.500"/></g>'),
    ("raised-eyebrow", YUZ + GOZ + cizgi("M15 20h13M35 14q7-6 13 0") + cizgi("M23 43h18")),
    ("tongue-out", YUZ + GOZ + cizgi("M18 39h28") + f'<path d="M26 39h14v9a7 7 0 0 1-14 0z" fill="#ff5c7a" stroke="{K}" stroke-width="2"/>' + cizgi("M33 41v7", 1.6, "#b8304c")),
    ("question-mark", YUZ + cizgi("M22 24q0-11 10-11t10 10q0 7-10 11v5", 6, "#fff") + '<circle cx="32" cy="50" r="4" fill="#fff"/>'),
    ("drinking", YUZ + KAPALI + f'<path d="M20 38h24v14q0 8-8 8h-8q-8 0-8-8z" fill="#fff" stroke="{K}" stroke-width="2"/><ellipse cx="32" cy="38" rx="12" ry="3" fill="#7a4a28" stroke="{K}" stroke-width="2"/>' + cizgi("M44 43q8-1 7 5t-7 5", 2.6)),
    ("droopy-eyes", YUZ + f'<circle cx="21" cy="28" r="8" fill="#fff"/><circle cx="43" cy="28" r="8" fill="#fff"/><circle cx="21" cy="31" r="3.500" fill="{K}"/><circle cx="43" cy="31" r="3.500" fill="{K}"/>' + '<path d="M12 28a9 9 0 0 1 18 0zM34 28a9 9 0 0 1 18 0z" fill="{D}"/>' + cizgi("M24 46q8-4 16 0")),
    ("frowning", YUZ + GOZ + cizgi("M14 17l12 3M50 17l-12 3") + cizgi("M20 48q12-12 24 0")),
    ("wide-eyes", YUZ + iri(20) + iri(44) + f'<ellipse cx="32" cy="47" rx="5" ry="6" fill="{K}"/>'),
    ("smiling", YUZ + GOZ + GULUS + '<ellipse cx="13" cy="38" rx="4" ry="2.500" fill="{D}" opacity=".6"/><ellipse cx="51" cy="38" rx="4" ry="2.500" fill="{D}" opacity=".6"/>'),
]
d = os.path.dirname(os.path.abspath(__file__))
with open(os.path.join(d, "yuzler.txt"), "w", encoding="utf-8", newline="\n") as f:
    for r in RENK: f.write("renk|" + "|".join(r) + "\n")
    for a, s in IFADE: f.write("ifade|" + a + "|" + s.replace("3.500", "3.5").replace("2.500", "2.5") + "\n")
H = 72; w, h = H * len(IFADE), H * len(RENK)
g = "".join(f'<svg style="position:absolute;left:{x*H+2}px;top:{y*H+2}px" width="{H-4}" height="{H-4}" viewBox="0 0 64 64">' + s.replace("{C}", c).replace("{D}", k) + "</svg>" for y, (_, c, k) in enumerate(RENK) for x, (_, s) in enumerate(IFADE))
with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as t:
    p = os.path.join(t, "y.html"); open(p, "w", encoding="utf-8").write(f'<body style="margin:0;overflow:hidden">{g}')
    subprocess.run([sys.argv[1], "--headless=new", "--disable-gpu", "--user-data-dir=" + os.path.join(t, "c"), "--default-background-color=00000000", f"--window-size={w},{h}", "--screenshot=" + os.path.join(d, "yuzler.png"), "file:///" + p.replace("\\", "/")], check=True, timeout=90)
