import os
import math
import random
from PIL import Image, ImageDraw, ImageFilter

CLASSIC_DIR = 'Assets/Sprites/Themes/Classic'
XMAS_DIR = 'Assets/Sprites/Themes/Christmas'

os.makedirs(CLASSIC_DIR, exist_ok=True)
os.makedirs(XMAS_DIR, exist_ok=True)


def save_supersampled(draw_fn, filepath, size=(128, 128), scale=2):
    hr = (size[0] * scale, size[1] * scale)
    img = Image.new('RGBA', hr, (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    draw_fn(d, hr[0], hr[1], scale)
    out = img.resize(size, Image.Resampling.LANCZOS)
    out.save(filepath)


def save_image_supersampled(build_fn, filepath, size=(128, 128), scale=2):
    hr = (size[0] * scale, size[1] * scale)
    img = build_fn(hr[0], hr[1], scale)
    out = img.resize(size, Image.Resampling.LANCZOS)
    out.save(filepath)


def draw_bevel_rect(d, w, h, b, fill, top_col, bot_col, outer_col=None):
    if outer_col is not None:
        d.rectangle([0, 0, w - 1, h - 1], fill=outer_col)
        o = max(1, b // 4)
    else:
        o = 0
    d.rectangle([o, o, w - 1 - o, h - 1 - o], fill=fill)
    # Top & Left highlight bevel
    d.polygon([(o, o), (w - 1 - o, o), (w - 1 - o - b, o + b), (o + b, o + b)], fill=top_col)
    d.polygon([(o, o), (o + b, o + b), (o + b, h - 1 - o - b), (o, h - 1 - o)], fill=top_col)
    # Bottom & Right shadow bevel
    d.polygon([(o, h - 1 - o), (o + b, h - 1 - o - b), (w - 1 - o - b, h - 1 - o - b), (w - 1 - o, h - 1 - o)], fill=bot_col)
    d.polygon([(w - 1 - o, o), (w - 1 - o, h - 1 - o), (w - 1 - o - b, h - 1 - o - b), (w - 1 - o - b, o + b)], fill=bot_col)


# ==============================================================================
# CLASSIC WINDOWS 95 / XP MINESWEEPER THEME
# ==============================================================================

def classic_cell_closed(d, w, h, s):
    draw_bevel_rect(d, w, h, 8 * s,
                    fill=(192, 192, 192, 255),
                    top_col=(255, 255, 255, 255),
                    bot_col=(128, 128, 128, 255))


def classic_cell_hover(d, w, h, s):
    draw_bevel_rect(d, w, h, 8 * s,
                    fill=(212, 212, 212, 255),
                    top_col=(255, 255, 255, 255),
                    bot_col=(140, 140, 140, 255))


def classic_cell_pressed(d, w, h, s):
    d.rectangle([0, 0, w - 1, h - 1], fill=(128, 128, 128, 255))
    b = 3 * s
    d.rectangle([b, b, w - 1, h - 1], fill=(192, 192, 192, 255))


def classic_cell_revealed(d, w, h, s):
    d.rectangle([0, 0, w - 1, h - 1], fill=(192, 192, 192, 255))
    b = 2 * s
    d.line([(0, b // 2), (w - 1, b // 2)], fill=(128, 128, 128, 255), width=b)
    d.line([(b // 2, 0), (b // 2, h - 1)], fill=(128, 128, 128, 255), width=b)
    d.line([(0, h - 1), (w - 1, h - 1)], fill=(168, 168, 168, 160), width=max(1, s))
    d.line([(w - 1, 0), (w - 1, h - 1)], fill=(168, 168, 168, 160), width=max(1, s))


def classic_cell_exploded(d, w, h, s):
    d.rectangle([0, 0, w - 1, h - 1], fill=(255, 0, 0, 255))
    b = 2 * s
    d.line([(0, b // 2), (w - 1, b // 2)], fill=(128, 0, 0, 255), width=b)
    d.line([(b // 2, 0), (b // 2, h - 1)], fill=(128, 0, 0, 255), width=b)


def classic_icon_flag(d, w, h, s):
    cx, cy = w // 2, h // 2
    # Stepped black base
    d.rectangle([cx - 24 * s, cy + 20 * s, cx + 24 * s, cy + 29 * s], fill=(0, 0, 0, 255))
    d.rectangle([cx - 14 * s, cy + 12 * s, cx + 14 * s, cy + 21 * s], fill=(0, 0, 0, 255))
    # Black flagpole
    d.rectangle([cx - 2 * s, cy - 26 * s, cx + 5 * s, cy + 14 * s], fill=(0, 0, 0, 255))
    # Red triangular flag pointing left (iconic Win95 look!)
    d.polygon([
        (cx + 5 * s, cy - 30 * s),
        (cx - 26 * s, cy - 13 * s),
        (cx + 5 * s, cy + 3 * s)
    ], fill=(255, 0, 0, 255))
    d.polygon([
        (cx + 2 * s, cy - 26 * s),
        (cx - 19 * s, cy - 13 * s),
        (cx - 3 * s, cy - 13 * s)
    ], fill=(255, 80, 80, 120))


def classic_icon_mine(d, w, h, s):
    cx, cy = w // 2, h // 2
    r = 22 * s
    spike_len = 34 * s
    # Cross spikes
    d.rectangle([cx - 4 * s, cy - spike_len, cx + 4 * s, cy + spike_len], fill=(0, 0, 0, 255))
    d.rectangle([cx - spike_len, cy - 4 * s, cx + spike_len, cy + 4 * s], fill=(0, 0, 0, 255))
    # Diagonal spikes
    for ang in (45, 135, 225, 315):
        rad = math.radians(ang)
        x2 = cx + math.cos(rad) * (spike_len - 5 * s)
        y2 = cy + math.sin(rad) * (spike_len - 5 * s)
        d.line([(cx, cy), (x2, y2)], fill=(0, 0, 0, 255), width=7 * s)
    # Main sphere
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(0, 0, 0, 255))
    # Iconic white square glint
    d.rectangle([cx - 10 * s, cy - 10 * s, cx - 2 * s, cy - 2 * s], fill=(255, 255, 255, 255))


def classic_icon_false_flag(d, w, h, s):
    classic_icon_flag(d, w, h, s)
    cx, cy = w // 2, h // 2
    d.line([(cx - 26 * s, cy - 26 * s), (cx + 26 * s, cy + 26 * s)], fill=(255, 0, 0, 255), width=7 * s)
    d.line([(cx - 26 * s, cy + 26 * s), (cx + 26 * s, cy - 26 * s)], fill=(255, 0, 0, 255), width=7 * s)


def _classic_face_base(d, w, h, s):
    cx, cy = w // 2, h // 2
    r = 34 * s
    # Subtle raised classic button background rim
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(255, 255, 0, 255), outline=(0, 0, 0, 255), width=4 * s)


def classic_face_normal(d, w, h, s):
    _classic_face_base(d, w, h, s)
    cx, cy = w // 2, h // 2
    d.ellipse([cx - 14 * s, cy - 14 * s, cx - 6 * s, cy - 6 * s], fill=(0, 0, 0, 255))
    d.ellipse([cx + 6 * s, cy - 14 * s, cx + 14 * s, cy - 6 * s], fill=(0, 0, 0, 255))
    d.arc([cx - 18 * s, cy - 6 * s, cx + 18 * s, cy + 19 * s], start=15, end=165, fill=(0, 0, 0, 255), width=4 * s)


def classic_face_alert(d, w, h, s):
    _classic_face_base(d, w, h, s)
    cx, cy = w // 2, h // 2
    d.ellipse([cx - 15 * s, cy - 16 * s, cx - 5 * s, cy - 6 * s], fill=(0, 0, 0, 255))
    d.ellipse([cx + 5 * s, cy - 16 * s, cx + 15 * s, cy - 6 * s], fill=(0, 0, 0, 255))
    d.ellipse([cx - 8 * s, cy + 4 * s, cx + 8 * s, cy + 20 * s], outline=(0, 0, 0, 255), width=4 * s)


def classic_face_win(d, w, h, s):
    _classic_face_base(d, w, h, s)
    cx, cy = w // 2, h // 2
    # Iconic Win95 black sunglasses
    d.line([(cx - 33 * s, cy - 4 * s), (cx - 22 * s, cy - 10 * s)], fill=(0, 0, 0, 255), width=4 * s)
    d.line([(cx + 33 * s, cy - 4 * s), (cx + 22 * s, cy - 10 * s)], fill=(0, 0, 0, 255), width=4 * s)
    d.line([(cx - 24 * s, cy - 11 * s), (cx + 24 * s, cy - 11 * s)], fill=(0, 0, 0, 255), width=4 * s)
    d.ellipse([cx - 21 * s, cy - 12 * s, cx - 3 * s, cy + 3 * s], fill=(0, 0, 0, 255))
    d.ellipse([cx + 3 * s, cy - 12 * s, cx + 21 * s, cy + 3 * s], fill=(0, 0, 0, 255))
    d.arc([cx - 16 * s, cy - 4 * s, cx + 16 * s, cy + 19 * s], start=20, end=160, fill=(0, 0, 0, 255), width=4 * s)


def classic_face_defeat(d, w, h, s):
    _classic_face_base(d, w, h, s)
    cx, cy = w // 2, h // 2
    # X eyes
    for ex in (cx - 11 * s, cx + 11 * s):
        d.line([(ex - 5 * s, cy - 14 * s), (ex + 5 * s, cy - 4 * s)], fill=(0, 0, 0, 255), width=4 * s)
        d.line([(ex - 5 * s, cy - 4 * s), (ex + 5 * s, cy - 14 * s)], fill=(0, 0, 0, 255), width=4 * s)
    d.arc([cx - 16 * s, cy + 6 * s, cx + 16 * s, cy + 28 * s], start=200, end=340, fill=(0, 0, 0, 255), width=4 * s)


def classic_panel_deck(d, w, h, s):
    draw_bevel_rect(d, w, h, 8 * s,
                    fill=(192, 192, 192, 255),
                    top_col=(255, 255, 255, 255),
                    bot_col=(128, 128, 128, 255),
                    outer_col=(64, 64, 64, 255))


def classic_panel_modal(d, w, h, s):
    draw_bevel_rect(d, w, h, 6 * s,
                    fill=(192, 192, 192, 255),
                    top_col=(255, 255, 255, 255),
                    bot_col=(128, 128, 128, 255),
                    outer_col=(0, 0, 0, 255))


def classic_panel_danger(d, w, h, s):
    draw_bevel_rect(d, w, h, 6 * s,
                    fill=(206, 194, 194, 255),
                    top_col=(255, 240, 240, 255),
                    bot_col=(140, 64, 64, 255),
                    outer_col=(128, 0, 0, 255))


def classic_button_normal(d, w, h, s):
    draw_bevel_rect(d, w, h, 5 * s,
                    fill=(192, 192, 192, 255),
                    top_col=(255, 255, 255, 255),
                    bot_col=(128, 128, 128, 255),
                    outer_col=(64, 64, 64, 255))


def classic_button_accent(d, w, h, s):
    draw_bevel_rect(d, w, h, 5 * s,
                    fill=(0, 0, 128, 255),
                    top_col=(104, 130, 210, 255),
                    bot_col=(0, 0, 72, 255),
                    outer_col=(0, 0, 0, 255))


def classic_button_danger(d, w, h, s):
    draw_bevel_rect(d, w, h, 5 * s,
                    fill=(190, 24, 24, 255),
                    top_col=(255, 110, 110, 255),
                    bot_col=(100, 0, 0, 255),
                    outer_col=(0, 0, 0, 255))


def classic_tab_active(d, w, h, s):
    # Classic recessed active tab with navy accent bar on bottom
    draw_bevel_rect(d, w, h, 4 * s,
                    fill=(220, 220, 220, 255),
                    top_col=(128, 128, 128, 255),
                    bot_col=(255, 255, 255, 255))
    d.rectangle([4 * s, h - 7 * s, w - 4 * s, h - 2 * s], fill=(0, 0, 128, 255))


def classic_card_active(d, w, h, s):
    draw_bevel_rect(d, w, h, 5 * s,
                    fill=(216, 226, 242, 255),
                    top_col=(255, 255, 255, 255),
                    bot_col=(0, 0, 128, 255),
                    outer_col=(0, 0, 128, 255))


def classic_slot_counter(d, w, h, s):
    # Classic black LCD recessed frame
    draw_bevel_rect(d, w, h, 5 * s,
                    fill=(0, 0, 0, 255),
                    top_col=(128, 128, 128, 255),
                    bot_col=(255, 255, 255, 255))


def classic_slot_inset(d, w, h, s):
    draw_bevel_rect(d, w, h, 6 * s,
                    fill=(176, 176, 176, 255),
                    top_col=(128, 128, 128, 255),
                    bot_col=(255, 255, 255, 255))


def classic_slot_mini(d, w, h, s):
    draw_bevel_rect(d, w, h, 4 * s,
                    fill=(218, 218, 218, 255),
                    top_col=(128, 128, 128, 255),
                    bot_col=(255, 255, 255, 255))


# ==============================================================================
# MERRY CHRISTMAS THEME (Festive pine, cranberry, gold + frost & rime!)
# ==============================================================================

def xmas_cell_closed(d, w, h, s):
    rad = 8 * s
    # Deep frosted spruce-teal body with icy rim
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(30, 74, 84, 255), outline=(140, 212, 236, 210), width=2 * s)
    # Soft snow-frost cap along top edge
    d.rounded_rectangle([6 * s, 4 * s, w - 6 * s, 14 * s], radius=5 * s, fill=(216, 244, 255, 165))
    d.rounded_rectangle([12 * s, 5 * s, w - 22 * s, 10 * s], radius=3 * s, fill=(255, 255, 255, 180))
    # Tiny frost crystal star in the center
    cx, cy = w // 2, h // 2 + 2 * s
    r = 5 * s
    col = (195, 235, 252, 130)
    d.line([(cx - r, cy), (cx + r, cy)], fill=col, width=max(1, s))
    d.line([(cx, cy - r), (cx, cy + r)], fill=col, width=max(1, s))
    r2 = int(r * 0.7)
    d.line([(cx - r2, cy - r2), (cx + r2, cy + r2)], fill=col, width=max(1, s))
    d.line([(cx - r2, cy + r2), (cx + r2, cy - r2)], fill=col, width=max(1, s))


def xmas_cell_hover(d, w, h, s):
    rad = 8 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(44, 102, 114, 255), outline=(255, 214, 102, 255), width=3 * s)
    d.rounded_rectangle([6 * s, 4 * s, w - 6 * s, 14 * s], radius=5 * s, fill=(238, 250, 255, 215))
    cx, cy = w // 2, h // 2 + 2 * s
    r = 7 * s
    col = (255, 224, 130, 210)
    d.line([(cx - r, cy), (cx + r, cy)], fill=col, width=2 * s)
    d.line([(cx, cy - r), (cx, cy + r)], fill=col, width=2 * s)


def xmas_cell_pressed(d, w, h, s):
    rad = 8 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(18, 42, 50, 255), outline=(90, 150, 175, 190), width=2 * s)


def xmas_cell_revealed(d, w, h, s):
    rad = 8 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(13, 30, 38, 255), outline=(66, 118, 138, 155), width=max(1, s))
    # Subtle corner frost flecks
    d.ellipse([6 * s, 6 * s, 9 * s, 9 * s], fill=(190, 232, 255, 70))
    d.ellipse([w - 9 * s, h - 9 * s, w - 6 * s, h - 6 * s], fill=(190, 232, 255, 55))


def xmas_cell_exploded(d, w, h, s):
    rad = 8 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(138, 22, 34, 255), outline=(255, 210, 96, 255), width=3 * s)
    cx, cy = w // 2, h // 2
    d.ellipse([cx - 26 * s, cy - 26 * s, cx + 26 * s, cy + 26 * s], fill=(220, 48, 60, 215))
    d.ellipse([cx - 14 * s, cy - 14 * s, cx + 14 * s, cy + 14 * s], fill=(255, 232, 160, 255))


def xmas_icon_flag(d, w, h, s):
    cx, cy = w // 2, h // 2
    sx = cx - 10 * s
    # Golden base & candy-striped pole
    d.rounded_rectangle([sx - 10 * s, cy + 20 * s, sx + 14 * s, cy + 27 * s], radius=3 * s, fill=(246, 196, 83, 255))
    d.line([(sx, cy - 26 * s), (sx, cy + 22 * s)], fill=(255, 250, 245, 255), width=5 * s)
    for y_off in range(-22, 18, 10):
        d.line([(sx - 2 * s, cy + y_off * s), (sx + 2 * s, cy + (y_off + 4) * s)], fill=(217, 56, 72, 255), width=3 * s)
    # Festive crimson pennant with white fur trim & gold star dot
    pennant = [(sx + 2 * s, cy - 26 * s), (sx + 34 * s, cy - 12 * s), (sx + 2 * s, cy + 2 * s)]
    d.polygon(pennant, fill=(217, 46, 62, 255), outline=(255, 240, 220, 255))
    d.line([(sx + 2 * s, cy - 26 * s), (sx + 34 * s, cy - 12 * s)], fill=(255, 255, 255, 255), width=3 * s)
    # Gold finial ball
    d.ellipse([sx - 5 * s, cy - 31 * s, sx + 5 * s, cy - 21 * s], fill=(255, 214, 96, 255))
    # Tiny snow/gold star inside flag
    fx, fy = sx + 13 * s, cy - 12 * s
    d.ellipse([fx - 4 * s, fy - 4 * s, fx + 4 * s, fy + 4 * s], fill=(255, 232, 140, 255))


def xmas_icon_mine(d, w, h, s):
    # Festive red & gold ornament bomb with frosty crown!
    cx, cy = w // 2, h // 2 + 2 * s
    r = 22 * s
    # Gold crown loop at top
    d.arc([cx - 6 * s, cy - r - 14 * s, cx + 6 * s, cy - r - 2 * s], start=0, end=360, fill=(255, 214, 96, 255), width=3 * s)
    d.rectangle([cx - 8 * s, cy - r - 6 * s, cx + 8 * s, cy - r + 2 * s], fill=(246, 196, 83, 255))
    # Subtle golden star spikes (skip straight-up 270° where the ornament crown sits)
    for ang in (0, 45, 90, 135, 180, 225, 315):
        rad = math.radians(ang)
        x1 = cx + math.cos(rad) * (r - 1 * s)
        y1 = cy + math.sin(rad) * (r - 1 * s)
        x2 = cx + math.cos(rad) * (r + 9 * s)
        y2 = cy + math.sin(rad) * (r + 9 * s)
        d.line([(x1, y1), (x2, y2)], fill=(255, 224, 130, 235), width=3 * s)
    # Bauble body
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(185, 28, 46, 255), outline=(255, 208, 102, 255), width=3 * s)
    # Decorative gold band
    d.line([(cx - r + 3 * s, cy), (cx + r - 3 * s, cy)], fill=(255, 214, 96, 235), width=4 * s)
    # Gloss highlight
    d.ellipse([cx - 12 * s, cy - 13 * s, cx - 3 * s, cy - 5 * s], fill=(255, 230, 235, 210))


def xmas_icon_false_flag(d, w, h, s):
    xmas_icon_flag(d, w, h, s)
    cx, cy = w // 2, h // 2
    d.line([(cx - 22 * s, cy - 22 * s), (cx + 22 * s, cy + 22 * s)], fill=(255, 70, 90, 255), width=5 * s)
    d.line([(cx - 22 * s, cy + 22 * s), (cx + 22 * s, cy - 22 * s)], fill=(255, 70, 90, 255), width=5 * s)


def _draw_santa_hat(d, cx, cy, s):
    # Cute red Santa hat sitting on top of the orb
    hat = [
        (cx - 24 * s, cy - 10 * s),
        (cx - 6 * s, cy - 42 * s),
        (cx + 26 * s, cy - 30 * s),
        (cx + 22 * s, cy - 10 * s)
    ]
    d.polygon(hat, fill=(217, 40, 56, 255), outline=(140, 18, 30, 255))
    # White fluffy brim
    d.rounded_rectangle([cx - 26 * s, cy - 18 * s, cx + 26 * s, cy - 6 * s], radius=6 * s, fill=(246, 252, 255, 255), outline=(180, 218, 238, 255), width=2 * s)
    # White pom-pom
    d.ellipse([cx + 20 * s, cy - 38 * s, cx + 34 * s, cy - 24 * s], fill=(255, 255, 255, 255), outline=(185, 222, 240, 255), width=2 * s)


def _xmas_face_base(d, w, h, s):
    cx, cy = w // 2, h // 2 + 8 * s
    r = 25 * s
    # Cozy snowy-cream orb with gold/frost outline
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(238, 249, 255, 255), outline=(120, 204, 238, 255), width=3 * s)
    # Rosy cheeks
    d.ellipse([cx - 17 * s, cy + 1 * s, cx - 9 * s, cy + 8 * s], fill=(255, 138, 152, 165))
    d.ellipse([cx + 9 * s, cy + 1 * s, cx + 17 * s, cy + 8 * s], fill=(255, 138, 152, 165))
    _draw_santa_hat(d, cx, cy, s)
    return cx, cy


def xmas_face_normal(d, w, h, s):
    cx, cy = _xmas_face_base(d, w, h, s)
    d.ellipse([cx - 10 * s, cy - 6 * s, cx - 4 * s, cy], fill=(18, 42, 54, 255))
    d.ellipse([cx + 4 * s, cy - 6 * s, cx + 10 * s, cy], fill=(18, 42, 54, 255))
    # Carrot nose dot!
    d.polygon([(cx, cy - 1 * s), (cx + 7 * s, cy + 2 * s), (cx, cy + 5 * s)], fill=(245, 130, 42, 255))
    d.arc([cx - 11 * s, cy + 1 * s, cx + 11 * s, cy + 15 * s], start=20, end=160, fill=(18, 42, 54, 255), width=3 * s)


def xmas_face_alert(d, w, h, s):
    cx, cy = _xmas_face_base(d, w, h, s)
    d.ellipse([cx - 11 * s, cy - 8 * s, cx - 3 * s, cy], fill=(18, 42, 54, 255))
    d.ellipse([cx + 3 * s, cy - 8 * s, cx + 11 * s, cy], fill=(18, 42, 54, 255))
    d.ellipse([cx - 5 * s, cy + 3 * s, cx + 5 * s, cy + 13 * s], fill=(217, 56, 72, 255))


def xmas_face_win(d, w, h, s):
    cx, cy = _xmas_face_base(d, w, h, s)
    # Festive gold-rimmed shades
    d.rounded_rectangle([cx - 18 * s, cy - 9 * s, cx - 2 * s, cy + 2 * s], radius=3 * s, fill=(18, 48, 60, 255), outline=(246, 196, 83, 255), width=2 * s)
    d.rounded_rectangle([cx + 2 * s, cy - 9 * s, cx + 18 * s, cy + 2 * s], radius=3 * s, fill=(18, 48, 60, 255), outline=(246, 196, 83, 255), width=2 * s)
    d.line([(cx - 2 * s, cy - 4 * s), (cx + 2 * s, cy - 4 * s)], fill=(246, 196, 83, 255), width=2 * s)
    d.arc([cx - 11 * s, cy + 1 * s, cx + 11 * s, cy + 16 * s], start=15, end=165, fill=(18, 42, 54, 255), width=3 * s)


def xmas_face_defeat(d, w, h, s):
    cx, cy = _xmas_face_base(d, w, h, s)
    for ex in (cx - 8 * s, cx + 8 * s):
        d.line([(ex - 4 * s, cy - 7 * s), (ex + 4 * s, cy + 1 * s)], fill=(217, 40, 56, 255), width=3 * s)
        d.line([(ex - 4 * s, cy + 1 * s), (ex + 4 * s, cy - 7 * s)], fill=(217, 40, 56, 255), width=3 * s)
    d.arc([cx - 10 * s, cy + 6 * s, cx + 10 * s, cy + 19 * s], start=200, end=340, fill=(217, 40, 56, 255), width=3 * s)


def xmas_panel_deck(d, w, h, s):
    rad = 16 * s
    d.rounded_rectangle([3 * s, 3 * s, w - 3 * s, h - 3 * s], radius=rad,
                        fill=(14, 34, 42, 246), outline=(148, 218, 244, 190), width=3 * s)
    # Frosted inner shimmer line on top
    d.line([(rad + 6 * s, 7 * s), (w - rad - 6 * s, 7 * s)], fill=(230, 248, 255, 190), width=2 * s)
    # Warm gold accent hairline below frost
    d.line([(rad + 14 * s, 11 * s), (w - rad - 14 * s, 11 * s)], fill=(246, 196, 83, 120), width=max(1, s))


def xmas_panel_modal(d, w, h, s):
    rad = 16 * s
    d.rounded_rectangle([3 * s, 3 * s, w - 3 * s, h - 3 * s], radius=rad,
                        fill=(12, 30, 40, 250), outline=(156, 224, 248, 210), width=3 * s)
    d.line([(rad + 6 * s, 6 * s), (w - rad - 6 * s, 6 * s)], fill=(235, 250, 255, 210), width=2 * s)


def xmas_panel_danger(d, w, h, s):
    rad = 16 * s
    d.rounded_rectangle([3 * s, 3 * s, w - 3 * s, h - 3 * s], radius=rad,
                        fill=(42, 14, 22, 248), outline=(255, 120, 134, 225), width=3 * s)
    d.line([(rad + 6 * s, 6 * s), (w - rad - 6 * s, 6 * s)], fill=(255, 214, 120, 210), width=2 * s)


def xmas_button_normal(d, w, h, s):
    rad = 10 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(22, 54, 62, 255), outline=(112, 184, 210, 210), width=2 * s)
    # Frosty top glint
    d.line([(rad + 2 * s, 5 * s), (w - rad - 2 * s, 5 * s)], fill=(215, 244, 255, 140), width=max(1, s))


def xmas_button_accent(d, w, h, s):
    rad = 10 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(217, 56, 72, 255), outline=(255, 214, 102, 255), width=2 * s)
    d.line([(rad + 2 * s, 5 * s), (w - rad - 2 * s, 5 * s)], fill=(255, 220, 220, 165), width=max(1, s))


def xmas_button_danger(d, w, h, s):
    rad = 10 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(190, 24, 46, 255), outline=(255, 165, 175, 255), width=2 * s)


def xmas_tab_active(d, w, h, s):
    rad = 8 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(28, 76, 86, 220), outline=(255, 214, 102, 255), width=2 * s)


def xmas_card_active(d, w, h, s):
    rad = 10 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(24, 68, 76, 255), outline=(255, 214, 102, 255), width=3 * s)


def xmas_slot_counter(d, w, h, s):
    rad = 10 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(6, 18, 24, 255), outline=(120, 200, 228, 175), width=2 * s)


def xmas_slot_inset(d, w, h, s):
    rad = 12 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(9, 23, 30, 255), outline=(104, 178, 204, 145), width=2 * s)


def xmas_slot_mini(d, w, h, s):
    rad = 8 * s
    d.rounded_rectangle([2 * s, 2 * s, w - 2 * s, h - 2 * s], radius=rad,
                        fill=(10, 26, 34, 255), outline=(120, 198, 226, 150), width=2 * s)


# ==============================================================================
# CHRISTMAS DECORATIONS & FROST / RIME OVERLAYS
# ==============================================================================

def _draw_crystal_branch(d, x, y, angle, length, width, alpha, depth, rng):
    if depth <= 0 or length < 8:
        return
    x2 = x + math.cos(angle) * length
    y2 = y + math.sin(angle) * length
    col = (224, 246, 255, int(alpha))
    d.line([(x, y), (x2, y2)], fill=col, width=max(1, int(width)))
    # Side fern-like frost needles
    steps = max(2, int(length // 18))
    for i in range(1, steps + 1):
        t = i / (steps + 0.5)
        px = x + (x2 - x) * t
        py = y + (y2 - y) * t
        sub_len = length * (0.42 - 0.18 * t) * rng.uniform(0.75, 1.15)
        for side in (-1, 1):
            sa = angle + side * rng.uniform(0.55, 0.92)
            _draw_crystal_branch(d, px, py, sa, sub_len, max(1, width * 0.65), alpha * 0.8, depth - 1, rng)


def build_frost_corner(w, h, s):
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    # Soft misty frost glow anchored at top-left (0, 0)
    glow = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    for i in range(12):
        r = (w * 0.85) * (1.0 - i / 13.0)
        alpha = int(14 + i * 2)
        gd.ellipse([-r * 0.45, -r * 0.45, r * 0.9, r * 0.9], fill=(200, 238, 255, alpha))
    glow = glow.filter(ImageFilter.GaussianBlur(radius=16 * s))
    img = Image.alpha_composite(img, glow)

    # Crystalline branching hoarfrost ferns
    crys = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    cd = ImageDraw.Draw(crys)
    rng = random.Random(2026)
    rays = [
        (0.08, 0.92),
        (0.28, 0.85),
        (0.52, 0.96),
        (0.78, 1.05),
        (1.06, 0.94),
        (1.28, 0.82),
        (1.48, 0.88),
    ]
    for ang, mult in rays:
        _draw_crystal_branch(cd, 4 * s, 4 * s, ang, w * 0.46 * mult, 3.2 * s, 195, 3, rng)
    # Extra sparkle dots
    for _ in range(55):
        px = rng.uniform(0, w * 0.72)
        py = rng.uniform(0, h * 0.72)
        if px + py < w * 0.78:
            rr = rng.uniform(1.0, 2.8) * s
            cd.ellipse([px - rr, py - rr, px + rr, py + rr], fill=(245, 252, 255, rng.randint(95, 220)))
    img = Image.alpha_composite(img, crys)
    return img


def build_frost_edge(w, h, s):
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    rng = random.Random(77)
    # Thin shimmering snow-rime strip along the top edge
    pts = [(0, 0), (w, 0)]
    steps = 40
    for i in range(steps, -1, -1):
        x = w * i / steps
        y = (10 + math.sin(i * 0.9) * 4 + rng.uniform(-2, 5)) * s
        pts.append((x, y))
    d.polygon(pts, fill=(216, 244, 255, 165))
    # Soft delicate icicles hanging down
    for i in range(28):
        ix = rng.uniform(10 * s, w - 10 * s)
        iw = rng.uniform(3, 9) * s
        ih = rng.uniform(10, 32) * s
        d.polygon([(ix - iw / 2, 4 * s), (ix + iw / 2, 4 * s), (ix, 4 * s + ih)],
                  fill=(210, 242, 255, rng.randint(120, 200)))
        d.line([(ix - iw * 0.15, 5 * s), (ix, 4 * s + ih * 0.85)], fill=(255, 255, 255, 165), width=max(1, s))
    return img


def build_snow_cap(w, h, s):
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # Smooth scalloped snowdrift resting along bottom edge of this sprite (sits right on top of the deck!)
    base_y = h - 4 * s
    puffs = [
        (0.06, 0.08, 22), (0.14, 0.07, 17), (0.24, 0.09, 25),
        (0.36, 0.08, 18), (0.48, 0.10, 28), (0.61, 0.08, 20),
        (0.73, 0.09, 26), (0.85, 0.08, 19), (0.94, 0.07, 22),
    ]
    # Subtle icy shadow beneath snow puffs
    for cx_f, rx_f, ry in puffs:
        cx, rx, ryy = cx_f * w, rx_f * w, ry * s
        d.ellipse([cx - rx, base_y - ryy * 1.15, cx + rx, base_y + 6 * s], fill=(176, 224, 245, 220))
    # Main crisp white snow puffs
    for cx_f, rx_f, ry in puffs:
        cx, rx, ryy = cx_f * w, rx_f * w, (ry - 2) * s
        d.ellipse([cx - rx, base_y - ryy * 1.25, cx + rx, base_y + 2 * s], fill=(246, 252, 255, 255))
    d.rectangle([16 * s, base_y - 10 * s, w - 16 * s, base_y + 1 * s], fill=(246, 252, 255, 255))
    return img


def build_garland_lights(w, h, s):
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    glow = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    d = ImageDraw.Draw(img)

    # Three graceful drooping pine garland swags across the width
    swags = 3
    swag_w = w / swags
    bulb_colors = [
        (255, 72, 88),   # Festive Red
        (255, 214, 92),  # Warm Gold
        (104, 228, 255), # Ice Cyan
        (74, 222, 128),  # Pine Emerald
    ]
    rng = random.Random(1225)
    bulb_idx = 0
    for si in range(swags):
        x0 = si * swag_w
        pts = []
        steps = 28
        for i in range(steps + 1):
            t = i / steps
            x = x0 + t * swag_w
            y = 10 * s + math.sin(t * math.pi) * (h * 0.42)
            pts.append((x, y))
        # Dark pine branch needles along the cord
        for x, y in pts:
            for _ in range(5):
                ang = rng.uniform(0.15, math.pi - 0.15)
                nl = rng.uniform(10, 18) * s
                nx = x + math.cos(ang) * nl
                ny = y + math.sin(ang) * nl * 0.65
                col = (24, 98, 62, 235) if rng.random() > 0.4 else (36, 126, 78, 235)
                d.line([(x, y), (nx, ny)], fill=col, width=3 * s)
        # Main golden wire
        d.line(pts, fill=(32, 68, 48, 255), width=4 * s)
        # Colorful glowing fairy lights
        for bi in (4, 9, 14, 19, 24):
            bx, by = pts[bi]
            by += 7 * s
            col = bulb_colors[bulb_idx % len(bulb_colors)]
            bulb_idx += 1
            gd.ellipse([bx - 16 * s, by - 16 * s, bx + 16 * s, by + 16 * s], fill=(col[0], col[1], col[2], 140))
            d.rectangle([bx - 2.5 * s, by - 9 * s, bx + 2.5 * s, by - 4 * s], fill=(180, 160, 100, 255))
            d.ellipse([bx - 5.5 * s, by - 5.5 * s, bx + 5.5 * s, by + 6.5 * s], fill=(col[0], col[1], col[2], 255))
            d.ellipse([bx - 2.2 * s, by - 3 * s, bx + 0.8 * s, by], fill=(255, 255, 255, 230))

    glow = glow.filter(ImageFilter.GaussianBlur(radius=6 * s))
    return Image.alpha_composite(glow, img)


def _draw_holly_leaf(d, cx, cy, angle, length, width, fill, vein):
    pts = []
    # Pointed scalloped holly leaf polygon
    for i in range(12):
        t = i / 12.0 * 2.0 * math.pi
        r_mod = 1.0 + 0.22 * math.cos(t * 6.0)
        lx = math.cos(t) * length * r_mod
        ly = math.sin(t) * width * r_mod
        rx = cx + lx * math.cos(angle) - ly * math.sin(angle)
        ry = cy + lx * math.sin(angle) + ly * math.cos(angle)
        pts.append((rx, ry))
    d.polygon(pts, fill=fill, outline=vein)
    ex = cx + math.cos(angle) * length * 0.85
    ey = cy + math.sin(angle) * length * 0.85
    d.line([(cx - math.cos(angle) * length * 0.6, cy - math.sin(angle) * length * 0.6), (ex, ey)], fill=vein, width=2)


def build_holly_corner(w, h, s):
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    cx, cy = w * 0.48, h * 0.48

    # Lush arched pine branch behind the holly cluster
    for deg in (-50, -30, -10, 10, 115, 135, 155, 175):
        rad = math.radians(deg)
        length = 56 * s if abs(deg) in (30, 135, 155) else 46 * s
        ex = cx + math.cos(rad) * length
        ey = cy + math.sin(rad) * length
        d.line([(cx, cy), (ex, ey)], fill=(20, 96, 58, 240), width=4 * s)
        for t in (0.35, 0.58, 0.8):
            bx = cx + math.cos(rad) * length * t
            by = cy + math.sin(rad) * length * t
            for side in (-1, 1):
                sa = rad + side * 0.65
                d.line([(bx, by), (bx + math.cos(sa) * 14 * s, by + math.sin(sa) * 14 * s)],
                       fill=(34, 128, 78, 230), width=2 * s)

    # Three rich holly leaves
    _draw_holly_leaf(d, cx - 22 * s, cy + 14 * s, math.radians(140), 36 * s, 17 * s, (22, 122, 68, 255), (12, 70, 40, 255))
    _draw_holly_leaf(d, cx + 26 * s, cy - 12 * s, math.radians(-22), 36 * s, 17 * s, (28, 138, 78, 255), (14, 78, 44, 255))
    _draw_holly_leaf(d, cx + 16 * s, cy + 20 * s, math.radians(48), 32 * s, 15 * s, (18, 104, 58, 255), (10, 62, 34, 255))

    # Mini golden bauble tucked on bottom-right
    d.ellipse([cx + 12 * s, cy + 6 * s, cx + 38 * s, cy + 32 * s], fill=(246, 196, 83, 255), outline=(180, 128, 28, 255), width=2 * s)
    d.ellipse([cx + 17 * s, cy + 11 * s, cx + 24 * s, cy + 18 * s], fill=(255, 245, 200, 220))

    # Bright cranberry red berries cluster
    berries = [(cx - 8 * s, cy - 2 * s, 11 * s), (cx + 8 * s, cy - 6 * s, 11 * s), (cx + 1 * s, cy + 10 * s, 11 * s)]
    for bx, by, br in berries:
        d.ellipse([bx - br, by - br, bx + br, by + br], fill=(217, 38, 56, 255), outline=(140, 16, 30, 255), width=2 * s)
        d.ellipse([bx - br * 0.45, by - br * 0.5, bx - br * 0.05, by - br * 0.1], fill=(255, 215, 220, 230))
    return img


def build_snowflake(w, h, s):
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    cx, cy = w / 2, h / 2
    r = w * 0.42
    col = (232, 248, 255, 255)
    for i in range(6):
        ang = math.radians(i * 60)
        x2 = cx + math.cos(ang) * r
        y2 = cy + math.sin(ang) * r
        d.line([(cx, cy), (x2, y2)], fill=col, width=max(2, int(2.6 * s)))
        for t in (0.45, 0.72):
            bx = cx + math.cos(ang) * r * t
            by = cy + math.sin(ang) * r * t
            bl = r * (0.34 if t < 0.6 else 0.22)
            for side in (-1, 1):
                sa = ang + side * 0.82
                d.line([(bx, by), (bx + math.cos(sa) * bl, by + math.sin(sa) * bl)], fill=col, width=max(1, int(2 * s)))
    d.ellipse([cx - 3.5 * s, cy - 3.5 * s, cx + 3.5 * s, cy + 3.5 * s], fill=col)
    return img


def build_frost_vignette(w, h, s):
    # Soft frosty crystalline border around the edges of the viewport
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    border = int(34 * s)
    for i in range(18):
        t = i / 18.0
        a = int((1.0 - t) * 42)
        inset = int(t * border)
        d.rectangle([inset, inset, w - 1 - inset, h - 1 - inset], outline=(196, 236, 255, a), width=max(2, int(3 * s)))
    return img.filter(ImageFilter.GaussianBlur(radius=8 * s))


def generate_all():
    print("Generating Classic theme sprites...")
    save_supersampled(classic_cell_closed, f'{CLASSIC_DIR}/cell_closed.png')
    save_supersampled(classic_cell_hover, f'{CLASSIC_DIR}/cell_hover.png')
    save_supersampled(classic_cell_pressed, f'{CLASSIC_DIR}/cell_pressed.png')
    save_supersampled(classic_cell_revealed, f'{CLASSIC_DIR}/cell_revealed.png')
    save_supersampled(classic_cell_exploded, f'{CLASSIC_DIR}/cell_exploded.png')
    save_supersampled(classic_icon_flag, f'{CLASSIC_DIR}/icon_flag.png')
    save_supersampled(classic_icon_mine, f'{CLASSIC_DIR}/icon_mine.png')
    save_supersampled(classic_icon_false_flag, f'{CLASSIC_DIR}/icon_false_flag.png')
    save_supersampled(classic_face_normal, f'{CLASSIC_DIR}/face_normal.png')
    save_supersampled(classic_face_alert, f'{CLASSIC_DIR}/face_alert.png')
    save_supersampled(classic_face_win, f'{CLASSIC_DIR}/face_win.png')
    save_supersampled(classic_face_defeat, f'{CLASSIC_DIR}/face_defeat.png')
    save_supersampled(classic_panel_deck, f'{CLASSIC_DIR}/panel_deck.png')
    save_supersampled(classic_panel_modal, f'{CLASSIC_DIR}/panel_modal.png')
    save_supersampled(classic_panel_danger, f'{CLASSIC_DIR}/panel_danger.png')
    save_supersampled(classic_button_normal, f'{CLASSIC_DIR}/button_normal.png')
    save_supersampled(classic_button_accent, f'{CLASSIC_DIR}/button_accent.png')
    save_supersampled(classic_button_danger, f'{CLASSIC_DIR}/button_danger.png')
    save_supersampled(classic_tab_active, f'{CLASSIC_DIR}/tab_active.png')
    save_supersampled(classic_card_active, f'{CLASSIC_DIR}/card_active.png')
    save_supersampled(classic_slot_counter, f'{CLASSIC_DIR}/slot_counter.png')
    save_supersampled(classic_slot_inset, f'{CLASSIC_DIR}/slot_inset.png')
    save_supersampled(classic_slot_mini, f'{CLASSIC_DIR}/slot_mini.png')

    print("Generating Merry Christmas theme sprites & frost overlays...")
    save_supersampled(xmas_cell_closed, f'{XMAS_DIR}/cell_closed.png')
    save_supersampled(xmas_cell_hover, f'{XMAS_DIR}/cell_hover.png')
    save_supersampled(xmas_cell_pressed, f'{XMAS_DIR}/cell_pressed.png')
    save_supersampled(xmas_cell_revealed, f'{XMAS_DIR}/cell_revealed.png')
    save_supersampled(xmas_cell_exploded, f'{XMAS_DIR}/cell_exploded.png')
    save_supersampled(xmas_icon_flag, f'{XMAS_DIR}/icon_flag.png')
    save_supersampled(xmas_icon_mine, f'{XMAS_DIR}/icon_mine.png')
    save_supersampled(xmas_icon_false_flag, f'{XMAS_DIR}/icon_false_flag.png')
    save_supersampled(xmas_face_normal, f'{XMAS_DIR}/face_normal.png')
    save_supersampled(xmas_face_alert, f'{XMAS_DIR}/face_alert.png')
    save_supersampled(xmas_face_win, f'{XMAS_DIR}/face_win.png')
    save_supersampled(xmas_face_defeat, f'{XMAS_DIR}/face_defeat.png')
    save_supersampled(xmas_panel_deck, f'{XMAS_DIR}/panel_deck.png')
    save_supersampled(xmas_panel_modal, f'{XMAS_DIR}/panel_modal.png')
    save_supersampled(xmas_panel_danger, f'{XMAS_DIR}/panel_danger.png')
    save_supersampled(xmas_button_normal, f'{XMAS_DIR}/button_normal.png')
    save_supersampled(xmas_button_accent, f'{XMAS_DIR}/button_accent.png')
    save_supersampled(xmas_button_danger, f'{XMAS_DIR}/button_danger.png')
    save_supersampled(xmas_tab_active, f'{XMAS_DIR}/tab_active.png')
    save_supersampled(xmas_card_active, f'{XMAS_DIR}/card_active.png')
    save_supersampled(xmas_slot_counter, f'{XMAS_DIR}/slot_counter.png')
    save_supersampled(xmas_slot_inset, f'{XMAS_DIR}/slot_inset.png')
    save_supersampled(xmas_slot_mini, f'{XMAS_DIR}/slot_mini.png')

    save_image_supersampled(build_frost_corner, f'{XMAS_DIR}/frost_corner.png', size=(256, 256), scale=2)
    save_image_supersampled(build_frost_edge, f'{XMAS_DIR}/frost_edge.png', size=(512, 64), scale=2)
    save_image_supersampled(build_snow_cap, f'{XMAS_DIR}/snow_cap.png', size=(512, 48), scale=2)
    save_image_supersampled(build_garland_lights, f'{XMAS_DIR}/garland_lights.png', size=(512, 96), scale=2)
    save_image_supersampled(build_holly_corner, f'{XMAS_DIR}/holly_corner.png', size=(160, 160), scale=2)
    save_image_supersampled(build_snowflake, f'{XMAS_DIR}/snowflake.png', size=(64, 64), scale=2)
    save_image_supersampled(build_frost_vignette, f'{XMAS_DIR}/frost_vignette.png', size=(512, 512), scale=1)

    print("All theme sprites successfully generated!")


if __name__ == '__main__':
    generate_all()
