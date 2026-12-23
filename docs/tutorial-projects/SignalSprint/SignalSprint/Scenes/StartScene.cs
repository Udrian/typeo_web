using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Contents;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.Desktop.Engine.Hardwares;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities.Drawables;

namespace SignalSprint.Scenes
{
    partial class StartScene : Scene
    {
        [TypeOInject] public KeyboardInputService Keyboard { get; set; }

        protected virtual void InternalInitialize()
        {
            ClearColor = new Color(255, 10, 18, 35);
            var font = ContentLoader.LoadContent<Font>("Lato-Regular.ttf")
                ?? throw new InvalidOperationException("Could not load Lato-Regular.ttf.");
            font.FontSize = 26;
            var title = Drawables.Create<DrawableFont>();
            title.Font = font;
            title.Position = new Vec2(260, 200);
            title.Text = "SIGNAL SPRINT";
            var instructions = Drawables.Create<DrawableFont>();
            instructions.Font = font;
            instructions.Position = new Vec2(160, 280);
            instructions.Text = "Move with WASD or the arrow keys.\nCollect 8 signals before time runs out.\nAvoid the red drones. You have 3 lives.\n\nPress Enter to start.";
        }

        protected virtual void InternalUpdate(double dt)
        {
            if (Keyboard.IsPressed(KeyboardKey.Enter)) Scenes.SetScene<PlayScene>();
        }

        protected virtual void InternalDraw(ICanvas canvas) { }
        protected override void Cleanup() { }
        public override void OnEnter(Scene from) { }
        public override void OnExit(Scene to) { }
    }
}
