using Godot;
using System;

public partial class Bakery
{
    private static readonly Color Ink = C("#50324c"), Pink = C("#fbc9db"), Cream = C("#fff1db");
    private static readonly Rect2 SoundButton = new(392, 15, 33, 22);
    private static readonly Rect2 PauseButton = new(431, 15, 33, 22);
    private static readonly Rect2 CakeReviewButton = new(155, 190, 170, 28);
    private static readonly Rect2 ActionButton = new(155, 252, 170, 30);
    private static Rect2 ToppingButton(int index) => new(108 + 90 * index, 252, 84, 30);

    private static Color C(string value) => new(value);
    private void Box(float x, float y, float w, float h, Color fill) =>
        DrawRect(new Rect2(Mathf.Round(x), Mathf.Round(y), w, h), fill);
    private void Text(string text, int x, int baseline, int size = 14, Color? color = null) =>
        DrawString(ThemeDB.FallbackFont, new Vector2(x, baseline), text, fontSize: size, modulate: color ?? Ink);
    private void Center(string text, int x, int baseline, int size = 14, Color? color = null)
    {
        float width = ThemeDB.FallbackFont.GetStringSize(text, fontSize: size).X;
        Text(text, Mathf.RoundToInt(x - width / 2), baseline, size, color);
    }

    private void Panel(Rect2 rect, Color fill)
    {
        Box(rect.Position.X, rect.Position.Y + 3, rect.Size.X, rect.Size.Y, C("#c984a3"));
        Box(rect.Position.X, rect.Position.Y, rect.Size.X, rect.Size.Y, Ink);
        Box(rect.Position.X + 2, rect.Position.Y + 2, rect.Size.X - 4, rect.Size.Y - 4, fill);
    }

    public override void _Draw()
    {
        Shop();
        if (_stage is Stage.Welcome or Stage.Summary)
            DrawCover();
        else
            DrawOrder();
        foreach (var spark in _sparkles)
            Box(spark.Position.X, spark.Position.Y, 3, 3, new Color(spark.Color, Mathf.Min(1, spark.Life * 4)));
        if (_paused) DrawPause();
    }

    private void Shop()
    {
        Box(0, 0, 480, 300, C("#fae2e8"));
        for (int x = 0; x < 480; x += 24) Box(x, 47, 10, 140, C("#f7d5e0"));
        Box(0, 186, 480, 114, C("#f2adc6"));
        for (int y = 188; y < 300; y += 14)
            for (int x = (y % 4) * 7 - 14; x < 480; x += 28)
                Box(x, y, 14, 14, C("#e99fbd"));
        Box(0, 0, 480, 46, C("#fff0e1"));
        Box(0, 43, 480, 3, C("#d69ab6"));
        Paw(18, 19, C("#be658b"));
        Text("КОШАЧЬЯ ПЕКАРНЯ", 39, 31, 16);
        if (_stage is not Stage.Welcome and not Stage.Summary)
            Text($"{_order + 1}/{Orders.Length}    {_stars} ★", 274, 30, 13);
        MiniButton(SoundButton, _muted ? "×" : "♫");
        MiniButton(PauseButton, "Ⅱ");
        Window(22, 75);
        Shelf(345, 76);
        Cat(83, 169, C("#ffd3a6"), true, _squash);
        Color customer = _stage is Stage.Welcome or Stage.Summary ? C("#d7c6ec") : C(Current.Fur);
        Cat(397, 172, customer, false, 0);
        if (_stage == Stage.Order && _lastRating > 0) Paw(411, 103, C("#d46992"));
        Counter();
    }

    private void Window(int x, int y)
    {
        Box(x, y, 100, 64, C("#c980a4"));
        Box(x + 4, y + 4, 92, 56, C("#e7e4f7"));
        Box(x + 4, y + 37, 92, 23, C("#c1d8ce"));
        Box(x + 44, y + 4, 5, 56, C("#cc8faf"));
        Box(x + 4, y + 29, 92, 4, C("#cc8faf"));
        Box(x + 71, y + 12, 12, 12, C("#ffe2a8"));
        for (int i = 0; i < 10; ++i)
        {
            Box(x + i * 10, y - 6, 10, 12, i % 2 == 0 ? C("#cd729d") : Cream);
            Box(x + i * 10 + 2, y + 6, 6, 3, i % 2 == 0 ? C("#cd729d") : Cream);
        }
    }

    private void Shelf(int x, int y)
    {
        for (int i = 0; i < 2; ++i)
        {
            int yy = y + i * 25;
            for (int j = 0; j < 3; ++j)
            {
                if (i == 0) Bread(x + 12 + j * 25, yy + 13, 0.42f, true);
                else
                {
                    Box(x + j * 24 + 6, yy + 1, 13, 11, C("#c78cb3"));
                    Box(x + j * 24 + 7, yy - 1, 11, 3, Cream);
                }
            }
            Box(x, yy + 13, 100, 4, C("#a35c82"));
            Box(x + 3, yy + 17, 94, 2, C("#c97ea0"));
        }
    }

    private void Counter()
    {
        Box(26, 180, 428, 15, C("#ffdce2"));
        Box(26, 193, 428, 5, Ink);
        Box(32, 198, 416, 35, C("#d482aa"));
        Box(35, 202, 410, 28, C("#f6afca"));
        for (int x = 45; x < 435; x += 20) Box(x, 204, 6, 24, C("#ec9ab9"));
        Box(26, 231, 428, 4, C("#b76d94"));
    }

    private void Cat(int x, int y, Color fur, bool baker, float motion)
    {
        int bob = Mathf.FloorToInt(_activeTime * (baker ? 4 : 3)) % 4 == 1 ? 2 : 0;
        y -= bob + Mathf.RoundToInt(motion * 12);
        Box(x - 25, y - 65, 50, 37, Ink);
        Box(x - 23, y - 63, 46, 34, fur);
        Box(x - 25, y - 76, 11, 12, Ink);
        Box(x + 14, y - 76, 11, 12, Ink);
        Box(x - 23, y - 73, 7, 12, fur);
        Box(x + 16, y - 73, 7, 12, fur);
        Box(x - 22, y - 72, 4, 6, C("#e89aab"));
        Box(x + 18, y - 72, 4, 6, C("#e89aab"));
        Box(x - 18, y - 34, 36, 44, Ink);
        Box(x - 16, y - 33, 32, 42, baker ? C("#fae7ec") : C("#bf93c5"));
        Box(x - 11, y - 21, 22, 18, baker ? C("#d58aac") : C("#e9beda"));
        Box(x - 23, y - 32, 9, 19, fur);
        Box(x + 14, y - 32, 9, 19, fur);
        float blinkOffset = baker ? 0f : 1.4f;
        int eyeHeight = (_activeTime + blinkOffset) % 3.8f < 0.15f ? 1 : 5;
        Box(x - 13, y - 51, 4, eyeHeight, Ink);
        Box(x + 9, y - 51, 4, eyeHeight, Ink);
        Box(x - 2, y - 45, 4, 2, Ink);
        Box(x - 5, y - 41, 10, 1, Ink);
        Box(x - 19, y - 45, 6, 2, C("#e89aab"));
        Box(x + 13, y - 45, 6, 2, C("#e89aab"));
        if (baker)
        {
            Box(x - 16, y - 77, 32, 9, Ink);
            Box(x - 20, y - 85, 40, 11, Ink);
            Box(x - 18, y - 83, 36, 8, Cream);
            Box(x - 14, y - 78, 28, 8, Cream);
            Box(x - 14, y - 71, 28, 2, C("#eb9eb8"));
        }
    }

    private void Paw(int x, int y, Color color)
    {
        Box(x + 4, y + 7, 12, 7, color);
        Box(x + 6, y + 5, 8, 10, color);
        Box(x + 1, y + 4, 4, 4, color);
        Box(x + 5, y, 4, 4, color);
        Box(x + 11, y, 4, 4, color);
        Box(x + 15, y + 4, 4, 4, color);
    }

    private void MiniButton(Rect2 rect, string title)
    {
        Panel(rect, C("#ffe0e8"));
        Center(title, (int)rect.GetCenter().X, (int)rect.Position.Y + 16, 13);
    }
    private void Button(Rect2 rect, string title, bool active = true)
    {
        Panel(rect, active ? C("#9d4e79") : C("#e1b4c9"));
        Center(title, (int)rect.GetCenter().X, (int)rect.Position.Y + 20, 13, active ? Cream : Ink);
    }

    private void DrawCover()
    {
        Panel(new Rect2(117, 62, 246, 145), Cream);
        Paw(231, 78, C("#cf75a0"));
        if (_stage == Stage.Welcome)
        {
            Center("Пушистая смена", 240, 117, 24);
            Center("Отработайте день в пекарне", 240, 142, 13);
            Center("Пробел, цифры 1-3 или мышь", 240, 164, 12);
            Center("Esc - пауза   M - звук", 240, 183, 12);
            Button(ActionButton, "Открыть пекарню");
        }
        else
        {
            Center("Смена завершена!", 240, 120, 23);
            Center($"Звёзды: {_stars}/15", 240, 146, 14);
            Center($"Довольны: {_happy}    Недовольны: {Orders.Length - _happy}", 240, 174, 13);
            Button(ActionButton, "Новая смена");
        }
    }

    private void DrawOrder()
    {
        Panel(new Rect2(121, 57, 238, 72), Cream);
        Center($"{Current.Name}: {Current.Product}", 240, 81, 15);
        switch (_stage)
        {
            case Stage.Order:
                Center(_lastRating == 0 ? "Клиент ждёт у стойки" : $"Прошлый заказ: {_lastRating}/3 звёзд", 240, 103, 12);
                Button(ActionButton, "Принять заказ");
                break;
            case Stage.Knead:
                Center("Веди мышью по кругу, удерживая кнопку", 240, 101, 11);
                Bar(170, 111, 140, _mixProgress / MixingGoal, C("#87b6a0"));
                MixGuide();
                Center("Замешивай по кругу", 240, 272, 13);
                break;
            case Stage.Shape:
                Center("Тесто готово! Выбери формочку", 240, 105, 12);
                for (int i = 0; i < 3; ++i)
                {
                    Pastry(150 + i * 90, 158, 0.62f, i, 0);
                    Button(ToppingButton(i), $"{i+1} {ShapeNames[i]}");
                }
                break;
            case Stage.Bake:
                Center(OvenReady ? "Зелёная зона! Доставай"
                    : "Дождись зелёной зоны", 240, 103, 12);
                Center($"{_ovenTime:0.0} с     {150 + Mathf.RoundToInt(OvenPosition * 70)} °C", 240, 120, 11);
                Oven();
                Button(ActionButton, "Достать (пробел)");
                break;
            case Stage.Decorate:
                int next = Current.Toppings[_toppings.Count];
                string instruction = $"Украшение {_toppings.Count + 1}/3: {next + 1} {ToppingNames[next]}";
                Center(instruction, 240, 103, 12);
                if (_toppings.Count > 0)
                    Center(LastToppingMatches ? "Верное украшение" : "Неверное украшение", 240, 222, 11,
                        LastToppingMatches ? C("#36715d") : C("#903c61"));
                for (int i = 0; i < Current.Toppings.Length; ++i)
                    Topping(Current.Toppings[i], 220 + i * 20, 115);
                Cake();
                for (int i = 0; i < 3; ++i) Button(ToppingButton(i), $"{i+1} {ToppingNames[i]}");
                break;
            case Stage.CakeReview:
                Center(DecorationFeedback, 240, 103, 13,
                    _decorationMistakes == 0 ? C("#36715d") : C("#903c61"));
                Cake();
                Center(LastToppingMatches ? "Последнее украшение верное" : "Последнее украшение неверное",
                    240, 241, 11, LastToppingMatches ? C("#36715d") : C("#903c61"));
                Button(CakeReviewButton, "Перейти к выдаче");
                break;
            case Stage.Serve:
                Center(ServingPrompt, 240, 104, 12,
                    _wrongCustomer ? C("#903c61") : null);
                if (_burnt) Center("Выпечка подгорела", 240, 120, 11, C("#903c61"));
                if (Current.WantsCake) Cake();
                else Pastry(240, 159, 1, _shape, _burnt ? 2 : 1);
                for (int i = 0; i < 3; ++i) Button(ToppingButton(i), $"{i+1} {Orders[CustomerAt(i)].Name}");
                break;
            case Stage.Result:
                Center($"Верно! Заказ получил кот {Current.Name}", 240, 103, 12, C("#36715d"));
                Center(_lastRating >= 2 ? "Клиент доволен" : "Клиент недоволен", 240, 148, 14);
                Center(new string('★', _lastRating) + new string('☆', 3 - _lastRating), 240, 172, 20, C("#91506f"));
                Button(ActionButton, _order + 1 == Orders.Length ? "Итоги смены" : "Следующий клиент");
                break;
        }
    }

    private void Bar(int x, int y, int width, float progress, Color color)
    {
        Box(x, y, width, 8, Ink);
        Box(x + 2, y + 2, width - 4, 4, Cream);
        Box(x + 2, y + 2, Mathf.Round((width - 4) * progress), 4, color);
    }

    private void MixGuide()
    {
        for (int i = 0; i < 28; i++)
        {
            Vector2 point = MixingCenter + Vector2.FromAngle(i * Mathf.Tau / 28) * 32;
            Box(point.X - 2, point.Y - 2, 4, 4, C("#bd6c97"));
        }
        Bread(240, 178, 0.69f, false);
        if (_mixing && _hasAngle)
        {
            Vector2 point = MixingCenter + Vector2.FromAngle(_mixAngle) * 32;
            Box(point.X - 3, point.Y - 3, 6, 6, Ink);
        }
    }

    private void Oven()
    {
        Box(194, 138, 92, 48, Ink);
        Box(197, 141, 86, 42, C("#d88cab"));
        Box(203, 150, 74, 26, Ink);
        Box(206, 153, 68, 20, OvenReady ? C("#f4ab69") : C("#a96262"));
        Pastry(240, 163, 0.40f, _shape, OvenReady ? 1 : 0);
        Box(185, 204, 110, 9, Ink);
        Box(187, 206, 106, 5, C("#f9e3eb"));
        float greenStart = 187 + Mathf.Round(103 * OvenReadyAt);
        Box(greenStart, 206, 293 - greenStart, 5, C("#89bb99"));
        Box(187 + 103 * OvenPosition, 201, 3, 15, Ink);
    }

    private void Pastry(float x, float y, float scale, int shape, int doneness)
    {
        Color crust = doneness == 2 ? C("#29232e") : doneness == 1 ? C("#b8754e") : C("#d59d77");
        Color top = doneness == 2 ? C("#443543") : doneness == 1 ? C("#ffc47d") : C("#ffe4b2");
        for (int row = -8; row <= 8; row++)
        {
            int height = Math.Abs(row);
            int halfWidth = shape switch
            {
                0 => Mathf.FloorToInt(Mathf.Sqrt(81 - row * row)),
                1 => height == 8 ? 7 : 8,
                _ => row switch
                {
                    -8 => 1, -7 or -6 => 2, -5 or -4 => 3,
                    -3 or -2 => 9, -1 => 8, 0 => 6, 1 or 2 => 5, _ => 6
                }
            };
            float px = 3 * scale;
            if (shape == 2 && row >= 3)
            {
                int gap = row - 2;
                Box(x - halfWidth * px, y + row * px, (halfWidth - gap + 1) * px, px, crust);
                Box(x + gap * px, y + row * px, (halfWidth - gap + 1) * px, px, crust);
                continue;
            }
            Box(x - halfWidth * px, y + row * px, (2 * halfWidth + 1) * px, px + 1, crust);
            if (halfWidth >= 3 && height < 7)
                Box(x - (halfWidth - 1) * px, y + row * px, (2 * halfWidth - 1) * px, px + 1, top);
        }
        Box(x - 6 * scale, y - 5 * scale, 4 * scale, 4 * scale, crust);
        Box(x + 3 * scale, y + 3 * scale, 4 * scale, 4 * scale, crust);
    }

    private void Bread(float x, float y, float scale, bool baked)
    {
        float deform = baked ? 0 : _compression;
        float width = (68 + deform * 37) * scale, height = (31 - deform * 16) * scale;
        Box(x - width / 2 - 2, y - height, width + 4, height, Ink);
        Box(x - width / 2 + 5, y - height - 4 * scale, width - 10, height, Ink);
        Box(x - width / 2, y - height + 1, width, height - 3, baked ? C("#c47d54") : C("#efb583"));
        Box(x - width / 2 + 7, y - height - 2 * scale, width - 14, height * 0.68f, baked ? C("#e6a76c") : C("#ffe4b2"));
        for (int i = -1; i <= 1; ++i)
            Box(x + i * 14 * scale - 2, y - height + 3 * scale, 4 * scale, 9 * scale, baked ? C("#ffe2a1") : C("#facc99"));
    }

    private void Cake()
    {
        Box(195, 176, 90, 8, C("#ad83b3"));
        Pastry(240, 161, 0.8f, _shape, _burnt ? 2 : 1);
        if (!_burnt) Box(222, 153, 36, 7, C("#f1a0bd"));
        for (int i = 0; i < _toppings.Count; ++i) Topping(_toppings[i], 212 + i * 28, 150);
    }

    private void Topping(int index, int x, int y)
    {
        if (index == 0)
        {
            Box(x - 4, y - 3, 8, 7, C("#c34f82"));
            Box(x - 2, y - 4, 4, 2, C("#639780"));
            Box(x - 2, y - 1, 2, 2, C("#ffb5ce"));
        }
        else if (index == 1)
        {
            Box(x - 4, y, 8, 4, C("#fbba9c"));
            Box(x - 3, y - 2, 6, 4, C("#fff0cc"));
            Box(x - 1, y - 4, 3, 4, C("#ffd4ad"));
        }
        else
        {
            Box(x - 1, y - 5, 3, 10, C("#dfa153"));
            Box(x - 4, y - 2, 9, 4, C("#f8c46e"));
        }
    }

    private void DrawPause()
    {
        Box(0, 46, 480, 254, new Color(Ink, 0.52f));
        Panel(new Rect2(119, 104, 242, 84), Cream);
        Center("Пауза", 240, 144, 24);
        Center("Пекари отдыхают", 240, 169, 13);
        Button(ActionButton, "Продолжить");
    }
}
