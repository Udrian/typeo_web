using SignalSprint.Scenes;
using TypeOEngine.Typedeaf.Core;

namespace SignalSprint
{
    partial class SignalSprintGame : Game
    {
        protected void InternalInitialize()
        {
            Scenes.CreateScene<PlayScene>();
            Scenes.CreateScene<ResultsScene>();
        }

        protected void InternalCleanup() { }
    }
}
