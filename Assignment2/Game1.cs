
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SimpleEngine;

namespace Assignment2 {
    public class Game1 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        SpriteFont font;

        Model Box, Sphere, Teapot, Bunny, Torus, Helicopter, CurrentModel;
        Texture2D helicopterTexture;
        Effect effect;
        Skybox testSkybox, officeSkybox, daySkybox, customSkybox, currentSkybox;
        Matrix View, Projection;
        Vector3 CameraPos, LightPos;
        Vector4 LightColor;
        float LightIntensity, SpecularIntensity, Shininess;
        MouseState previousMouseState;
        KeyboardState previousKeyboardState;
        float angleX, angleY, distance, transX, transY, lightAngleZ, lightAngleX;
        float Reflectivity, fresnelBias, fresnelPower, fresnelScale;
        Vector3 etaRatio;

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
            Bunny = Content.Load<Model>("bunnyUV");
            Torus = Content.Load<Model>("Torus");
            Helicopter = Content.Load<Model>("Helicopter");
            CurrentModel = Helicopter;

            string[] testTextures = { "test_posx", "test_negx", "test_posy", "test_negy", "test_posz", "test_negz" };
            string[] officeTextures = { "nvlobby_new_posx", "nvlobby_new_negx", "nvlobby_new_posy", "nvlobby_new_negy", "nvlobby_new_posz", "nvlobby_new_negz" };
            string[] dayTextures = { "hills_posx", "hills_negx", "hills_posy", "hills_negy", "hills_posz", "hills_negz" };
            string[] customTextures = { "px", "nx", "py", "ny", "pz", "nz" };

            helicopterTexture = Content.Load<Texture2D>("HelicopterTexture");

            testSkybox = new Skybox(testTextures, Content, GraphicsDevice);
            officeSkybox = new Skybox(officeTextures, Content, GraphicsDevice);
            daySkybox = new Skybox(dayTextures, Content, GraphicsDevice);
            customSkybox = new Skybox(customTextures, Content, GraphicsDevice);

            currentSkybox = testSkybox;

            currentTechnique = 6;

            LightPos = new Vector3(0, 10, 0);

            LightColor = Vector4.One;
            LightIntensity = 1;
            SpecularIntensity = 1;
            Shininess = 20f;
            lightAngleX = 0;
            lightAngleZ = 0;

            distance = 10;

            Reflectivity = 0.5f;
            etaRatio = 0.5f * Vector3.One;
            fresnelBias = 0;
            fresnelPower = 2;
            fresnelScale = 2;


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime) {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            float xOffset = 0, yOffset = 0;

            if (Keyboard.GetState().IsKeyDown(Keys.OemQuestion) && !previousKeyboardState.IsKeyDown(Keys.OemQuestion)) {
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
            if (Keyboard.GetState().IsKeyDown(Keys.D6)) {
                CurrentModel = Helicopter;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D7)) {
                currentSkybox = testSkybox;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D8)) {
                currentSkybox = officeSkybox;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D9)) {
                currentSkybox = daySkybox;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D0)) {
                currentSkybox = customSkybox;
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
            if (Keyboard.GetState().IsKeyDown(Keys.F7)) {
                currentTechnique = 6;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F8)) {
                currentTechnique = 7;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F9)) {
                currentTechnique = 8;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F10)) {
                currentTechnique = 9;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.LeftShift) || Keyboard.GetState().IsKeyDown(Keys.RightShift)) {
                if (Keyboard.GetState().IsKeyDown(Keys.Q)) {
                    fresnelBias -= 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.W)) {
                    fresnelPower -= 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.E)) {
                    fresnelScale -= 0.01f;
                }
            }
            else {
                if (Keyboard.GetState().IsKeyDown(Keys.Q)) {
                    fresnelBias += 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.W)) {
                    fresnelPower += 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.E)) {
                    fresnelScale += 0.01f;
                }
            }



            if (Keyboard.GetState().IsKeyDown(Keys.LeftShift) || Keyboard.GetState().IsKeyDown(Keys.RightShift)) {
                if (Keyboard.GetState().IsKeyDown(Keys.R)) {
                    etaRatio.X -= 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.G)) {
                    etaRatio.Y -= 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.B)) {
                    etaRatio.Z -= 0.01f;
                }
            }
            else {
                if (Keyboard.GetState().IsKeyDown(Keys.R)) {
                    etaRatio.X += 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.G)) {
                    etaRatio.Y += 0.01f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.B)) {
                    etaRatio.Z += 0.01f;
                }
            }

            if (Keyboard.GetState().IsKeyDown(Keys.LeftControl)) {
                if (Keyboard.GetState().IsKeyDown(Keys.OemPlus)) {
                    Shininess += 1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.OemMinus)) {
                    Shininess = MathHelper.Max(0, Shininess - 1f);
                }
            }
            else {
                if (Keyboard.GetState().IsKeyDown(Keys.OemPlus)) {
                    Reflectivity = MathHelper.Min(1, Reflectivity + 0.01f);
                }
                if (Keyboard.GetState().IsKeyDown(Keys.OemMinus)) {
                    Reflectivity = MathHelper.Max(0, Reflectivity - 0.01f);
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
            if (Mouse.GetState().MiddleButton == ButtonState.Pressed && previousMouseState.MiddleButton == ButtonState.Pressed) {
                xOffset = Mouse.GetState().X - previousMouseState.X;
                yOffset = Mouse.GetState().Y - previousMouseState.Y;
            }

            angleX += 0.01f * xOffset;
            angleY += 0.01f * yOffset;

            transX += 0.01f * xOffset;
            transY += 0.01f * yOffset;


            CameraPos = Vector3.Transform(new Vector3(transX, transY, distance), Matrix.CreateRotationY(-angleX) * Matrix.CreateRotationX(-angleY));

            View = Matrix.CreateLookAt(CameraPos, Vector3.Zero, Vector3.Transform(Vector3.Up, Matrix.CreateRotationY(-angleX) * Matrix.CreateRotationX(-angleY)));
            Projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, GraphicsDevice.Viewport.AspectRatio, 0.1f, 100f);



            previousMouseState = Mouse.GetState();
            previousKeyboardState = Keyboard.GetState();



            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            currentSkybox.Draw(View, Projection, CameraPos);
            GraphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;

            _spriteBatch.Begin();
            if (showDebug) {
                Vector3 fresnel = new Vector3(fresnelBias, fresnelPower, fresnelScale);
                _spriteBatch.DrawString(font, "Reflectivity: " + Reflectivity.ToString(), Vector2.Zero, Color.Black);
                _spriteBatch.DrawString(font, "ETA Ratio: " + etaRatio.ToString(), new Vector2(0, 15), Color.Black);
                _spriteBatch.DrawString(font, "Fresnel Bias/Power/Scale: " + fresnel.ToString(), new Vector2(0, 30), Color.Black);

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
                    case 6:
                        _spriteBatch.DrawString(font, "Current Shader: Reflection", new Vector2(300, 0), Color.Black);
                        break;
                    case 7:
                        _spriteBatch.DrawString(font, "Current Shader: Refraction", new Vector2(300, 0), Color.Black);
                        break;
                    case 8:
                        _spriteBatch.DrawString(font, "Current Shader: Fresnel", new Vector2(300, 0), Color.Black);
                        break;
                    default:
                        break;
                }
            }
            if (showControls) {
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
                    effect.Parameters["Reflectivity"].SetValue(Reflectivity);
                    effect.Parameters["skyboxTexture"].SetValue(currentSkybox.skyBoxTexture);
                    effect.Parameters["decalMap"].SetValue(helicopterTexture);
                    effect.Parameters["eta"].SetValue(etaRatio);
                    effect.Parameters["fresnelBias"].SetValue(fresnelBias);
                    effect.Parameters["fresnelPower"].SetValue(fresnelPower);
                    effect.Parameters["fresnelScale"].SetValue(fresnelScale);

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