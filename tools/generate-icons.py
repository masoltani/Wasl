#!/usr/bin/env python3
"""Génère les icônes de la PWA Wasl (marque provisoire : un « W » blanc sur fond vert).

Usage : python3 tools/generate-icons.py
Dépendance : Pillow (pip install pillow). Les PNG produits sont versionnés ; ce script ne sert qu'à les régénérer
quand la marque change.
"""
from pathlib import Path

from PIL import Image, ImageDraw

GREEN = (15, 107, 92, 255)
WHITE = (255, 255, 255, 255)
OUT = Path(__file__).resolve().parent.parent / "src" / "Wasl.Web" / "wwwroot" / "icons"
SCALE = 4  # sur-échantillonnage pour des bords lisses


def draw_mark(draw: ImageDraw.ImageDraw, size: int, mark_ratio: float) -> None:
    """Un « W » dessiné au trait, centré. Il reste dans la zone sûre des icônes « maskable »."""
    mark = size * mark_ratio
    left = (size - mark) / 2
    top = (size - mark * 0.8) / 2
    height = mark * 0.8
    step = mark / 4
    points = [
        (left, top),
        (left + step, top + height),
        (left + 2 * step, top + height * 0.35),
        (left + 3 * step, top + height),
        (left + 4 * step, top),
    ]
    draw.line(points, fill=WHITE, width=max(2, round(size * 0.07)), joint="curve")


def make_icon(size: int, *, maskable: bool) -> Image.Image:
    big = size * SCALE
    image = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)

    if maskable:
        draw.rectangle((0, 0, big, big), fill=GREEN)  # plein cadre : le système applique son propre masque
        draw_mark(draw, big, 0.5)  # reste dans les 80 % centraux recommandés
    else:
        draw.rounded_rectangle((0, 0, big - 1, big - 1), radius=big * 0.22, fill=GREEN)
        draw_mark(draw, big, 0.56)

    return image.resize((size, size), Image.LANCZOS)


def main() -> None:
    OUT.mkdir(parents=True, exist_ok=True)
    targets = [
        ("icon-192.png", 192, False),
        ("icon-512.png", 512, False),
        ("icon-maskable-512.png", 512, True),
        ("apple-touch-icon.png", 180, True),  # iOS applique lui-même les coins arrondis
        ("favicon.png", 64, False),
    ]
    for name, size, maskable in targets:
        make_icon(size, maskable=maskable).save(OUT / name, optimize=True)
        print(f"{name} ({size}x{size})")


if __name__ == "__main__":
    main()
