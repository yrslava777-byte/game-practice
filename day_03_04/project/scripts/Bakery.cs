using Godot;
using System;
using System.Collections.Generic;

public partial class Bakery : Node2D
{
    private enum Stage { Welcome, Order, Knead, Shape, Bake, Decorate, CakeReview, Serve, Result, Summary }
    private sealed record Customer(string Name, string Product, int[] Toppings, string Fur)
    {
        public bool WantsCake => Toppings.Length > 0;
    }

    private static readonly Customer[] Orders =
    {
        new("Булочка", "Молочный хлеб", Array.Empty<int>(), "#f4b77a"),
        new("Моти", "Ягодный торт", new[] { 0, 1, 0 }, "#d7c6ec"),
        new("Корица", "Песочное печенье", Array.Empty<int>(), "#c88b79"),
        new("Персик", "Праздничный торт", new[] { 2, 0, 1 }, "#f6ca9e"),
        new("Зефир", "Облачный торт", new[] { 1, 2, 1 }, "#f6eafa")
    };

    private static readonly string[] ToppingNames = { "Ягода", "Крем", "Звезда" };
    private readonly List<int> _toppings = new();
    private readonly RandomNumberGenerator _random = new();
    private readonly List<(Vector2 Position, Vector2 Velocity, float Life, Color Color)> _sparkles = new();
    private Stage _stage;
    private static readonly string[] ShapeNames = { "Круг", "Квадрат", "Звёздочка" };
    private static readonly Vector2 MixingCenter = new(240, 165);
    private const float MixingGoal = 2f * Mathf.Tau;
    private const float OvenLeg = 1.8f;
    private const float OvenReadyAt = 0.55f;
    private int _order, _stars, _lastRating, _decorationMistakes, _mistakes, _happy, _shape;
    private float _activeTime, _compression, _doughVelocity, _squash, _reaction, _ovenTime;
    private float _mixAngle, _mixProgress;
    private int _mixChimes;
    private bool _mixing, _hasAngle, _paused, _muted, _burnt, _wrongCustomer;
    private AudioStreamPlayer _tap, _purr, _chime, _oven, _ding, _crackle, _wrong;
    private float OvenPosition => 1f - Mathf.Abs((_ovenTime / OvenLeg) % 2f - 1f);
    private bool OvenReady => OvenPosition >= OvenReadyAt;
    private Customer Current => Orders[_order];
    private bool LastToppingMatches => _toppings.Count > 0
        && _toppings[^1] == Current.Toppings[_toppings.Count - 1];
    private string DecorationFeedback => _decorationMistakes == 0
        ? "Торт украшен по рецепту"
        : $"Ошибок в украшении: {_decorationMistakes}";
    private string ServingPrompt => _wrongCustomer
        ? "Неверно! Это заказ другого кота"
        : "Выбери клиента, который заказал";

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        TextureFilter = TextureFilterEnum.Nearest;
        _tap = MakePlayer("tap", -12);
        _purr = MakePlayer("purr", -3);
        _oven = MakePlayer("oven", -10);
        _ding = MakePlayer("ding", -7);
        _crackle = MakePlayer("crackle", -12);
        _wrong = MakePlayer("wrong", -12);
        _chime = MakePlayer("chime", -14);
        if (OS.GetCmdlineUserArgs().AsSpan().Contains("--check"))
            CallDeferred(MethodName.RunChecks);
    }

    public override void _Process(double delta)
    {
        if (!_paused)
            Advance(Mathf.Min((float)delta, 0.05f));
        QueueRedraw();
    }

    private void Advance(float dt)
    {
        _activeTime += dt;
        if (_stage == Stage.Bake)
            _ovenTime += dt;
        // A damped spring moves back to the original shape after each push.
        _doughVelocity += (-42f * _compression - 7f * _doughVelocity) * dt;
        _compression = Mathf.Clamp(_compression + _doughVelocity * dt, -0.22f, 0.8f);
        _squash = Mathf.MoveToward(_squash, 0, dt * 2.8f);
        _reaction = Mathf.MoveToward(_reaction, 0, dt);
        for (int i = _sparkles.Count - 1; i >= 0; --i)
        {
            var spark = _sparkles[i];
            spark.Life -= dt;
            if (spark.Life <= 0)
                _sparkles.RemoveAt(i);
            else
            {
                spark.Position += spark.Velocity * dt;
                spark.Velocity += new Vector2(0, 70 * dt);
                _sparkles[i] = spark;
            }
        }
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is InputEventKey key && key.Pressed && !key.Echo)
        {
            switch (key.PhysicalKeycode == Key.None ? key.Keycode : key.PhysicalKeycode)
            {
                case Key.Escape: TogglePause(); break;
                case Key.M: ToggleSound(); break;
                case Key.Space: case Key.Enter: Act(); break;
                case Key.Key1: case Key.Kp1: ChooseOption(0); break;
                case Key.Key2: case Key.Kp2: ChooseOption(1); break;
                case Key.Key3: case Key.Kp3: ChooseOption(2); break;
            }
        }
        if (input is InputEventMouseMotion motion && !_paused && _mixing && _stage == Stage.Knead)
            MixAt(GetGlobalTransformWithCanvas().AffineInverse() * motion.Position);

        if (input is not InputEventMouseButton mouse || mouse.ButtonIndex != MouseButton.Left) return;
        if (!mouse.Pressed)
        {
            _mixing = _hasAngle = false;
            return;
        }

        Vector2 point = GetGlobalTransformWithCanvas().AffineInverse() * mouse.Position;
        if (SoundButton.HasPoint(point))
            ToggleSound();
        else if (PauseButton.HasPoint(point))
            TogglePause();
        else if (!_paused && _stage == Stage.Knead)
        {
            _mixing = true;
            _hasAngle = false;
            MixAt(point);
        }
        else if (!_paused && (_stage is Stage.Shape or Stage.Decorate or Stage.Serve))
        {
            for (int i = 0; i < 3; ++i)
            {
                if (!ToppingButton(i).HasPoint(point)) continue;
                ChooseOption(i);
                break;
            }
        }
        else if ((!_paused && _stage == Stage.CakeReview ? CakeReviewButton : ActionButton).HasPoint(point)) Act();
    }

    private void ToggleSound()
    {
        _muted = !_muted;
        foreach (var player in new[] { _tap, _purr, _chime, _oven, _ding, _crackle, _wrong })
            player.StreamPaused = _muted || _paused;
        if (!_muted && !_paused) Play(_tap);
    }

    private void TogglePause()
    {
        if (_stage is Stage.Welcome or Stage.Summary) return;
        _paused = !_paused;
        GetTree().Paused = _paused;
        _mixing = _hasAngle = false;
        foreach (var player in new[] { _tap, _purr, _chime, _oven, _ding, _crackle, _wrong })
            player.StreamPaused = _muted || _paused;
    }

    private void Act()
    {
        if (_paused) { TogglePause(); return; }
        switch (_stage)
        {
            case Stage.Welcome: case Stage.Summary: StartShift(); break;
            case Stage.Order: BeginKneading(); break;
            case Stage.Result: NextCustomer(); break;
            case Stage.Bake: FinishBaking(); break;
            case Stage.CakeReview: _stage = Stage.Serve; break;
        }
    }

    private void StartShift()
    {
        _order = _stars = _lastRating = _happy = 0;
        _stage = Stage.Order;
        Play(_chime);
    }

    private void BeginKneading()
    {
        _mistakes = _decorationMistakes = _mixChimes = 0;
        _compression = _doughVelocity = _mixProgress = _reaction = 0;
        _mixing = _hasAngle = _burnt = _wrongCustomer = false;
        _toppings.Clear();
        _stage = Stage.Knead;
    }

    private void MixAt(Vector2 point)
    {
        Vector2 offset = point - MixingCenter;
        if (offset.LengthSquared() < 10 * 10 || offset.LengthSquared() > 75 * 75)
        {
            _hasAngle = false;
            return;
        }
        float angle = offset.Angle();
        float step = Mathf.AngleDifference(_mixAngle, angle);
        _mixAngle = angle;
        if (!_hasAngle) { _hasAngle = true; return; }
        float distance = Mathf.Abs(step);
        if (distance < 0.002f || distance >= Mathf.Pi * 0.65f) return;
        _mixProgress = Mathf.Min(MixingGoal, _mixProgress + distance);
        _doughVelocity = Mathf.Min(3f, _doughVelocity + Mathf.Abs(step) * 2.8f);
        int chimes = Mathf.FloorToInt(_mixProgress / (Mathf.Tau / 2));
        if (chimes > _mixChimes)
        {
            _mixChimes = chimes;
            Play(_tap);
            _squash = 0.27f;
            Spark(MixingCenter, C("#ffe4bb"), 4);
        }
        if (_mixProgress >= MixingGoal)
        {
            _stage = Stage.Shape;
            _mixing = false;
            Play(_chime);
        }
    }

    private void BeginBaking(int shape)
    {
        _shape = shape;
        _ovenTime = _reaction = 0;
        _burnt = false;
        _stage = Stage.Bake;
        Play(_oven);
    }

    private void FinishBaking()
    {
        _burnt = !OvenReady;
        _reaction = 0;
        _oven.Stop();
        if (_burnt)
            Play(_crackle);
        else
        {
            Play(_ding);
            Spark(new Vector2(240, 160), C("#ffed9f"), 10);
        }
        _stage = Current.WantsCake ? Stage.Decorate : Stage.Serve;
    }

    private int CustomerAt(int slot) => (_order + slot - (_order * 2 + 1) % 3 + Orders.Length) % Orders.Length;

    private void ChooseOption(int index)
    {
        if (_paused) return;
        if (_stage == Stage.Shape) BeginBaking(index);
        else if (_stage == Stage.Serve)
        {
            if (CustomerAt(index) == _order)
            {
                _reaction = 0;
                ServeOrder();
            }
            else
            {
                _wrongCustomer = true;
                _mistakes++;
                Play(_wrong);
            }
        }
        else if (_stage == Stage.Decorate)
            ChooseTopping(index);
    }

    private void ChooseTopping(int topping)
    {
        if (_paused || _stage != Stage.Decorate) return;
        bool correct = topping == Current.Toppings[_toppings.Count];
        if (!correct)
        {
            _decorationMistakes++;
            _mistakes++;
        }
        _toppings.Add(topping);
        if (correct)
        {
            Play(_tap, 1.18f);
            Spark(new Vector2(212 + 31 * (_toppings.Count - 1), 165), C("#fff1ac"), 8);
        }
        else Play(_wrong);
        if (_toppings.Count == Current.Toppings.Length) _stage = Stage.CakeReview;
    }

    private void ServeOrder()
    {
        _lastRating = _burnt ? 1 : 3 - Math.Min(2, _mistakes);
        if (_lastRating >= 2) _happy++;
        _stars += _lastRating;
        _squash = 0.4f;
        Spark(new Vector2(372, 168), C("#ffed9f"), 16);
        Play(_chime);
        if (_lastRating >= 2) Play(_purr, 0.96f + _order * 0.035f);
        _stage = Stage.Result;
    }

    private void NextCustomer()
    {
        _order++;
        _stage = _order == Orders.Length ? Stage.Summary : Stage.Order;
    }

    private void Spark(Vector2 center, Color tint, int count)
    {
        for (int i = 0; i < count; ++i)
            _sparkles.Add((center, new Vector2(_random.RandfRange(-52, 52), _random.RandfRange(-78, -22)), 0.55f, tint));
    }

    private AudioStreamPlayer MakePlayer(string name, float volume)
    {
        var player = new AudioStreamPlayer { Stream = GD.Load<AudioStream>($"res://assets/{name}.wav"), VolumeDb = volume };
        AddChild(player);
        return player;
    }

    private void Play(AudioStreamPlayer player, float pitch = 1)
    {
        if (_muted) return;
        player.StreamPaused = false;
        player.PitchScale = pitch;
        player.Play();
    }

    private void RunChecks()
    {
        _muted = true;
        try
        {
            foreach (var player in new[] { _tap, _purr, _chime, _oven, _ding, _crackle, _wrong })
                Require(player.Stream != null && player.Stream.GetLength() > 0, "effect imported");
            Require(_purr.Stream.GetLength() > 2, "purr is clearly longer than the cue effects");
            CheckShift(false);
            CheckShift(true);
            Click(ActionButton.GetCenter());
            Require(_stage == Stage.Order && _order == 0 && _stars == 0 && _happy == 0,
                "new shift resets orders and score");
            TogglePause();
            Require(_paused && GetTree().Paused, "pause");
            Act();
            Require(!_paused && !GetTree().Paused, "resume");
            GD.Print("PASS: new shift and pause");
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.Message);
            GetTree().Quit(1);
        }
    }

    private void CheckShift(bool negative)
    {
        Click(ActionButton.GetCenter());
        Require(_stage == Stage.Order, "start");
        for (int order = 0; order < Orders.Length; order++)
        {
            Click(ActionButton.GetCenter());
            Click(MixingCenter);
            Require(_mixProgress == 0, "holding the center does not knead");
            for (int step = 0; step < 240 && _stage == Stage.Knead; step++)
            {
                Advance(1f / 60f);
                using var motion = new InputEventMouseMotion
                {
                    Position = MixingCenter + Vector2.FromAngle(step * 0.125f) * 31
                };
                _UnhandledInput(motion);
            }
            Require(_stage == Stage.Shape, "circles fill the dough meter");
            Click(ToppingButton(order % 3).GetCenter());
            Require(_stage == Stage.Bake, "selected cutter starts the oven");
            Advance(1.7f);
            float forward = OvenPosition;
            Advance(0.35f);
            Require(OvenPosition < forward, "oven needle travels back");
            Advance(negative ? 4.65f : 3.6f);
            Require(OvenReady != negative && !_burnt, "waiting across cycles does not burn");
            Click(ActionButton.GetCenter());
            Require(_burnt == negative, "pressing outside green burns");

            if (Current.WantsCake)
            {
                Require(_stage == Stage.Decorate && _toppings.Count == 0, "new cake starts empty");
                foreach (int topping in Current.Toppings)
                {
                    Click(ToppingButton(negative ? (topping + 1) % 3 : topping).GetCenter());
                    Require(LastToppingMatches != negative, "decoration shows correct feedback");
                }
                Require(_stage == Stage.CakeReview && !_wrongCustomer,
                    "after the third topping the screen is still about the cake");
                Require(DecorationFeedback == (negative ? "Ошибок в украшении: 3" : "Торт украшен по рецепту"),
                    "final cake feedback reports its own outcome");
                for (int slot = 0; slot < 3; slot++) Click(ToppingButton(slot).GetCenter());
                Require(_stage == Stage.CakeReview && !_wrongCustomer,
                    "another topping click cannot continue or choose a customer");
                Click(CakeReviewButton.GetCenter());
            }
            Require(_stage == Stage.Serve && ServingPrompt == "Выбери клиента, который заказал",
                "serving prompt starts only when serving");
            int correctSlot = (order * 2 + 1) % 3;
            if (negative)
            {
                Click(ToppingButton((correctSlot + 1) % 3).GetCenter());
                Require(_stage == Stage.Serve && _order == order && ServingPrompt.StartsWith("Неверно!"),
                    "wrong customer stays in serving and shows the right warning");
            }
            Click(ToppingButton(correctSlot).GetCenter());
            Require(_stage == Stage.Result && _lastRating == (negative ? 1 : 3),
                "correct customer receives order with expected rating");
            Click(ActionButton.GetCenter());
            Require(_order == order + 1, "customer queue advances");
        }
        Require(_stage == Stage.Summary && _stars == (negative ? 5 : 15) && _happy == (negative ? 0 : 5),
            "shift scores the five orders");
        GD.Print($"PASS: {(negative ? "negative" : "positive")} shift, {_stars}/15 stars, {_happy}/5 satisfied");
    }

    private void Click(Vector2 point)
    {
        using var click = new InputEventMouseButton
        {
            Position = point, ButtonIndex = MouseButton.Left, Pressed = true
        };
        _UnhandledInput(click);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
