using TypeOEngine.Typedeaf.Core.Engine;
using TypeOEngine.Typedeaf.Basic2d;
using TypeOEngine.Typedeaf.Desktop;
using TypeOEngine.Typedeaf.TK;

namespace FirstSteps
{
    class Program
    {
        static void Main()
        {
            TypeO.Create<FirstStepsGame>("FirstSteps")
                .LoadModule<Basic2dModule>()
                .LoadModule<DesktopModule>()
                .LoadModule<TKModule>()
                .Start();
        }
    }
}
