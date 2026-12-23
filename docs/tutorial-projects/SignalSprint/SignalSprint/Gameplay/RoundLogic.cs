using TypeOEngine.Typedeaf.Core;
using TypeOEngine.Typedeaf.Core.Engine.Events;

namespace SignalSprint.Gameplay
{
    partial class RoundLogic : Logic
    {
        public const int TargetScore = 8;
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public double Remaining { get; private set; }
        public bool Finished { get; private set; }
        public bool Won => Finished && Score >= TargetScore;

        protected virtual void InternalInitialize() { }
        protected override void Cleanup() { }

        public void Reset()
        {
            Score = 0;
            Lives = 3;
            Remaining = 45;
            Finished = false;
        }

        public void Collect()
        {
            if (Finished) return;
            Score++;
            Collected.Emit(new TypeOEvent());
            if (Score >= TargetScore) Finish();
        }

        public void Damage()
        {
            if (Finished) return;
            Lives--;
            Damaged.Emit(new TypeOEvent());
            if (Lives <= 0) Finish();
        }

        public override void Update(double dt)
        {
            if (Finished) return;
            Remaining = Math.Max(0, Remaining - dt);
            if (Remaining == 0) Finish();
        }

        private void Finish()
        {
            Finished = true;
            Completed.Emit(new TypeOEvent());
        }
    }
}
