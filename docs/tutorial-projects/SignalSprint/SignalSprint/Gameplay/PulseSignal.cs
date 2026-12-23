using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;
using TypeOEngine.Typedeaf.TypeOBasic2d.Engine.Events;

namespace SignalSprint.Gameplay
{
    partial class PulseSignal : AnimationEntity
    {
        private string ActiveLayer = "";

        protected virtual void InternalInitialize() { }

        public void SetAnimation(string layer)
        {
            if (ActiveLayer == layer) return;
            PlayAnimation(new PlayAnimationEvent { Layers = new List<string> { layer }, Loop = true });
            ActiveLayer = layer;
        }
    }
}
