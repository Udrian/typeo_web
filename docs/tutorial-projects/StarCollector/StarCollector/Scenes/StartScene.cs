using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;
using TypeOBasic2d.Typedeaf.Basic2d.Entities.Drawables.Primitives;

namespace StarCollector.Scenes
{
    partial class StartScene : Scene
    {
        [TypeOInject]
        public KeyboardInputService Keyboard { get; set; }
        [TypeOInject]
        public MouseInputService Mouse { get; set; }

        protected virtual void InternalInitialize()
        {
            var font = ContentLoader.LoadContent<Font>("Lato-Regular.ttf")
                ?? throw new InvalidOperationException("Could not load Lato-Regular.ttf.");
            font.FontSize = 24;
            var ui = CreateDrawStack("menu-ui", "Menu UI", 10, true);

            var background = ui.DrawableManager.Create<DrawableRectangle>();
            background.Position = new Vec2(280, 305);
            background.Size = new Vec2(460, 70);
            background.Color = new Color(255, 0, 100, 160);

            var title = ui.DrawableManager.Create<DrawableFont>();
            title.Font = font;
            title.Text = "STAR COLLECTOR";
            title.Position = new Vec2(330, 160);
            title.DrawOrder = 1;

            var instructions = ui.DrawableManager.Create<DrawableFont>();
            instructions.Font = font;
            instructions.Text = "Aim with the mouse; W thrust, S brake, A/D strafe\nHold left mouse to shoot; avoid enemy shots\nTouch 5 stars before time runs out";
            instructions.Position = new Vec2(280, 210);
            instructions.DrawOrder = 1;

            var start = ui.DrawableManager.Create<DrawableFont>();
            start.Font = font;
            start.Text = "Click here or press Enter to play";
            start.Position = new Vec2(300, 350);
            start.DrawOrder = 1;
        }

        protected virtual void InternalUpdate(double dt)
        {
            var point = Mouse.MousePosition;
            if (Keyboard.IsPressed(KeyboardKey.Enter) ||
                (Mouse.IsPressed("Select") && point.X >= 280 && point.X <= 740 &&
                 point.Y >= 305 && point.Y <= 375))
                Scenes.SetScene<PlayScene>();
        }

        protected virtual void InternalDraw(ICanvas canvas) { }
        protected override void Cleanup() { }
        public override void OnEnter(Scene from) { }
        public override void OnExit(Scene to) { }
    }
}
