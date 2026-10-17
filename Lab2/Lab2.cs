using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab2 {
    public class Lab2 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Effect effect;
        VertexPositionColor[] vertices = {
            new VertexPositionColor(new Vector3(0, 1, 0), Color.White),
            new VertexPositionColor(new Vector3(1, -1, 0), Color.Blue),
            new VertexPositionColor(new Vector3(-1, -1, 0), Color.Red)
        };

        Vector3 cameraPos;
        float angle;
        Matrix world;
        float distance;

        public Lab2() {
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

            effect = Content.Load<Effect>("Shader");

            angle = 0;
            distance = 1f;

            world = Matrix.Identity;

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime) {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here


            if (Keyboard.GetState().IsKeyDown(Keys.Left)) {
                angle += 0.02f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) {
                angle -= 0.02f;
            }
            if(Keyboard.GetState().IsKeyDown(Keys.Up)) {
                distance -= 0.1f;   
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Down)) {
                distance += 0.1f;
            }

            cameraPos = distance * new Vector3(
                (float)Math.Sin(angle),
                0,
                (float)Math.Cos(angle)
            );

            Matrix view = Matrix.CreateLookAt(cameraPos, Vector3.Zero, Vector3.Up);
            Matrix proj = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, GraphicsDevice.Viewport.AspectRatio, 0.1f, 100f);
            effect.Parameters["World"].SetValue(world);
            effect.Parameters["View"].SetValue(view);
            effect.Parameters["Projection"].SetValue(proj);
            effect.Parameters["Time"].SetValue((float)gameTime.TotalGameTime.TotalSeconds);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            GraphicsDevice.BlendState = BlendState.AlphaBlend;

            foreach (var pass in effect.CurrentTechnique.Passes) {
                pass.Apply();
                GraphicsDevice.DrawUserPrimitives<VertexPositionColor>(PrimitiveType.TriangleList, vertices, 0, vertices.Length / 3);
            }
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
