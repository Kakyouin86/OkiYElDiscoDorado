"""itch.io cover of Oki & El Disco Dorado with the studio badge "Los Manny Calavera" (#OKI-ITCH6, 2026-12-06).

Leo: "Asegurate de que la thumb ahora sea de Los Manny Calavera (la tenes que hacer usando la que hay). Me gusta la
de la calavera con cuerpo completo."

Reads the cover as it was first downloaded from itch (Marketing/Itch.io Covers/Originals/Oki & El Disco Dorado.png,
537x419), centre-crops and scales it to the itch cover shape exactly as the previous studio-logo cover was made, and
lays the round badge (Assets/.../UI/Opening/Los Manny Calavera Logo - 02.jpg, the full-body skeleton) in the
bottom-left corner, where the old studio logo was. The badge is cut out of its square picture as a circle (with its
outer beige rim) and gets a soft drop shadow. Writes a 1260x1000 master and the 630x500 itch cover.

Usage: python make_itch_cover.py
"""
import os
from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.abspath(os.path.join(HERE, "..", ".."))
COVERS = os.path.join(REPO, "Marketing", "Itch.io Covers")
ORIGINAL = os.path.join(COVERS, "Originals", "Oki & El Disco Dorado.png")
BADGE = os.path.join(REPO, "Assets", "Oki & El Disco Dorado", "UI", "Opening", "Los Manny Calavera Logo - 02.jpg")
OUT = os.path.join(COVERS, "Oki & El Disco Dorado (Los Manny Calavera Logo)")

W, H = 1260, 1000
BADGE_D = 128          # badge diameter on the 1260x1000 master (64 px on the itch cover; was 300 / 150, "ES ENORME EL LOGO", Leo 12-06)
MARGIN = 28            # 14 px on the cover, the old studio logo's margin
CENTRE, RADIUS = (511.5, 510.0), 488.0   # the badge's circle in its 1024 picture, beige rim included


def compose(img):
    """Centre-crop to 1260:1000 and scale (the whole cover, as itch shows it)."""
    r = W / H
    if img.width / img.height > r:
        w = round(img.height * r); x0 = (img.width - w) // 2
        img = img.crop((x0, 0, x0 + w, img.height))
    else:
        h = round(img.width / r); y0 = (img.height - h) // 2
        img = img.crop((0, y0, img.width, y0 + h))
    return img.resize((W, H), Image.LANCZOS)


def round_badge():
    """The badge cut out as a circle (anti-aliased edge), scaled to BADGE_D."""
    pic = Image.open(BADGE).convert("RGB")
    ss = 4
    mask = Image.new("L", (pic.width * ss, pic.height * ss), 0)
    cx, cy = CENTRE
    ImageDraw.Draw(mask).ellipse(((cx - RADIUS) * ss, (cy - RADIUS) * ss, (cx + RADIUS) * ss, (cy + RADIUS) * ss), fill=255)
    mask = mask.resize(pic.size, Image.LANCZOS)
    badge = pic.convert("RGBA")
    badge.putalpha(mask)
    box = (round(cx - RADIUS) - 2, round(cy - RADIUS) - 2, round(cx + RADIUS) + 3, round(cy + RADIUS) + 3)
    badge = badge.crop(box)
    return badge.resize((BADGE_D, BADGE_D), Image.LANCZOS)


def main():
    art = compose(Image.open(ORIGINAL).convert("RGB")).convert("RGBA")
    badge = round_badge()
    x, y = MARGIN, H - BADGE_D - MARGIN
    shadow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(shadow).ellipse((x + 3, y + 5, x + BADGE_D + 3, y + BADGE_D + 5), fill=(0, 0, 0, 150))
    art.alpha_composite(shadow.filter(ImageFilter.GaussianBlur(6)))
    art.alpha_composite(badge, (x, y))
    out = art.convert("RGB")
    out.save(OUT + " (Master 1260x1000).png")
    out.resize((630, 500), Image.LANCZOS).save(OUT + ".png")
    print("written:", OUT + ".png", "and the 1260x1000 master")


if __name__ == "__main__":
    main()
