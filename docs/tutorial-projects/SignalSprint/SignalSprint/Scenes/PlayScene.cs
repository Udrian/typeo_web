using SignalSprint.Gameplay;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.Sound;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;
using TypeOBasic2d.Typedeaf.Basic2d.Entities.Drawables.Primitives;
using SoundContent = TypeOEngine.Typedeaf.Sound.Contents.Sound;

namespace SignalSprint.Scenes
{
    partial class PlayScene : Scene
    {
        [TypeOInject] public KeyboardInputService Keyboard { get; set; }
        [TypeOInject] private Context RuntimeContext { get; set; }
        private readonly Random Random = new Random();
        private readonly List<DrawableCircle> Drones = new List<DrawableCircle>();
        private DrawableCircle Player;
        private PulseSignal Signal;
        private DrawableFont Status;
        private double Invulnerable;
        private double SignalCollectedTime;

        protected virtual void InternalInitialize()
        {
            ClearColor = new Color(255, 10, 18, 35);
            var sounds = RuntimeContext.GetOrCreateInjection<SoundManager>(this);
            var win = sounds.Create<Sound>();
            win.Content = ContentLoader.LoadContent<SoundContent>("win.wav")
                ?? throw new InvalidOperationException("Could not load win.wav.");
            Round.Completed.Subscribe(_ => { if (Round.Won) win.Play(); });

            Player = Drawables.Create<DrawableCircle>();
            Player.Size = new Vec2(30, 30);
            Player.Origin = new Vec2(0.5, 0.5);
            Player.Color = new Color(255, 80, 220, 255);
            for (var i = 0; i < 3; i++)
            {
                var drone = Drawables.Create<DrawableCircle>();
                drone.Size = new Vec2(38, 38);
                drone.Origin = new Vec2(0.5, 0.5);
                drone.Color = new Color(255, 255, 90, 90);
                Drones.Add(drone);
            }

            Signal = Entities.Create<PulseSignal>();

            var font = ContentLoader.LoadContent<Font>("Lato-Regular.ttf")
                ?? throw new InvalidOperationException("Could not load Lato-Regular.ttf.");
            font.FontSize = 24;
            Status = Drawables.Create<DrawableFont>();
            Status.Font = font;
            Status.Position = new Vec2(20, 40);
        }

        public override void OnEnter(Scene from)
        {
            Round.Reset();
            Invulnerable = 0;
            SignalCollectedTime = 0;
            Player.Position = new Vec2(512, 384);
            Drones[0].Position = new Vec2(80, 110);
            Drones[1].Position = new Vec2(944, 110);
            Drones[2].Position = new Vec2(80, 688);
            PlaceSignal();
            Signal.SetAnimation("Idle");
            UpdateStatus();
        }

        protected virtual void InternalUpdate(double dt)
        {
            if (Keyboard.IsPressed(KeyboardKey.Escape))
            {
                Scenes.SetScene<StartScene>();
                return;
            }

            var x = (Keyboard.IsDown(KeyboardKey.D) || Keyboard.IsDown(KeyboardKey.Right) ? 1 : 0)
                - (Keyboard.IsDown(KeyboardKey.A) || Keyboard.IsDown(KeyboardKey.Left) ? 1 : 0);
            var y = (Keyboard.IsDown(KeyboardKey.S) || Keyboard.IsDown(KeyboardKey.Down) ? 1 : 0)
                - (Keyboard.IsDown(KeyboardKey.W) || Keyboard.IsDown(KeyboardKey.Up) ? 1 : 0);
            var direction = new Vec2(x, y);
            if (direction.LengthSquared() > 0) direction /= Math.Sqrt(direction.LengthSquared());
            var next = Player.Position + direction * (260 * dt);
            Player.Position = new Vec2(Math.Clamp(next.X, 15, 1009), Math.Clamp(next.Y, 75, 753));

            Invulnerable = Math.Max(0, Invulnerable - dt);
            foreach (var drone in Drones)
            {
                var delta = Player.Position - drone.Position;
                var distance = Math.Sqrt(delta.LengthSquared());
                if (distance > 0.001) drone.Position += delta / distance * (85 * dt);
                if (distance < 34 && Invulnerable <= 0)
                {
                    Round.Damage();
                    Invulnerable = 1.5;
                }
            }
            SignalCollectedTime = Math.Max(0, SignalCollectedTime - dt);
            var signalDistance = (Player.Position - Signal.Position).LengthSquared();
            if (signalDistance < 36 * 36)
            {
                Round.Collect();
                PlaceSignal();
                SignalCollectedTime = 0.75;
            }
            Signal.SetAnimation(SignalCollectedTime > 0 ? "Collected" : signalDistance < 150 * 150 ? "Nearby" : "Idle");
            UpdateStatus();
            if (Round.Finished)
            {
                var results = Scenes.GetScene<ResultsScene>();
                results.Won = Round.Won;
                results.Score = Round.Score;
                Scenes.SetScene<ResultsScene>();
            }
        }

        private void PlaceSignal() => Signal.Position = new Vec2(Random.Next(70, 954), Random.Next(110, 698));
        private void UpdateStatus() =>
            Status.Text = $"Signals: {Round.Score}/{RoundLogic.TargetScore}   Lives: {Round.Lives}   Time: {(int)Math.Ceiling(Round.Remaining)}   Esc: menu";
        protected virtual void InternalDraw(ICanvas canvas) { }
        protected override void Cleanup() { }
        public override void OnExit(Scene to) { }
    }
}
