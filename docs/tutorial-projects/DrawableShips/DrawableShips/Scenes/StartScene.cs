using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;

namespace DrawableShips.Scenes
{
    partial class StartScene : Scene
    {
        protected virtual void InternalInitialize() { }
        protected virtual void InternalUpdate(double dt) { }
        protected virtual void InternalDraw(ICanvas canvas) { }
        protected override void Cleanup() { }
        public override void OnEnter(Scene from) { }
        public override void OnExit(Scene to) { }
    }
}
