using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace StarCollector.Entities
{
    partial class Ship : Entity2d
    {
        public Vec2 Velocity { get; private set; }
        public Vec2 Facing { get; private set; } = new Vec2(0, -1);

        protected virtual void InternalInitialize() { }

        public void Reset(Vec2 position)
        {
            Position = position;
            Velocity = Vec2.Zero;
            Facing = new Vec2(0, -1);
            Rotation = 0;
        }

        public void AimAt(Vec2 target)
        {
            var direction = target - Position;
            if (direction.LengthSquared() <= 0.001) return;
            Facing = direction / Math.Sqrt(direction.LengthSquared());
            Rotation = Math.Atan2(Facing.Y, Facing.X) * 180 / Math.PI + 90;
        }

        public void Move(bool thrust, bool brake, int strafe, double dt)
        {
            var sideways = new Vec2(-Facing.Y, Facing.X);
            Velocity += (Facing * (thrust ? 240 : 0) + sideways * (strafe * 240)) * dt;
            var speed = Math.Sqrt(Velocity.LengthSquared());
            if (brake && speed > 0)
            {
                var slowed = Math.Max(0, speed - 320 * dt);
                Velocity *= slowed / speed;
                speed = slowed;
            }
            if (speed > 320) Velocity *= 320 / speed;
            Position += Velocity * dt;
        }
    }
}
