
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SimpleEngine {
    public class UIElement {
        public static SpriteBatch spriteBatch;
        public static SpriteFont font;
        public static int currentElementIndex = 0;
        public Rectangle BoundingBox;
        public Color Color, AltColor;
        public string Text;
        public object value;
        public object increment;
        public bool isHighlighted;
        public bool isVisible;

        public UIElement(Rectangle _bb, string _text) {
            this.BoundingBox = _bb;
            this.Text = _text;
            value = 0f;
            increment = 1f;
            this.Color = Color.LimeGreen;
            this.AltColor = Color.Red;
            isHighlighted = false;
        }

        public void Increment() {
            if (value.GetType() == typeof(float)) {
                value = (float)value + (float)increment;
            }
            else if (value.GetType() == typeof(Vector4)) {
                value = (Vector4)value + (Vector4)increment; 
            }
        }

        public void Decrement() {
            if (value.GetType() == typeof(float)) {
                value = (float)value - (float)increment;
            }
            else if (value.GetType() == typeof(Vector4)) {
                value = (Vector4)value - (Vector4)increment;
            }
        }

        public void Update() {
            if (value.GetType() == typeof(float)) {
                if (Keyboard.GetState().IsKeyDown(Keys.Right)) {
                    Increment();
                }
                if (Keyboard.GetState().IsKeyDown(Keys.Left)) {
                    Decrement();
                }
            }
            else if (value.GetType() == typeof(Vector4)) {
                if (Keyboard.GetState().IsKeyDown(Keys.LeftShift) || Keyboard.GetState().IsKeyDown(Keys.RightShift)) { 
                    if (Keyboard.GetState().IsKeyDown(Keys.Z)) {
                        increment = new Vector4(0.0001f, 0, 0, 0);
                        Increment();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.X)) {
                        increment = new Vector4(0, 0.0001f, 0, 0);
                        Increment();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.C)) {
                        increment = new Vector4(0, 0, 0.0001f, 0);
                        Increment();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.V)) {
                        increment = new Vector4(0, 0, 0, 0.0001f);
                        Increment();
                    }
                }
                else {
                    if (Keyboard.GetState().IsKeyDown(Keys.Z)) {
                        increment = new Vector4(0.0001f, 0, 0, 0);
                        Decrement();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.X)) {
                        increment = new Vector4(0, 0.0001f, 0, 0);
                        Decrement();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.C)) {
                        increment = new Vector4(0, 0, 0.0001f, 0);
                        Decrement();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.V)) {
                        increment = new Vector4(0, 0, 0, 0.0001f);
                        Decrement();
                    }
                }

                if (Keyboard.GetState().IsKeyDown(Keys.Back)) {
                    value = new Vector4();
                }
            }
        }

        public void Draw() {
            int x = BoundingBox.X;
            int y = BoundingBox.Y;
            int w = BoundingBox.Width;
            int h = BoundingBox.Height;

            string formatted;
            if (value.GetType() == typeof(Vector4)) {
                Vector4 v = (Vector4)value;
                formatted = $"[{v.X:F3}, {v.Y:F3},\n {v.Z:F3}, {v.W:F3}]";
            }
            else formatted = value.ToString();
            spriteBatch.DrawString(font, Text + "\n" + formatted, new Vector2(x + w, y + h), isHighlighted ? Color : AltColor);
        }

        public static void Initialize(SpriteBatch _spriteBatch, SpriteFont _font) {
            spriteBatch = _spriteBatch;
            font = _font;
        }

        public static void DrawElements(UIElement[] elements) {
            spriteBatch.Begin();

            foreach (UIElement element in elements) {
                element.Draw();
            }

            spriteBatch.DrawString(font, "Tab to switch between selected parameters, Left and Right to Adjust Parameter", new Vector2(0, 700), Color.Yellow);

            spriteBatch.End();
        }

        public static UIElement[] CreateElementRow(int amount, int width, int height) {
            UIElement[] elements = new UIElement[amount];
            for (int i = 0; i < amount; i++) {
                int x =(int)(i * width);
                int y = (int)(height);
                elements[i] = new UIElement(new Rectangle(x, y, width, height), "Sample Text\n");
            }
            return elements;
        }
    }
}
