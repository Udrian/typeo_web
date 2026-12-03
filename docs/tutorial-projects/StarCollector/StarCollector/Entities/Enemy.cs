using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace StarCollector.Entities
{
    partial class Enemy : Entity2d
    {
        public double FireDelay { get; set; }
        public bool Active
        {
            get => !Sprite.Hidden;
            set => Sprite.Hidden = !value;
        }

        protected virtual void InternalInitialize() { }
    }
}