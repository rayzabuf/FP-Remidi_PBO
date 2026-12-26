
using System.Drawing;

namespace FlappyBird.Models
{
    public abstract class GameObjects
    {
        public RectangleF Bounds { get; protected set; }

        protected GameObjects(float x, float y, float width, float height)
        {
            Bounds = new RectangleF(x, y, width, height);
        }

        public abstract void Update(float deltaTime);

        public abstract void Draw(Graphics graphics);
    }
}
