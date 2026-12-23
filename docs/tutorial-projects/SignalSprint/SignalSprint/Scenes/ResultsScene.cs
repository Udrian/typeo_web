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
    partial class ResultsScene : Scene
    {
        [TypeOInject] public KeyboardInputService Keyboard { get; set; }
        private DrawableFont Message;
        public bool Won { get; set; }
        public int Score { get; set; }

        protected virtual void InternalInitialize()
        {
            ClearColor = new Color(255, 10, 18, 35);
            var font = ContentLoader.LoadContent<Font>("Lato-Regular.ttf")
                ?? throw new InvalidOperationException("Could not load Lato-Regular.ttf.");
            font.FontSize = 26;
            Message = Drawables.Create<DrawableFont>();
            Message.Font = font;
            Message.Position = new Vec2(200, 260);
        }

        public override void OnEnter(Scene from)
        {
            Message.Text = $"{(Won ? "SIGNAL RESTORED!" : "SIGNAL LOST")}\nSignals collected: {Score}\n\nPress R to retry or Escape for the menu.";
        }

        protected virtual void InternalUpdate(double dt)
        {
            if (Keyboard.IsPressed(KeyboardKey.R)) Scenes.SetScene<PlayScene>();
            else if (Keyboard.IsPressed(KeyboardKey.Escape)) Scenes.SetScene<StartScene>();
        }

        protected virtual void InternalDraw(ICanvas canvas) { }
        protected override void Cleanup() { }
        public override void OnExit(Scene to) { }
    }
}
