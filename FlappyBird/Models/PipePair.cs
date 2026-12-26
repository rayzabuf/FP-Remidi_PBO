
using System.Drawing;

namespace FlappyBird.Models
{
    public class PipePair
    {
        public Pipe TopPipe { get; }
        public Pipe BottomPipe { get; }

        public bool HasScored { get; private set; }

        public PipePair(float x, float gapY, float gapSize, float pipeWidth, float speed, float screenHeight)
        {
            float bottomY = gapY + gapSize;

            TopPipe = new Pipe(x, 0, pipeWidth, gapY, speed);
            BottomPipe = new Pipe(x, bottomY, pipeWidth, screenHeight - bottomY, speed);
        }

        public void Update(float deltaTime)
        {
            TopPipe.Update(deltaTime);
            BottomPipe.Update(deltaTime);
        }

        public void Draw(Graphics graphics)
        {
            TopPipe.Draw(graphics);
            BottomPipe.Draw(graphics);
        }

        public void SetSpeed(float newSpeed)
        {
            TopPipe.SetSpeed(newSpeed);
            BottomPipe.SetSpeed(newSpeed);
        }

        public bool IsOffScreen()
        {
            return TopPipe.Bounds.Right < 0;
        }

        public bool CheckCollision(RectangleF birdBounds)
        {
            return TopPipe.Bounds.IntersectsWith(birdBounds) ||
                   BottomPipe.Bounds.IntersectsWith(birdBounds);
        }

        public bool CheckPassed(float birdX)
        {
            if (!HasScored && birdX > TopPipe.Bounds.Right)
            {
                HasScored = true;
                return true;
            }

            return false;
        }
    }
}
