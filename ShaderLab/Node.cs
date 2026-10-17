
using System.Drawing.Drawing2D;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace ShaderLab {
    
    public class Node {
        public static GraphicsDevice gpu { get; set; }
        public Rectangle Bounds { get; set; }
        public Texture2D Texture { get; set; }
        public Color Color { get; set; }
        public string Text { get; set; }
        public Node(int x, int y, int width, int height) {
            Bounds = new Rectangle(x, y, width, height);
            Texture = new Texture2D(gpu, width, height);
            
            Color = Color.Black;
        }

        public void Update(GameTime time) {
            MouseState mouse = Mouse.GetState();
            if (Bounds.Contains(mouse.X, mouse.Y)) {
                Color = Color.Blue;
            }
            else Color = Color.Black;
        }

        public void Draw(SpriteBatch sb) {
            sb.Draw(Texture, Bounds, Color);
        }
    }
}
