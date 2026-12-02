using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace DrawableShips.Entities
{
    partial class Ship : Entity2d
    {
        protected virtual void InternalInitialize() { }
        protected override void Cleanup() { }

        public virtual void Update(double dt)
        {
            Position += new Vec2(Speed * dt, 0);
            if (Position.X > 800)
                Position = new Vec2(0, Position.Y);
        }
    }
}
