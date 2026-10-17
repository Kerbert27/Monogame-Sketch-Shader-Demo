
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab3 {
    public class Game1 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Model model;
        Effect effect;
        Vector3 cameraPos;
        Matrix view, projection;
        float distance;

        float angleX, angleY;
        MouseState previousMouseState;
        float xTrans, yTrans;
        SpriteFont font;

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
            model = Content.Load<Model>("bunny");
            effect = Content.Load<Effect>("shader");
            font = Content.Load<SpriteFont>("font");

            cameraPos = new Vector3(0, 5, 10);
            xTrans = 0;
            yTrans = 0;
            distance = 20f;
            angleX = 0;
            angleY = 0;
            
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime) {

            float xOffset = 0, yOffset = 0;

            if (Mouse.GetState().LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Pressed) {
                xOffset = Mouse.GetState().X - previousMouseState.X;
                yOffset = Mouse.GetState().Y - previousMouseState.Y;
            }
            //if (Mouse.GetState().RightButton == ButtonState.Pressed && previousMouseState.RightButton == ButtonState.Pressed) {
            //    xTrans += Mouse.GetState().X - previousMouseState.X;
            //    yTrans += Mouse.GetState().Y - previousMouseState.Y;
            //}
            angleX += 0.01f * xOffset;
            angleY += 0.01f * yOffset;


            cameraPos = Vector3.Transform(new Vector3(0, 0, 0.01f * Mouse.GetState().ScrollWheelValue + 20), Matrix.CreateRotationY(-angleX) * Matrix.CreateRotationX(-angleY));

            // TODO: Add your update logic here
            view = Matrix.CreateLookAt(cameraPos, Vector3.Zero, Vector3.Transform(Vector3.Up, Matrix.CreateRotationY(-angleX) * Matrix.CreateRotationX(-angleY)));
            projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, GraphicsDevice.Viewport.AspectRatio, 0.1f, 100f);



            previousMouseState = Mouse.GetState();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, cameraPos.ToString(), Vector2.Zero, Color.Black);
            _spriteBatch.End();

            // TODO: Add your drawing code here
            effect.CurrentTechnique = effect.Techniques[0];
            foreach(EffectPass pass in effect.CurrentTechnique.Passes) {
                foreach (ModelMesh mesh in model.Meshes) {
                    effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                    effect.Parameters["View"].SetValue(view);
                    effect.Parameters["Projection"].SetValue(projection);
                    effect.Parameters["AmbientColor"].SetValue(new Vector4(0, 0, 0, 1));
                    effect.Parameters["AmbientIntensity"].SetValue(1);
                    effect.Parameters["DiffuseColor"].SetValue(new Vector4(1, 0, 0, 1));
                    effect.Parameters["DiffuseLightDirection"].SetValue(Vector3.Up);
                    effect.Parameters["DiffuseIntensity"].SetValue(1);

                    Matrix worldInverseTranspose = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));
                    effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);


                    pass.Apply();
                    foreach (ModelMeshPart part in mesh.MeshParts) {
                        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
                        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
                        GraphicsDevice.Indices = part.IndexBuffer;
                        GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, part.VertexOffset, part.StartIndex, part.PrimitiveCount);
                    }
                }
            }

            base.Draw(gameTime);
        }
    }
}
