
using System.Drawing;

namespace FlappyBird.Models
{
    public class Bird : GameObjects
    {
        private float velocity;

        private const float Gravity = 900f;
        private const float JumpForce = -350f;

        public Bird(float x, float y)
            : base(x, y, 40, 30)
        {
        }

        public void Jump()
        {
            velocity = JumpForce;
        }

        public override void Update(float deltaTime)
        {
            velocity += Gravity * deltaTime;

            Bounds = new RectangleF(
                Bounds.X,
                Bounds.Y + velocity * deltaTime,
                Bounds.Width,
                Bounds.Height
            );
        }

        public override void Draw(Graphics graphics)
        {
            using (SolidBrush birdBrush =
                new SolidBrush(Color.Yellow))
            {
                graphics.FillEllipse(birdBrush, Bounds);
            }

            using (SolidBrush eyeBrush =
                new SolidBrush(Color.Gold))
            {
                graphics.FillEllipse(
                    eyeBrush,
                    Bounds.X + 27,
                    Bounds.Y + 7,
                    5,
                    5
                );
            }
        }
    }
}
