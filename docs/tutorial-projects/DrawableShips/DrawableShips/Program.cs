using TypeOEngine.Typedeaf.Core.Engine;
using TypeOEngine.Typedeaf.Basic2d;
using TypeOEngine.Typedeaf.Desktop;
using TypeOEngine.Typedeaf.TK;

namespace DrawableShips
{
    class Program
    {
        static void Main()
        {
            TypeO.Create<DrawableShipsGame>("DrawableShips")
                .LoadModule<Basic2dModule>()
                .LoadModule<DesktopModule>()
                .LoadModule<TKModule>()
                .Start();
        }
    }
}
