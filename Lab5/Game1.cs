
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SimpleEngine;

namespace Lab5 {
    public class Game1 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Skybox skybox;
        string[] skyboxTextures;

        Matrix view, projection;
        Vector3 cameraPos;
        float angle;

        public Game1() {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;
        }

        protected override void Initialize() {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent() {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            skyboxTextures = ["SunsetPNG1", "SunsetPNG2", "SunsetPNG3", "SunsetPNG4", "SunsetPNG5", "SunsetPNG6"];
            skybox = new Skybox(skyboxTextures, Content, GraphicsDevice);

            cameraPos = new Vector3(0, 0, 1);
            angle = 0f;
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime) {

            if (Keyboard.GetState().IsKeyDown(Keys.Left)) {
                angle += 0.1f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) {
                angle -= 0.1f;
            }





            // TODO: Add your update logic here
            view = Matrix.CreateLookAt(Vector3.Transform(cameraPos, Matrix.CreateRotationY(angle)), Vector3.Zero, Vector3.Up);
            projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, GraphicsDevice.Viewport.AspectRatio, 0.1f, 1000f);



            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            GraphicsDevice.RasterizerState = RasterizerState.CullNone; 
            // TODO: Add your drawing code here
            skybox.Draw(view, projection, cameraPos);

            base.Draw(gameTime);
        }
    }
}
