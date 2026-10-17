
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.Direct2D1.Effects;
using SharpDX.MediaFoundation;

namespace Assignment1 {
    public class Game1 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        SpriteFont font;

        Model Box, Sphere, Teapot, Bunny, Torus, CurrentModel;
        Effect effect;
        Matrix View, Projection;
        Vector3 CameraPos, LightPos;
        Vector4 LightColor;
        float LightIntensity, SpecularIntensity, Shininess;
        MouseState previousMouseState;
        KeyboardState previousKeyboardState;
        float angleX, angleY, distance, transX, transY, lightAngleZ, lightAngleX;

        bool showDebug = true, showControls = true;
       
        int currentTechnique;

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

            effect = Content.Load<Effect>("Shader");
            font = Content.Load<SpriteFont>("font");

            Box = Content.Load<Model>("box");
            Sphere = Content.Load<Model>("sphere");
            Teapot = Content.Load<Model>("teapot");
            Bunny = Content.Load<Model>("bunny");
            Torus = Content.Load<Model>("Torus");
            CurrentModel = Box;

            currentTechnique = 0;

            LightPos = new Vector3(0, 10, 0);

            LightColor = Vector4.One;
            LightIntensity = 1;
            SpecularIntensity = 1;
            Shininess = 20f;
            lightAngleX = 0;
            lightAngleZ = 0;

            distance = 10;
            

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime) {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            float xOffset = 0, yOffset = 0;

            if(Keyboard.GetState().IsKeyDown(Keys.OemQuestion) && !previousKeyboardState.IsKeyDown(Keys.OemQuestion)) {
                showControls = !showControls;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.H) && !previousKeyboardState.IsKeyDown(Keys.H)) {
                showDebug = !showDebug;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.D1)) {
                CurrentModel = Box;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D2)) {
                CurrentModel = Sphere;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D3)) {
                CurrentModel = Torus;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D4)) {
                CurrentModel = Teapot;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D5)) {
                CurrentModel = Bunny;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.F1)) {
                currentTechnique = 0;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F2)) {
                currentTechnique = 1;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F3)) {
                currentTechnique = 2;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F4)) {
                currentTechnique = 3;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F5)) {
                currentTechnique = 4;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F6)) {
                currentTechnique = 5;
            }



            if (Keyboard.GetState().IsKeyDown(Keys.LeftShift) || Keyboard.GetState().IsKeyDown(Keys.RightShift)) {
                if(Keyboard.GetState().IsKeyDown(Keys.L)) {
                    LightIntensity -= 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.R)) {
                    LightColor.X = MathHelper.Max(LightColor.X - 0.01f, 0);
                }
                if (Keyboard.GetState().IsKeyDown(Keys.G)) {
                    LightColor.Y = MathHelper.Max(LightColor.Y - 0.01f, 0);
                }
                if (Keyboard.GetState().IsKeyDown(Keys.B)) {
                    LightColor.Z = MathHelper.Max(LightColor.Z - 0.01f, 0);
                }
            } else {
                if (Keyboard.GetState().IsKeyDown(Keys.L)) {
                    LightIntensity += 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.R)) {
                    LightColor.X = MathHelper.Max(0, LightColor.X + 0.01f);
                }
                if (Keyboard.GetState().IsKeyDown(Keys.G)) {
                    LightColor.Y = MathHelper.Max(LightColor.Y + 0.01f, 0);
                }
                if (Keyboard.GetState().IsKeyDown(Keys.B)) {
                    LightColor.Z = MathHelper.Max(LightColor.Z + 0.01f, 0);
                }
            }

            if(Keyboard.GetState().IsKeyDown(Keys.LeftControl)) {
                if(Keyboard.GetState().IsKeyDown(Keys.OemPlus)) {
                    Shininess += 1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.OemMinus)) {
                    Shininess = MathHelper.Max(0, Shininess - 1f);
                }
            } else {
                if (Keyboard.GetState().IsKeyDown(Keys.OemPlus)) {
                    SpecularIntensity += 1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.OemMinus)) {
                    SpecularIntensity = MathHelper.Max(0, SpecularIntensity - 1f);
                }
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Left)) {
                lightAngleZ += 0.1f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) {
                lightAngleZ -= 0.1f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Up)) {
                lightAngleX += 0.1f;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Down)) {
                lightAngleX -= 0.1f;
            }
            LightPos = Vector3.Transform(new Vector3(0, 10, 0), Matrix.CreateRotationZ(lightAngleZ) * Matrix.CreateRotationX(lightAngleX));


            if (Mouse.GetState().LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Pressed) {
                xOffset = Mouse.GetState().X - previousMouseState.X;
                yOffset = Mouse.GetState().Y - previousMouseState.Y;
            }
            if (Mouse.GetState().RightButton == ButtonState.Pressed && previousMouseState.RightButton == ButtonState.Pressed) {
                distance += Mouse.GetState().X - previousMouseState.X;
            }
            if(Mouse.GetState().MiddleButton == ButtonState.Pressed && previousMouseState.MiddleButton == ButtonState.Pressed) {
                xOffset = Mouse.GetState().X - previousMouseState.X;
                yOffset = Mouse.GetState().Y - previousMouseState.Y;
            }

            angleX += 0.01f * xOffset;
            angleY += 0.01f * yOffset;

            transX += 0.01f * xOffset;
            transY += 0.01f * yOffset;


            CameraPos = Vector3.Transform(new Vector3(transX, transY, distance), Matrix.CreateRotationY(-angleX) * Matrix.CreateRotationX(-angleY));

            // TODO: Add your update logic here
            View = Matrix.CreateLookAt(CameraPos, Vector3.Zero, Vector3.Transform(Vector3.Up, Matrix.CreateRotationY(-angleX) * Matrix.CreateRotationX(-angleY)));
            Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, GraphicsDevice.Viewport.AspectRatio, 0.1f, 100f);



            previousMouseState = Mouse.GetState();
            previousKeyboardState = Keyboard.GetState();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            if (showDebug) {
                _spriteBatch.DrawString(font, "Light Position: " + LightPos.ToString(), Vector2.Zero, Color.Black);
                _spriteBatch.DrawString(font, "Light Color: " + LightColor.ToString(), new Vector2(0, 15), Color.Black);
                _spriteBatch.DrawString(font, "Specular Intensity: " + SpecularIntensity.ToString(), new Vector2(0, 30), Color.Black);
                _spriteBatch.DrawString(font, "Diffuse Intensity" + LightIntensity.ToString(), new Vector2(0, 45), Color.Black);
                _spriteBatch.DrawString(font, "Shininess: " + Shininess.ToString(), new Vector2(0, 60), Color.Black);

                switch (currentTechnique) {
                    case 0:
                        _spriteBatch.DrawString(font, "Current Shader: Gouraud", new Vector2(300, 0), Color.Black);
                        break;
                    case 1:
                        _spriteBatch.DrawString(font, "Current Shader: PhongPixel", new Vector2(300, 0), Color.Black);
                        break;
                    case 2:
                        _spriteBatch.DrawString(font, "Current Shader: PhongBlinn", new Vector2(300, 0), Color.Black);
                        break;
                    case 3:
                        _spriteBatch.DrawString(font, "Current Shader: Schlick", new Vector2(300, 0), Color.Black);
                        break;
                    case 4:
                        _spriteBatch.DrawString(font, "Current Shader: Toon", new Vector2(300, 0), Color.Black);
                        break;
                    case 5:
                        _spriteBatch.DrawString(font, "Current Shader: Half-Life", new Vector2(300, 0), Color.Black);
                        break;
                    default:
                        break;
                }
            }
            if(showControls) {
                _spriteBatch.DrawString(font, "Arrow Keys: Rotate Light", new Vector2(0, 300), Color.Black);
                _spriteBatch.DrawString(font, "1-5: Choose Model", new Vector2(0, 315), Color.Black);
                _spriteBatch.DrawString(font, "F1-F6: Choose Shader", new Vector2(0, 330), Color.Black);
                _spriteBatch.DrawString(font, "L/R/G/B: Increase Light Values", new Vector2(0, 345), Color.Black);
                _spriteBatch.DrawString(font, "Shift + L/R/G/B: Decrease Light Values", new Vector2(0, 360), Color.Black);
                _spriteBatch.DrawString(font, "+/-: Increase/Decrease Specular Intensity", new Vector2(0, 375), Color.Black);
                _spriteBatch.DrawString(font, "Shift +/-: Increase Shininess", new Vector2(0, 390), Color.Black);
                _spriteBatch.DrawString(font, "?: Show Controls", new Vector2(0, 405), Color.Black);
                _spriteBatch.DrawString(font, "H: Show Debug", new Vector2(0, 420), Color.Black);
            }
            _spriteBatch.End();


            effect.CurrentTechnique = effect.Techniques[currentTechnique];
            foreach (EffectPass pass in effect.CurrentTechnique.Passes) {
                foreach (ModelMesh mesh in CurrentModel.Meshes) {
                    Matrix worldInverseTranspose = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));

                    effect.Parameters["View"].SetValue(View);
                    effect.Parameters["Projection"].SetValue(Projection);
                    effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                    effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);
                    effect.Parameters["AmbientColor"].SetValue(new Vector4(0.1f, 0.1f, 0.1f, 1));
                    effect.Parameters["DiffuseColor"].SetValue(new Vector4(1, 0, 0, 1));
                    effect.Parameters["SpecularColor"].SetValue(LightColor);
                    effect.Parameters["AmbientIntensity"].SetValue(1);
                    effect.Parameters["DiffuseIntensity"].SetValue(LightIntensity);
                    effect.Parameters["SpecularIntensity"].SetValue(SpecularIntensity);
                    effect.Parameters["Shininess"].SetValue(Shininess);
                    effect.Parameters["CameraPos"].SetValue(CameraPos);
                    effect.Parameters["LightPos"].SetValue(LightPos);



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