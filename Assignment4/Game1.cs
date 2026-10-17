using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SimpleEngine;

namespace Assignment4 {

    enum EmitterShape {
        Point, Square, Curve, Ring
    }

    enum Physics {
        Basic, Medium, Advanced
    }
    public class Game1 : Game {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        SpriteFont font;

        ParticleManager particleManager;
        System.Random random;

        Effect particleEffect, simpleEffect;
        bool hasTexture = false;
        Model plane;
        Texture2D fireTex, waterTex, smokeTex, currentTex;
        EmitterShape emitterShape = EmitterShape.Square;
        Physics physics = Physics.Basic;
        Vector3 particlePosition;

        Matrix world = Matrix.Identity;
        Matrix view = Matrix.CreateLookAt(
            new Vector3(0, 0, 20),
            new Vector3(0, 0, 0),
            Vector3.UnitY);
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(
            MathHelper.ToRadians(45),
            800f / 600f,
            0.1f,
            100f);

        float angle = 0;
        float angle2 = 0;
        float angleL = 0;
        float angleL2 = 0;
        float distance = 20;
        float gravity = -3;
        float lifespan = 1;
        float friction = 0.7f;
        bool showHud = true;
        Vector3 ground, wind, initialVelocity;
        MouseState preMouse;
        Vector3 cameraPosition, cameraTarget, lightPosition;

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
            font = Content.Load<SpriteFont>("Font");

            particleEffect = Content.Load<Effect>("ParticleShader");
            simpleEffect = Content.Load<Effect>("SimpleShading");
            fireTex = Content.Load<Texture2D>("fire");
            fireTex.Name = "Fire";
            smokeTex = Content.Load<Texture2D>("smoke");
            smokeTex.Name = "Smoke";
            waterTex = Content.Load<Texture2D>("water");
            waterTex.Name = "Water";
            plane = Content.Load<Model>("Plane(1)");
            random = new System.Random();
            particleManager = new ParticleManager(GraphicsDevice, 1000);
            particlePosition = new Vector3(0, 0, 0);
            lightPosition = new Vector3(0, 10, 10);
            ground = new Vector3(0, -5, 0);
            wind = new Vector3();
            initialVelocity = new Vector3(0, 5, 0);
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime) {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();


            if(Keyboard.GetState().IsKeyDown(Keys.D1)) {
                hasTexture = false;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D2)) {
                currentTex = smokeTex;
                hasTexture = true;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D3)) {
                currentTex = waterTex;
                hasTexture = true;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D4)) {
                currentTex = fireTex;
                hasTexture = true;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.OemQuestion)) {
                showHud = false;
            } else {
                showHud = true;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.LeftShift) || Keyboard.GetState().IsKeyDown(Keys.RightShift)) {
                if (Keyboard.GetState().IsKeyDown(Keys.G)) {
                    gravity -= 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.Z)) {
                    initialVelocity.X -= 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.X)) {
                    initialVelocity.Y -= 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.C)) {
                    initialVelocity.Z -= 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.L)) {
                    lifespan -= 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.F)) {
                    friction *= 0.99f;
                }
            }
            else {
                if (Keyboard.GetState().IsKeyDown(Keys.G)) {
                    gravity += 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.Z)) {
                    initialVelocity.X += 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.X)) {
                    initialVelocity.Y += 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.C)) {
                    initialVelocity.Z += 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.L)) {
                    lifespan += 0.1f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.F)) {
                    friction *= 1.01f;
                }
            }

            if (Keyboard.GetState().IsKeyDown(Keys.S)) {
                gravity = -3;
                initialVelocity = new Vector3(0, 5, 0);
                lifespan = 1;
                friction = 0.7f;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.F1)) {
                physics = Physics.Basic;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F2)) {
                physics = Physics.Medium;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F3)) {
                physics = Physics.Advanced;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.F4)) {
                emitterShape = EmitterShape.Point;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F5)) {
                emitterShape = EmitterShape.Square;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F6)) {
                emitterShape = EmitterShape.Curve;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F7)) {
                emitterShape = EmitterShape.Ring;
            }

            Window.Title = emitterShape.ToString();

            //if (Keyboard.GetState().IsKeyDown(Keys.P)) {
            switch(physics) {
                case Physics.Basic:
                    FountainBasic(gameTime);
                    break;
                case Physics.Medium:
                    FountainMedium(gameTime);
                    break;
                case Physics.Advanced:
                    FountainAdvanced(gameTime);
                    break;
            }

            //}
            particleManager.Update(gameTime.ElapsedGameTime.Milliseconds * 0.001f);

            if (Mouse.GetState().LeftButton == ButtonState.Pressed) {
                angle -= (Mouse.GetState().X - preMouse.X) / 100f;
                angle2 += (Mouse.GetState().Y - preMouse.Y) / 100f;
            }
            if (Mouse.GetState().RightButton == ButtonState.Pressed) {
                distance += (Mouse.GetState().X - preMouse.X) / 100f;
            }

            if (Mouse.GetState().MiddleButton == ButtonState.Pressed) {
                Vector3 ViewRight = Vector3.Transform(Vector3.UnitX,
                    Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
                Vector3 ViewUp = Vector3.Transform(Vector3.UnitY,
                    Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
                cameraTarget -= ViewRight * (Mouse.GetState().X - preMouse.X) / 10f;
                cameraTarget += ViewUp * (Mouse.GetState().Y - preMouse.Y) / 10f;
            }
            preMouse = Mouse.GetState();
            cameraPosition = Vector3.Transform(new Vector3(0, 0, distance),
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle) * Matrix.CreateTranslation(cameraTarget));
            view = Matrix.CreateLookAt(
                cameraPosition,
                cameraTarget,
                Vector3.Transform(Vector3.UnitY, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle)));

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            GraphicsDevice.BlendState = BlendState.AlphaBlend;
            GraphicsDevice.DepthStencilState = new DepthStencilState();
            plane.Draw(Matrix.CreateTranslation(ground), view, projection);

            GraphicsDevice.DepthStencilState = DepthStencilState.DepthRead;
            GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            Matrix inverseCamera = Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle);
            particleEffect.Parameters["Texture"].SetValue(currentTex);
            particleEffect.Parameters["InverseCamera"].SetValue(inverseCamera);
            particleEffect.Parameters["World"].SetValue(world);
            particleEffect.Parameters["View"].SetValue(view);
            particleEffect.Parameters["Projection"].SetValue(projection);

            if (hasTexture) {
                particleEffect.CurrentTechnique = particleEffect.Techniques[0];
                particleEffect.CurrentTechnique.Passes[0].Apply();
            } else {
                particleEffect.CurrentTechnique = particleEffect.Techniques[1];
                particleEffect.CurrentTechnique.Passes[0].Apply();
                particleEffect.Parameters["AmbientColor"].SetValue(Vector3.One);
                particleEffect.Parameters["DiffuseColor"].SetValue(Vector3.One);
                particleEffect.Parameters["lightPosition"].SetValue(lightPosition);
                particleEffect.Parameters["cameraPosition"].SetValue(cameraPosition);
                particleEffect.Parameters["SpecularColor"].SetValue(Vector3.One);
                particleEffect.Parameters["Shininess"].SetValue(20f);
            }

            particleManager.Draw(GraphicsDevice);

            GraphicsDevice.RasterizerState = RasterizerState.CullNone;

            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, "?: Show HUD", new Vector2(0, 0), Color.White);
            if (showHud) {
                _spriteBatch.DrawString(font, "Texture(1-4): " + (hasTexture ? currentTex.Name : "None"), new Vector2(0, 15), Color.White);
                _spriteBatch.DrawString(font, "Physics(F1-F3): " + physics.ToString(), new Vector2(0, 30), Color.White);
                _spriteBatch.DrawString(font, "Emitter Shape(F4-F7): " + emitterShape.ToString(), new Vector2(0, 45), Color.White);
                _spriteBatch.DrawString(font, "Lifespan: " + lifespan, new Vector2(0, 60), Color.White);
                _spriteBatch.DrawString(font, "Gravity: " + gravity, new Vector2(0, 75), Color.White);
                _spriteBatch.DrawString(font, "Initial Velocity: " + initialVelocity.ToString(), new Vector2(0, 90), Color.White);
                _spriteBatch.DrawString(font, "Friction: " + friction.ToString(), new Vector2(0, 100), Color.White);

                _spriteBatch.DrawString(font, "G/g: Gravity", new Vector2(0, 110), Color.White);
                _spriteBatch.DrawString(font, "L/l: Lifespan", new Vector2(0, 125), Color.White);
                _spriteBatch.DrawString(font, "Z/z: Initial Velocity X", new Vector2(0, 140), Color.White);
                _spriteBatch.DrawString(font, "X/x: Initial Velocity Y", new Vector2(0, 155), Color.White);
                _spriteBatch.DrawString(font, "C/c: Initial Velocity Z", new Vector2(0, 170), Color.White);
                _spriteBatch.DrawString(font, "F/f: Friction", new Vector2(0, 185), Color.White);
                _spriteBatch.DrawString(font, "S: Reset", new Vector2(0, 200), Color.White);
            } 
            _spriteBatch.End();


                base.Draw(gameTime);
        }
        private void FountainBasic(GameTime time) {
            Vector3 startPos = Emitter(time);
            Particle particle = particleManager.getNext();
            particle.Position = startPos;
            particle.Velocity = startPos + initialVelocity;//new Vector3(5 * (float)Math.Cos(time.TotalGameTime.TotalMilliseconds), 5 * (float)Math.Sin(time.TotalGameTime.TotalMilliseconds), 0);
            particle.Acceleration = new Vector3(0, 0, 0);
            particle.MaxAge = lifespan;
            particle.Init();

        }

        private void FountainMedium(GameTime time) {
            Vector3 startPos = Emitter(time);
            Vector3 randomVelocity = initialVelocity.Length() * new Vector3((float)random.NextDouble() * 2 - 1, (float)random.NextDouble(), (float)random.NextDouble() * 2 - 1);
            Particle particle = particleManager.getNext();
            particle.Position = startPos;
            particle.Velocity = startPos + randomVelocity + initialVelocity;//new Vector3(5 * (float)Math.Cos(time.TotalGameTime.TotalMilliseconds), 5 * (float)Math.Sin(time.TotalGameTime.TotalMilliseconds), 0);
            particle.Acceleration = new Vector3(0, gravity, 0);
            particle.MaxAge = lifespan;
            particle.Init();
        }

        private void FountainAdvanced(GameTime time) {
            Vector3 startPos = Emitter(time);
            Particle particle = particleManager.getNext();
            particle.Position = startPos;
            particle.Velocity = startPos + initialVelocity + wind;//new Vector3(5 * (float)Math.Cos(time.TotalGameTime.TotalMilliseconds), 5 * (float)Math.Sin(time.TotalGameTime.TotalMilliseconds), 0);
            particle.Acceleration = new Vector3(0, gravity, 0);
            particle.MaxAge = lifespan;
            particle.enableCollision = true;
            particle.collider = ground;
            particle.friction = friction;
            particle.Init();
        }

        private Vector3 Emitter(GameTime time) {
            float x, z;
            switch(emitterShape) {
                case EmitterShape.Point:
                    return new Vector3(0, 0, 0);
                case EmitterShape.Square:
                    x = (float)Math.Cos(time.TotalGameTime.TotalMilliseconds);
                    z = (float)Math.Sin(time.TotalGameTime.TotalMilliseconds);
                    x = Math.Sign(x) * x * x;
                    z = Math.Sign(z) * z * z;
                    return new Vector3(x, 0, z);
                case EmitterShape.Curve:
                    return new Vector3((float)Math.Cos(time.TotalGameTime.TotalMilliseconds * 0.005f), 0, 0);
                case EmitterShape.Ring:
                    x = (float)Math.Cos(time.TotalGameTime.TotalMilliseconds);
                    z = (float)Math.Sin(time.TotalGameTime.TotalMilliseconds);
                    return new Vector3(x, 0, z);
                default:
                    return new Vector3(0, 0, 0);
            }
        }
    }

}
