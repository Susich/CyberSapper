import os
import math
from PIL import Image, ImageDraw, ImageFilter

GLASS_DIR = 'Assets/Sprites/Themes/LiquidGlass'
os.makedirs(GLASS_DIR, exist_ok=True)


def save_supersampled(draw_fn, filepath, size=(128, 128), scale=2):
    hr = (size[0] * scale, size[1] * scale)
    img = Image.new('RGBA', hr, (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    draw_fn(d, hr[0], hr[1], scale)
    out = img.resize(size, Image.Resampling.LANCZOS)
    out.save(filepath)


def build_glass_rect(w, h, s, radius, fill_top, fill_bot, rim_top, rim_bot, border_w=2):
    """Draws a refined frosted glass rounded rectangle with vertical tone shift and specular rim."""
    img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    # Мягкая вертикальная заливка градиентом внутри скруглённого прямоугольника
    grad = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    gd = ImageDraw.Draw(grad)
    for y in range(h):
        t = y / max(1, h - 1)
        r = int(fill_top[0] + (fill_bot[0] - fill_top[0]) * t)
        g = int(fill_top[1] + (fill_bot[1] - fill_top[1]) * t)
        b = int(fill_top[2] + (fill_bot[2] - fill_top[2]) * t)
        a = int(fill_top[3] + (fill_bot[3] - fill_top[3]) * t)
        gd.line([(0, y), (w, y)], fill=(r, g, b, a))

    mask = Image.new('L', (w, h), 0)
    md = ImageDraw.Draw(mask)
    inset = 2 * s
    md.rounded_rectangle([inset, inset, w - inset - 1, h - inset - 1], radius=radius, fill=255)
    img.paste(grad, (0, 0), mask)

    # Тихая внешняя тонкая кромка (темнее снизу, ярче спекуляр сверху)
    rim_img = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    rd = ImageDraw.Draw(rim_img)
    rd.rounded_rectangle([inset, inset, w - inset - 1, h - inset - 1], radius=radius, outline=rim_bot, width=border_w)
    # Спекулярная светлая полоса по верхнему краю
    top_grad = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    tgd = ImageDraw.Draw(top_grad)
    tgd.rounded_rectangle([inset, inset, w - inset - 1, h - inset - 1], radius=radius, outline=rim_top, width=border_w)
    top_mask = Image.new('L', (w, h), 0)
    tmd = ImageDraw.Draw(top_mask)
    for y in range(int(h * 0.52)):
        t = y / max(1, int(h * 0.52))
        a = int(255 * (1.0 - t * t))
        tmd.line([(0, y), (w, y)], fill=a)
    top_grad.putalpha(Image.composite(top_grad.split()[3], Image.new('L', (w, h), 0), top_mask))

    img = Image.alpha_composite(img, rim_img)
    img = Image.alpha_composite(img, top_grad)
    return img


def save_glass(build_fn, filepath, size=(128, 128), scale=2):
    hr = (size[0] * scale, size[1] * scale)
    img = build_fn(hr[0], hr[1], scale)
    out = img.resize(size, Image.Resampling.LANCZOS)
    out.save(filepath)


# ==============================================================================
# Спокойные дневные архитектурные обои (без неона и розово-фиолетовых пятен!)
# ==============================================================================
def build_wallpaper(w, h):
    img = Image.new('RGBA', (w, h), (226, 234, 244, 255))
    d = ImageDraw.Draw(img)

    # Мягкий прохладный дневной градиент (серебристое небо -> дымка -> бледный сине-серый)
    top_col = (212, 224, 239)
    mid_col = (232, 238, 246)
    bot_col = (206, 219, 235)
    for y in range(h):
        t = y / max(1, h - 1)
        if t < 0.55:
            u = t / 0.55
            c = tuple(int(top_col[i] + (mid_col[i] - top_col[i]) * u) for i in range(3))
        else:
            u = (t - 0.55) / 0.45
            c = tuple(int(mid_col[i] + (bot_col[i] - mid_col[i]) * u) for i in range(3))
        d.line([(0, y), (w, y)], fill=(c[0], c[1], c[2], 255))

    # Очень мягкие широкие естественные световые пятна (как свет из матового окна, без светящихся клякс)
    light = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    ld = ImageDraw.Draw(light)
    ld.ellipse([-w * 0.15, -h * 0.25, w * 0.65, h * 0.75], fill=(248, 251, 255, 130))
    ld.ellipse([w * 0.45, h * 0.22, w * 1.18, h * 1.15], fill=(176, 200, 228, 95))
    ld.ellipse([w * 0.20, h * 0.58, w * 0.80, h * 1.25], fill=(190, 209, 226, 75))
    # Едва заметный голубой горизонт справа (сдержанное дневное настроение Apple)
    ld.ellipse([w * 0.68, -h * 0.20, w * 1.25, h * 0.58], fill=(168, 198, 232, 85))
    light = light.filter(ImageFilter.GaussianBlur(radius=90))

    return Image.alpha_composite(img, light).convert('RGB')


# ==============================================================================
# Панели и элементы управления (матовое полупрозрачное стекло и чёткая спекулярная кромка)
# ==============================================================================
def glass_panel_deck(w, h, s):
    return build_glass_rect(
        w, h, s, radius=20 * s,
        fill_top=(255, 255, 255, 178),
        fill_bot=(242, 246, 252, 152),
        rim_top=(255, 255, 255, 245),
        rim_bot=(100, 116, 139, 70),
        border_w=2 * s
    )


def glass_panel_modal(w, h, s):
    return build_glass_rect(
        w, h, s, radius=20 * s,
        fill_top=(255, 255, 255, 214),
        fill_bot=(244, 247, 252, 198),
        rim_top=(255, 255, 255, 255),
        rim_bot=(71, 85, 105, 62),
        border_w=2 * s
    )


def glass_panel_danger(w, h, s):
    return build_glass_rect(
        w, h, s, radius=20 * s,
        fill_top=(255, 248, 248, 222),
        fill_bot=(254, 236, 236, 206),
        rim_top=(255, 255, 255, 245),
        rim_bot=(220, 38, 38, 95),
        border_w=2 * s
    )


def glass_button_normal(w, h, s):
    return build_glass_rect(
        w, h, s, radius=12 * s,
        fill_top=(255, 255, 255, 212),
        fill_bot=(238, 243, 249, 186),
        rim_top=(255, 255, 255, 255),
        rim_bot=(15, 23, 42, 46),
        border_w=2 * s
    )


def glass_button_accent(w, h, s):
    return build_glass_rect(
        w, h, s, radius=12 * s,
        fill_top=(22, 136, 255, 248),
        fill_bot=(0, 112, 240, 248),
        rim_top=(255, 255, 255, 165),
        rim_bot=(0, 74, 173, 145),
        border_w=2 * s
    )


def glass_button_danger(w, h, s):
    return build_glass_rect(
        w, h, s, radius=12 * s,
        fill_top=(255, 75, 64, 245),
        fill_bot=(220, 38, 38, 245),
        rim_top=(255, 255, 255, 140),
        rim_bot=(153, 27, 27, 145),
        border_w=2 * s
    )


def glass_tab_active(w, h, s):
    return build_glass_rect(
        w, h, s, radius=12 * s,
        fill_top=(255, 255, 255, 240),
        fill_bot=(246, 249, 253, 224),
        rim_top=(255, 255, 255, 255),
        rim_bot=(15, 23, 42, 38),
        border_w=2 * s
    )


def glass_card_active(w, h, s):
    return build_glass_rect(
        w, h, s, radius=12 * s,
        fill_top=(240, 248, 255, 238),
        fill_bot=(226, 240, 255, 222),
        rim_top=(0, 122, 255, 220),
        rim_bot=(0, 122, 255, 175),
        border_w=3 * s
    )


def glass_slot_counter(w, h, s):
    return build_glass_rect(
        w, h, s, radius=14 * s,
        fill_top=(255, 255, 255, 200),
        fill_bot=(236, 242, 250, 176),
        rim_top=(255, 255, 255, 245),
        rim_bot=(15, 23, 42, 42),
        border_w=2 * s
    )


def glass_slot_inset(w, h, s):
    return build_glass_rect(
        w, h, s, radius=14 * s,
        fill_top=(208, 218, 232, 92),
        fill_bot=(220, 229, 240, 74),
        rim_top=(15, 23, 42, 28),
        rim_bot=(255, 255, 255, 180),
        border_w=2 * s
    )


def glass_slot_mini(w, h, s):
    return build_glass_rect(
        w, h, s, radius=12 * s,
        fill_top=(255, 255, 255, 175),
        fill_bot=(238, 243, 250, 148),
        rim_top=(255, 255, 255, 235),
        rim_bot=(15, 23, 42, 34),
        border_w=2 * s
    )


# ==============================================================================
# Тактильные стеклянные клетки поля (чистые, без лишних деталей и точек в центре)
# ==============================================================================
def glass_cell_closed(w, h, s):
    return build_glass_rect(
        w, h, s, radius=10 * s,
        fill_top=(255, 255, 255, 228),
        fill_bot=(238, 243, 250, 198),
        rim_top=(255, 255, 255, 255),
        rim_bot=(100, 116, 139, 76),
        border_w=2 * s
    )


def glass_cell_hover(w, h, s):
    return build_glass_rect(
        w, h, s, radius=10 * s,
        fill_top=(255, 255, 255, 250),
        fill_bot=(238, 246, 255, 235),
        rim_top=(0, 122, 255, 210),
        rim_bot=(0, 122, 255, 145),
        border_w=3 * s
    )


def glass_cell_pressed(w, h, s):
    return build_glass_rect(
        w, h, s, radius=10 * s,
        fill_top=(212, 222, 236, 192),
        fill_bot=(226, 234, 244, 176),
        rim_top=(71, 85, 105, 58),
        rim_bot=(255, 255, 255, 165),
        border_w=2 * s
    )


def glass_cell_revealed(w, h, s):
    return build_glass_rect(
        w, h, s, radius=10 * s,
        fill_top=(216, 224, 236, 102),
        fill_bot=(224, 231, 242, 82),
        rim_top=(15, 23, 42, 22),
        rim_bot=(255, 255, 255, 118),
        border_w=max(1, s)
    )


def glass_cell_exploded(w, h, s):
    return build_glass_rect(
        w, h, s, radius=10 * s,
        fill_top=(255, 92, 82, 235),
        fill_bot=(225, 36, 28, 235),
        rim_top=(255, 220, 216, 210),
        rim_bot=(153, 27, 27, 175),
        border_w=3 * s
    )


# ==============================================================================
# Аккуратные аппаратные иконки и минималистичный стеклянный смайлик
# ==============================================================================
def glass_icon_flag(d, w, h, s):
    cx, cy = w // 2, h // 2
    sx = cx - 10 * s
    d.rounded_rectangle([sx - 9 * s, cy + 20 * s, sx + 13 * s, cy + 26 * s], radius=3 * s, fill=(71, 85, 105, 255))
    d.line([(sx, cy - 26 * s), (sx, cy + 22 * s)], fill=(44, 44, 46, 255), width=4 * s)
    d.ellipse([sx - 3.5 * s, cy - 30 * s, sx + 3.5 * s, cy - 23 * s], fill=(71, 85, 105, 255))
    # Чистый скруглённый кораллово-красный флажок в стиле Apple
    d.polygon([
        (sx + 2 * s, cy - 25 * s),
        (sx + 34 * s, cy - 12 * s),
        (sx + 2 * s, cy + 2 * s)
    ], fill=(255, 59, 48, 255))


def glass_icon_mine(d, w, h, s):
    cx, cy = w // 2, h // 2
    r = 19 * s
    for ang in range(0, 360, 45):
        rad = math.radians(ang)
        x2 = cx + math.cos(rad) * 28 * s
        y2 = cy + math.sin(rad) * 28 * s
        d.line([(cx, cy), (x2, y2)], fill=(44, 44, 46, 255), width=5 * s)
        d.ellipse([x2 - 2.5 * s, y2 - 2.5 * s, x2 + 2.5 * s, y2 + 2.5 * s], fill=(71, 85, 105, 255))
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(28, 28, 30, 255))
    # Точёный серебристый спекулярный блик
    d.ellipse([cx - 9 * s, cy - 10 * s, cx - 2 * s, cy - 3 * s], fill=(235, 242, 250, 235))


def glass_icon_false_flag(d, w, h, s):
    glass_icon_flag(d, w, h, s)
    cx, cy = w // 2, h // 2
    d.line([(cx - 22 * s, cy - 22 * s), (cx + 22 * s, cy + 22 * s)], fill=(215, 0, 21, 255), width=5 * s)
    d.line([(cx - 22 * s, cy + 22 * s), (cx + 22 * s, cy - 22 * s)], fill=(215, 0, 21, 255), width=5 * s)


def _glass_face_base(d, w, h, s):
    cx, cy = w // 2, h // 2
    r = 28 * s
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(255, 255, 255, 238), outline=(100, 116, 139, 130), width=3 * s)
    # Мягкий спекулярный серп сверху внутри сферы
    d.arc([cx - r + 5 * s, cy - r + 5 * s, cx + r - 5 * s, cy + r - 5 * s], start=210, end=330, fill=(255, 255, 255, 255), width=3 * s)
    return cx, cy


def glass_face_normal(d, w, h, s):
    cx, cy = _glass_face_base(d, w, h, s)
    d.ellipse([cx - 11 * s, cy - 9 * s, cx - 5 * s, cy - 3 * s], fill=(28, 28, 30, 255))
    d.ellipse([cx + 5 * s, cy - 9 * s, cx + 11 * s, cy - 3 * s], fill=(28, 28, 30, 255))
    d.arc([cx - 12 * s, cy - 3 * s, cx + 12 * s, cy + 14 * s], start=20, end=160, fill=(28, 28, 30, 255), width=3 * s)


def glass_face_alert(d, w, h, s):
    cx, cy = _glass_face_base(d, w, h, s)
    d.ellipse([cx - 12 * s, cy - 11 * s, cx - 4 * s, cy - 3 * s], fill=(28, 28, 30, 255))
    d.ellipse([cx + 4 * s, cy - 11 * s, cx + 12 * s, cy - 3 * s], fill=(28, 28, 30, 255))
    d.ellipse([cx - 5 * s, cy + 3 * s, cx + 5 * s, cy + 13 * s], outline=(0, 122, 255, 255), width=3 * s)


def glass_face_win(d, w, h, s):
    cx, cy = _glass_face_base(d, w, h, s)
    d.rounded_rectangle([cx - 19 * s, cy - 10 * s, cx - 2 * s, cy + 2 * s], radius=4 * s, fill=(28, 28, 30, 255))
    d.rounded_rectangle([cx + 2 * s, cy - 10 * s, cx + 19 * s, cy + 2 * s], radius=4 * s, fill=(28, 28, 30, 255))
    d.line([(cx - 2 * s, cy - 5 * s), (cx + 2 * s, cy - 5 * s)], fill=(28, 28, 30, 255), width=3 * s)
    d.arc([cx - 12 * s, cy - 1 * s, cx + 12 * s, cy + 15 * s], start=20, end=160, fill=(0, 122, 255, 255), width=3 * s)


def glass_face_defeat(d, w, h, s):
    cx, cy = _glass_face_base(d, w, h, s)
    for ex in (cx - 9 * s, cx + 9 * s):
        d.line([(ex - 4 * s, cy - 9 * s), (ex + 4 * s, cy - 1 * s)], fill=(255, 59, 48, 255), width=3 * s)
        d.line([(ex - 4 * s, cy - 1 * s), (ex + 4 * s, cy - 9 * s)], fill=(255, 59, 48, 255), width=3 * s)
    d.arc([cx - 12 * s, cy + 6 * s, cx + 12 * s, cy + 22 * s], start=200, end=340, fill=(255, 59, 48, 255), width=3 * s)


def main():
    print("Generating Apple Liquid Glass theme sprites...")
    build_wallpaper(960, 540).save(f'{GLASS_DIR}/bg_wallpaper.png')

    save_glass(glass_panel_deck, f'{GLASS_DIR}/panel_deck.png')
    save_glass(glass_panel_modal, f'{GLASS_DIR}/panel_modal.png')
    save_glass(glass_panel_danger, f'{GLASS_DIR}/panel_danger.png')
    save_glass(glass_button_normal, f'{GLASS_DIR}/button_normal.png')
    save_glass(glass_button_accent, f'{GLASS_DIR}/button_accent.png')
    save_glass(glass_button_danger, f'{GLASS_DIR}/button_danger.png')
    save_glass(glass_tab_active, f'{GLASS_DIR}/tab_active.png')
    save_glass(glass_card_active, f'{GLASS_DIR}/card_active.png')
    save_glass(glass_slot_counter, f'{GLASS_DIR}/slot_counter.png')
    save_glass(glass_slot_inset, f'{GLASS_DIR}/slot_inset.png')
    save_glass(glass_slot_mini, f'{GLASS_DIR}/slot_mini.png')

    save_glass(glass_cell_closed, f'{GLASS_DIR}/cell_closed.png')
    save_glass(glass_cell_hover, f'{GLASS_DIR}/cell_hover.png')
    save_glass(glass_cell_pressed, f'{GLASS_DIR}/cell_pressed.png')
    save_glass(glass_cell_revealed, f'{GLASS_DIR}/cell_revealed.png')
    save_glass(glass_cell_exploded, f'{GLASS_DIR}/cell_exploded.png')

    save_supersampled(glass_icon_flag, f'{GLASS_DIR}/icon_flag.png')
    save_supersampled(glass_icon_mine, f'{GLASS_DIR}/icon_mine.png')
    save_supersampled(glass_icon_false_flag, f'{GLASS_DIR}/icon_false_flag.png')
    save_supersampled(glass_face_normal, f'{GLASS_DIR}/face_normal.png')
    save_supersampled(glass_face_alert, f'{GLASS_DIR}/face_alert.png')
    save_supersampled(glass_face_win, f'{GLASS_DIR}/face_win.png')
    save_supersampled(glass_face_defeat, f'{GLASS_DIR}/face_defeat.png')
    print("Liquid Glass sprites successfully generated!")


if __name__ == '__main__':
    main()
