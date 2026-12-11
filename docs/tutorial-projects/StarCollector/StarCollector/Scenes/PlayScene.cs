using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;
using TypeOBasic2d.Typedeaf.Basic2d.Entities.Drawables.Primitives;
using StarCollector.Entities;

namespace StarCollector.Scenes
{
    partial class PlayScene : Scene
    {
        private const double Width = 1024, Height = 768;
        [TypeOInject]
        public KeyboardInputService Keyboard { get; set; }
        [TypeOInject]
        public MouseInputService Mouse { get; set; }

        private sealed class Bullet
        {
            public required DrawableCircle Shape { get; init; }
            public Vec2 Velocity { get; init; }
            public bool Friendly { get; init; }
        }

        private readonly Random random = new Random();
        private readonly List<Bullet> bullets = new List<Bullet>();
        private readonly List<Enemy> enemies = new List<Enemy>();
        private Ship ship;
        private Star star;
        private DrawableFont status;
        private DrawableFont message;
        private double fireDelay, spawnDelay, invulnerable;
        private int score, lives;
        private double remaining;
        private bool finished;

        protected virtual void InternalInitialize()
        {
            var font = ContentLoader.LoadContent<Font>("Lato-Regular.ttf")
                ?? throw new InvalidOperationException("Could not load Lato-Regular.ttf.");
            font.FontSize = 24;

            ship = Entities.Create<Ship>();
            star = Entities.Create<Star>();
            for (var i = 0; i < 4; i++)
            {
                var enemy = Entities.Create<Enemy>();
                enemy.Active = false;
                enemies.Add(enemy);
            }

            var ui = CreateDrawStack("game-ui", "Game UI", 10, true);
            var panel = ui.DrawableManager.Create<DrawableRectangle>();
            panel.Size = new Vec2(1024, 80);
            panel.Color = new Color(255, 18, 30, 48);
            status = ui.DrawableManager.Create<DrawableFont>();
            status.Font = font;
            status.Position = new Vec2(15, 60);
            status.DrawOrder = 1;
            message = ui.DrawableManager.Create<DrawableFont>();
            message.Font = font;
            message.Position = new Vec2(220, 320);
            message.DrawOrder = 1;
        }

        public override void OnEnter(Scene from)
        {
            ClearCombat();
            score = 0;
            lives = 3;
            remaining = 45;
            fireDelay = invulnerable = 0;
            spawnDelay = 2;
            finished = false;
            ship.Reset(new Vec2(Width / 2, Height / 2));
            PlaceStar();
            message.Text = "";
            UpdateStatus();
        }

        private void ClearCombat()
        {
            foreach (var bullet in bullets) Drawables.Destroy(bullet.Shape);
            foreach (var enemy in enemies) enemy.Active = false;
            bullets.Clear();
        }

        private void PlaceStar()
        {
            star.Position = new Vec2(random.Next(40, 984), random.Next(100, 728));
        }

        protected virtual void InternalUpdate(double dt)
        {
            if (Keyboard.IsPressed(KeyboardKey.Escape))
            {
                Scenes.SetScene<StartScene>();
                return;
            }
            if (finished)
            {
                if (Keyboard.IsPressed(KeyboardKey.R))
                    OnEnter(this);
                return;
            }

            ship.AimAt(Mouse.MousePosition);
            var strafe = 0;
            if (Keyboard.IsDown(KeyboardKey.A)) strafe--;
            if (Keyboard.IsDown(KeyboardKey.D)) strafe++;
            ship.Move(Keyboard.IsDown(KeyboardKey.W), Keyboard.IsDown(KeyboardKey.S), strafe, dt);
            ship.Position = new Vec2(Wrap(ship.Position.X, Width), Wrap(ship.Position.Y, Height));
            ship.AimAt(Mouse.MousePosition);

            fireDelay -= dt;
            if (Mouse.IsDown("Select") && fireDelay <= 0)
            {
                Fire(ship.Position + ship.Facing * 22, ship.Facing * 600, true);
                fireDelay = 0.2;
            }

            spawnDelay -= dt;
            if (spawnDelay <= 0 && enemies.Any(enemy => !enemy.Active))
            {
                SpawnEnemy();
                spawnDelay = 4;
            }
            invulnerable = Math.Max(0, invulnerable - dt);
            UpdateEnemies(dt);
            UpdateBullets(dt);

            if (!finished && Overlaps(ship.Position, star.Position, 42))
            {
                score++;
                if (score >= 5)
                {
                    finished = true;
                    message.Text = "You win! Press R to play again or Esc for menu.";
                }
                else
                    PlaceStar();
            }

            remaining = Math.Max(0, remaining - dt);
            if (remaining <= 0 && !finished)
            {
                finished = true;
                message.Text = "Time's up! Press R to retry or Esc for menu.";
            }
            UpdateStatus();
        }

        private void SpawnEnemy()
        {
            var enemy = enemies.First(enemy => !enemy.Active);
            var side = random.Next(4);
            enemy.Position = side switch
            {
                0 => new Vec2(20, random.Next(100, 728)),
                1 => new Vec2(1004, random.Next(100, 728)),
                2 => new Vec2(random.Next(40, 984), 100),
                _ => new Vec2(random.Next(40, 984), 748)
            };
            enemy.FireDelay = 1;
            enemy.Active = true;
        }

        private void UpdateEnemies(double dt)
        {
            foreach (var enemy in enemies)
            {
                if (!enemy.Active) continue;
                var direction = ship.Position - enemy.Position;
                var distance = Math.Sqrt(direction.LengthSquared());
                if (distance > 0.001)
                {
                    direction /= distance;
                    enemy.Rotation = Math.Atan2(direction.Y, direction.X) * 180 / Math.PI - 90;
                    if (distance > 200)
                        enemy.Position += direction * (75 * dt);
                    enemy.FireDelay -= dt;
                    if (enemy.FireDelay <= 0)
                    {
                        Fire(enemy.Position + direction * 38, direction * 260, false);
                        enemy.FireDelay = 2;
                    }
                }
            }
        }

        private void Fire(Vec2 position, Vec2 velocity, bool friendly)
        {
            var shape = Drawables.Create<DrawableCircle>();
            shape.Size = new Vec2(10, 10);
            shape.Origin = new Vec2(0.5, 0.5);
            shape.Position = position;
            shape.Color = friendly ? new Color(255, 80, 220, 255) : new Color(255, 255, 150, 70);
            bullets.Add(new Bullet { Shape = shape, Velocity = velocity, Friendly = friendly });
        }

        private void UpdateBullets(double dt)
        {
            for (var i = bullets.Count - 1; i >= 0; i--)
            {
                var bullet = bullets[i];
                bullet.Shape.Position += bullet.Velocity * dt;
                var position = bullet.Shape.Position;
                var remove = position.X < 0 || position.X > Width || position.Y < 0 || position.Y > Height;
                if (bullet.Friendly && !remove)
                {
                    for (var j = enemies.Count - 1; j >= 0; j--)
                    {
                        if (!enemies[j].Active || !Overlaps(position, enemies[j].Position, 36)) continue;
                        enemies[j].Active = false;
                        remove = true;
                        break;
                    }
                }
                else if (!bullet.Friendly && Overlaps(position, ship.Position, 30))
                {
                    remove = true;
                    if (invulnerable <= 0)
                    {
                        lives--;
                        invulnerable = 1;
                        if (lives <= 0)
                        {
                            finished = true;
                            message.Text = "Game over! Press R to retry or Esc for menu.";
                        }
                    }
                }
                if (remove)
                {
                    Drawables.Destroy(bullet.Shape);
                    bullets.RemoveAt(i);
                }
            }
        }

        private static bool Overlaps(Vec2 a, Vec2 b, double radius) =>
            (a - b).LengthSquared() <= radius * radius;

        private static double Wrap(double value, double size) => ((value % size) + size) % size;

        private void UpdateStatus()
        {
            status.Text = $"Stars: {score}/5     Lives: {lives}     Time: {(int)Math.Ceiling(remaining)}     Esc: menu";
        }

        protected virtual void InternalDraw(ICanvas canvas) { }
        protected override void Cleanup() { }
        public override void OnExit(Scene to) { }
    }
}
