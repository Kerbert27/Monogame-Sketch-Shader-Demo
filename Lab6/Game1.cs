
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SimpleEngine;

namespace Lab6 {
    public class Game1 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Skybox skybox;
        Model model;
        Effect effect;
        Texture2D texture;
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

            model = Content.Load<Model>("Helicopter");
            texture = Content.Load<Texture2D>("HelicopterTexture");
            effect = Content.Load<Effect>("reflection");


            cameraPos = new Vector3(0, 5, 3);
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

            RasterizerState originalRasterizerState = _graphics.GraphicsDevice.RasterizerState;
            RasterizerState rasterizerState = new RasterizerState();
            rasterizerState.CullMode = CullMode.None;
            _graphics.GraphicsDevice.RasterizerState = rasterizerState;
            skybox.Draw(view, projection, cameraPos);
            _graphics.GraphicsDevice.RasterizerState = originalRasterizerState;


            effect.CurrentTechnique = effect.Techniques[0];
            foreach (EffectPass pass in effect.CurrentTechnique.Passes) {
                foreach (ModelMesh mesh in model.Meshes) {
                    foreach (ModelMeshPart part in mesh.MeshParts) {
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);
                        effect.Parameters["CameraPosition"].SetValue(cameraPos);
                        effect.Parameters["decalMap"].SetValue(texture);
                        effect.Parameters["environmentMap"].SetValue(skybox.skyBoxTexture);
                        pass.Apply();
                        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
                        GraphicsDevice.Indices = part.IndexBuffer;
                        GraphicsDevice.DrawIndexedPrimitives(
                        PrimitiveType.TriangleList, part.VertexOffset, 0,
                        part.NumVertices, part.StartIndex, part.PrimitiveCount);
                    }
                }
            }

            base.Draw(gameTime);
        }
    }
}
