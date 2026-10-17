
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab7 {
    public class Game1 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


        Model model;
        Effect effect;
        Texture2D texture;

        Matrix view, projection;
        Vector3 cameraPos, lightPos, cameraTarget;
        float angle, angle2, angleL, angleL2, distance;

        MouseState preMouse;
       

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

            model = Content.Load<Model>("Plane(1)");
            effect = Content.Load<Effect>("bumpmap");
            texture = Content.Load<Texture2D>("crossHatch");

            cameraPos = new Vector3(0, 5, 5);
            lightPos = new Vector3(0, 5, 0);

            distance = 10;
            angle = 0;
            angle2 = 0;
            angleL = 0;
            angleL2 = 0;
            cameraTarget = new Vector3();

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime) {
            if (Mouse.GetState().LeftButton == ButtonState.Pressed) {
                angle -= (Mouse.GetState().X - preMouse.X) / 100f;
                angle2 += (Mouse.GetState().Y - preMouse.Y) / 100f;
            }
            if (Mouse.GetState().RightButton == ButtonState.Pressed) {
                distance += (Mouse.GetState().X - preMouse.X) / 10f;
            }
            if (Mouse.GetState().MiddleButton == ButtonState.Pressed) {
                Vector3 ViewRight = Vector3.Transform(Vector3.UnitX,
                Matrix.CreateRotationX(angle2) *
                Matrix.CreateRotationY(angle));
                Vector3 ViewUp = Vector3.Transform(Vector3.UnitY,
                Matrix.CreateRotationX(angle2) *
                Matrix.CreateRotationY(angle));
                cameraTarget -= ViewRight * (Mouse.GetState().X - preMouse.X) / 10f;
                cameraTarget += ViewUp * (Mouse.GetState().Y - preMouse.Y) / 10f;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Left)) angleL += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) angleL -= 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Up)) angleL2 += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Down)) angleL2 -= 0.02f;

            lightPos = Vector3.Transform(new Vector3(0, 0, 10),
Matrix.CreateRotationX(angleL2) * Matrix.CreateRotationY(angleL));




            cameraPos = Vector3.Transform(new Vector3(0, 0, distance), Matrix.CreateRotationY(angle) * Matrix.CreateRotationX(angle2) * Matrix.CreateTranslation(cameraTarget));
            // TODO: Add your update logic here
            view = Matrix.CreateLookAt(cameraPos, cameraTarget, Vector3.Transform(Vector3.Up, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle)));
            projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, GraphicsDevice.Viewport.AspectRatio, 0.1f, 1000f);


            preMouse = Mouse.GetState();
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = new DepthStencilState();
            effect.CurrentTechnique = effect.Techniques[0];
            foreach (EffectPass pass in effect.CurrentTechnique.Passes) {
                foreach (ModelMesh mesh in model.Meshes) {
                    foreach (ModelMeshPart part in mesh.MeshParts) {
                        
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);
                        Matrix worldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));
                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);
                        effect.Parameters["CameraPosition"].SetValue(cameraPos);
                        effect.Parameters["LightPosition"].SetValue(lightPos);
                        effect.Parameters["AmbientColor"].SetValue(new Vector4(0.1f, 0.1f, 0.1f, 1));
                        effect.Parameters["AmbientIntensity"].SetValue(1f);
                        effect.Parameters["DiffuseColor"].SetValue(new Vector4(0, 0, 1, 1));
                        effect.Parameters["DiffuseIntensity"].SetValue(0.5f);
                        effect.Parameters["SpecularColor"].SetValue(new Vector4(1, 1, 1, 1));
                        effect.Parameters["SpecularIntensity"].SetValue(1f);
                        effect.Parameters["Shininess"].SetValue(20f);
                        effect.Parameters["normalMap"].SetValue(texture);
                        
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
