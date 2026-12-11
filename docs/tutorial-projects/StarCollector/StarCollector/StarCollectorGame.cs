using TypeOEngine.Typedeaf.Core.Attributes;
using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Desktop.Engine.Services;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace StarCollector
{
    partial class StarCollectorGame : Game
    {
        [TypeOInject]
        public MouseInputService MouseInputService { get; set; }

        protected void InternalInitialize()
        {
            MouseInputService.SetKeyAlias("Select", MouseButton.Left);
        }
        protected void InternalCleanup() { }
    }
}
