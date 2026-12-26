
using System.Drawing;

namespace FlappyBird.Models
{
    public class Pipe : GameObjects
    {
        private float speed;

        public Pipe(float x, float y, float width, float height, float speed)
            : base(x, y, width, height)
        {
            this.speed = speed;
        }

        public void SetSpeed(float newSpeed)
        {
            this.speed = newSpeed;
        }

        public override void Update(float deltaTime)
        {
            Bounds = new RectangleF(
                Bounds.X - speed * deltaTime,
                Bounds.Y,
                Bounds.Width,
                Bounds.Height
            );
        }

        public override void Draw(Graphics graphics)
        {
            using (SolidBrush brush = new SolidBrush(Color.Green))
            {
                graphics.FillRectangle(brush, Bounds);
            }

            using (Pen pen = new Pen(Color.DarkGreen, 2))
            {
                graphics.DrawRectangle(
                    pen,
                    Bounds.X,
                    Bounds.Y,
                    Bounds.Width,
                    Bounds.Height
                );
            }
        }
    }
}

