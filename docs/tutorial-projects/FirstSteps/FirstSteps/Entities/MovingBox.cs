using TypeOEngine.Typedeaf.Basic2d.Engine.Graphics;
using TypeOEngine.Typedeaf.Core.Common;
using TypeOEngine.Typedeaf.Core.Engine.Graphics.Interfaces;
using TypeOEngine.Typedeaf.TypeOBasic2d.Entities;

namespace FirstSteps.Entities
{
    partial class MovingBox : Entity2d
    {
        protected virtual void InternalInitialize()
        {
            Position = new Vec2(100, 100);
            SizeMode = SizeMode.None;
            Size = new Vec2(80, 80);
        }
        protected override void Cleanup() { }

        public virtual void Update(double dt)
        {
            Position += new Vec2(100 * dt, 0);
            if (Position.X > 500)
                Position = new Vec2(100, Position.Y);
        }

        public virtual void Draw(ICanvas canvas)
        {
            canvas.DrawRectangle(Vec2.Zero, Size, true, Color.Cyan, this);
        }
    }
}
