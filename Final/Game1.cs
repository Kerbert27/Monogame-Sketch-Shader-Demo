
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SimpleEngine;

namespace Final {


    
    public class Game1 : Game {
        
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        RenderPipeline RenderPipeline;
        SpriteFont font;
        Effect effect, depthEffect, edgeEffect, sketchEffect, shadowEffect;
        KeyboardState previousState;
        Matrix view = Matrix.CreateLookAt(
            new Vector3(0, 0, 20),
            new Vector3(0, 0, 0),
            Vector3.UnitY);
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(
            MathHelper.ToRadians(45),
            800f / 600f,
            0.1f,
            100f);
        Vector3 cameraPosition, cameraTarget, lightPosition;
        Matrix lightView, lightProjection;
        float angle = 0;
        float angle2 = 0;
        float angleL = 0;
        float angleL2 = 0;
        float distance = 20;
        MouseState preMouse;
        Model[] models = new Model[2];
        Model sphere;
        EdgePass edgePass;
        SketchPass sketchPass;
        ShadowPass shadowPass;
        RenderTarget2D renderTargetNormal, renderTargetWorld, renderTargetShadows, outputRenderTarget;
        Texture2D depthMap, edgeMap, worldMap, shadowMap;
        Texture2D hatchLight, hatchDark;
        Texture2D noise;
        UIElement[] uIElements;
        Random random;
        float normalThreshold = 0.1f;
        float depthThreshold = 0.002f;
        float maxDepth = 90;
        float minDepth = -10;
        float control1 = 0.005f, control2 = 0.01f;
        int currentModel = 0;
        int frame = 0;

        public Game1() {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;
            _graphics.PreferredBackBufferWidth = 1080;
            _graphics.PreferredBackBufferHeight = 720;
            _graphics.ApplyChanges();
            IsFixedTimeStep = true;
        }

        protected override void Initialize() {

            
            base.Initialize();
        }


        protected override void LoadContent() {
            font = Content.Load<SpriteFont>("font");
            depthEffect = Content.Load<Effect>("DepthAndNormal");
            edgeEffect = Content.Load<Effect>("EdgeMap");
            sketchEffect = Content.Load<Effect>("Sketch");
            shadowEffect = Content.Load<Effect>("shadowMap");
            models[0] = Content.Load<Model>("objects");
            models[1] = Content.Load<Model>("bunnyUV");
            sphere = Content.Load<Model>("Sphere");
            noise = Content.Load<Texture2D>("noise");
            hatchLight = Content.Load<Texture2D>("hatchbrightest");
            hatchDark = Content.Load<Texture2D>("hatchdarkest");

            _spriteBatch = new SpriteBatch(GraphicsDevice);
            RenderPipeline = new RenderPipeline(GraphicsDevice, _spriteBatch);

            edgePass = new EdgePass(edgeEffect, depthMap, normalThreshold, depthThreshold);
            sketchPass = new SketchPass(sketchEffect, depthMap, noise);
            shadowPass = new ShadowPass(shadowEffect, hatchLight, hatchDark, depthMap, noise);

            renderTargetNormal = RenderPipeline.InitRenderTarget();
            renderTargetShadows = RenderPipeline.InitRenderTarget();
            renderTargetWorld = RenderPipeline.InitRenderTarget(SurfaceFormat.Vector4);
            outputRenderTarget = null;
            
            random = new Random();

            UIElement.Initialize(_spriteBatch, font);
            uIElements = UIElement.CreateElementRow(9, 100, 10);
            uIElements[0].Text = "Opacity";
            uIElements[0].value = 0.9f;
            uIElements[0].increment = 0.01f;
            uIElements[1].Text = "Detail";
            uIElements[1].value = 4f;
            uIElements[1].increment = 0.1f;
            uIElements[2].Text = "Max Depth";
            uIElements[2].value = 40f;
            uIElements[3].Text = "Min Depth";
            uIElements[3].value = -40f;
            uIElements[4].Text = "Light Intensity";
            uIElements[4].value = 2f;
            uIElements[4].increment = 0.01f;
            uIElements[5].Text = "Edge Width";
            uIElements[5].value = 1f;
            uIElements[5].increment = 0.1f;
            uIElements[6].Text = "Frame Rate";
            uIElements[6].value = 24f;
            uIElements[6].increment = 1f;
            uIElements[7].Text = "Control Matrix";
            uIElements[7].value = new Vector4(0.001f, 0, 0, 0.001f);
            uIElements[8].Text = "Light Distance";
            uIElements[8].value = 10f;
            uIElements[8].increment = 0.1f;


            

            uIElements[0].isHighlighted = true;
        }

        protected override void Update(GameTime gameTime) {
            uIElements[UIElement.currentElementIndex].Update();

            

            if (Keyboard.GetState().IsKeyDown(Keys.D1)) {
                outputRenderTarget = null;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D2)) {
                outputRenderTarget = edgePass.output;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D3)) {
                outputRenderTarget = sketchPass.output;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D4)) {
                outputRenderTarget = renderTargetShadows;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.D5)) {
                outputRenderTarget = renderTargetNormal;
            }
            if(Keyboard.GetState().IsKeyDown(Keys.F1)) {
                currentModel = 0;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F2)) {
                currentModel = 1;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Tab) && !previousState.IsKeyDown(Keys.Tab)) {
                uIElements[UIElement.currentElementIndex].isHighlighted = false;
                UIElement.currentElementIndex = (UIElement.currentElementIndex + 1) % uIElements.Length;
                uIElements[UIElement.currentElementIndex].isHighlighted = true;
            }


            if (Keyboard.GetState().IsKeyDown(Keys.A)) angleL += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.D)) angleL -= 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.W)) angleL2 += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.S)) angleL2 -= 0.02f;

            if (Mouse.GetState().LeftButton == ButtonState.Pressed) {
                angle -= (Mouse.GetState().X - preMouse.X) / 100f;
                angle2 += (Mouse.GetState().Y - preMouse.Y) / 100f;
            }
            if (Mouse.GetState().RightButton == ButtonState.Pressed) {
                distance += (Mouse.GetState().X - preMouse.X) / 10f;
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
            lightPosition = Vector3.Transform(
                new Vector3(0, 0, (float)uIElements[8].value),
                Matrix.CreateRotationX(angleL2) * Matrix.CreateRotationY(angleL));            
            lightView = Matrix.CreateLookAt(
                lightPosition,
                Vector3.Zero,
                Vector3.Up);
            lightProjection =
            Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, 1f, 1f, 100f);
            cameraPosition = Vector3.Transform(new Vector3(0, 0, distance), Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle) * Matrix.CreateTranslation(cameraTarget));
            view = Matrix.CreateLookAt(
                cameraPosition,
                cameraTarget,
                Vector3.Transform(Vector3.UnitY, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle)));

            previousState = Keyboard.GetState();
            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime) {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = DepthStencilState.Default;
           

            DrawDepthAndNormalMap();
            DrawCastShadowsMap();
            DrawWorldMap();


            edgePass.depthMap = depthMap;
            edgePass.depthThreshold = depthThreshold;
            edgePass.edgeWidth = (int)(float)uIElements[5].value;

            if(frame >=  (100 / (float)uIElements[6].value)) {
                frame = 0;
                sketchPass.angle = (sketchPass.angle + 0.1f) % 360;
            }

            
            RenderPipeline.AddPass(edgePass);

            sketchPass.depthMap = depthMap;
            sketchPass.control = (Vector4)uIElements[7].value;
            sketchPass.color = Color.Black.ToVector4();
            RenderPipeline.AddPass(sketchPass);

            sketchPass.color = Color.Black.ToVector4();
            sketchPass.control = -(Vector4)uIElements[7].value;

            RenderPipeline.AddPass(sketchPass, 1, (Texture2D)edgePass.output);
            RenderPipeline.AddPass(sketchPass, 1, (Texture2D)edgePass.output);

            shadowPass.lightPosition = lightPosition;
            shadowPass.depthMap = depthMap;
            shadowPass.worldMap = worldMap;
            shadowPass.CastShadowMap = shadowMap;
            shadowPass.control = (Vector4)uIElements[7].value;
            shadowPass.angle = sketchPass.angle;
            shadowPass.detail = (float)uIElements[1].value;
            shadowPass.shadowOpacity = (float)uIElements[0].value;
            shadowPass.lightIntensity = (float)uIElements[4].value;
            shadowPass.a1 = angleL2;
            shadowPass.a2 = angleL;
            shadowPass.View = lightView;
            shadowPass.Projection = lightProjection;
            GraphicsDevice.BlendState = BlendState.AlphaBlend;
            RenderPipeline.AddPass(shadowPass);



            RenderPipeline.Render(outputRenderTarget);

            //sphere.Draw(Matrix.CreateTranslation(lightPosition), view, projection);

            UIElement.DrawElements(uIElements);

            frame++;

            base.Draw(gameTime);
        }
        private void DrawWorldMap() {
            GraphicsDevice.SetRenderTarget(renderTargetWorld);
            GraphicsDevice.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Color.Black, 1.0f, 0);
            effect = depthEffect;
            effect.CurrentTechnique = effect.Techniques[2];

            foreach (EffectPass pass in effect.CurrentTechnique.Passes) {
                foreach (ModelMesh mesh in models[currentModel].Meshes) {
                    foreach (ModelMeshPart part in mesh.MeshParts) {
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);
                        effect.Parameters["cameraPosition"].SetValue(cameraPosition);
                        effect.Parameters["cameraForward"].SetValue(Vector3.Normalize(Vector3.Subtract(cameraPosition, cameraTarget)));
                        Matrix worldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));
                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);
                        effect.Parameters["maxDepth"].SetValue(maxDepth);
                        effect.Parameters["minDepth"].SetValue(minDepth);
                        pass.Apply();
                        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
                        GraphicsDevice.Indices = part.IndexBuffer;
                        GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList,
                        part.VertexOffset, part.StartIndex, part.PrimitiveCount);
                    }
                }
            }
            worldMap = (Texture2D)renderTargetWorld;
        }
        private void DrawCastShadowsMap() {
            GraphicsDevice.SetRenderTarget(renderTargetShadows);
            GraphicsDevice.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Color.Black, 1.0f, 0);
            effect = depthEffect;
            effect.CurrentTechnique = effect.Techniques[3];

            foreach (EffectPass pass in effect.CurrentTechnique.Passes) {
                foreach (ModelMesh mesh in models[currentModel].Meshes) {
                    foreach (ModelMeshPart part in mesh.MeshParts) {

                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);
                        Matrix worldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));
                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);
                        effect.Parameters["LightViewMatrix"].SetValue(lightView);
                        effect.Parameters["LightProjectionMatrix"].SetValue(lightProjection);
                        pass.Apply();
                        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
                        GraphicsDevice.Indices = part.IndexBuffer;
                        GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList,
                        part.VertexOffset, part.StartIndex, part.PrimitiveCount);
                    }
                }
            }
            shadowMap = (Texture2D)renderTargetShadows;
        }



        private void DrawDepthAndNormalMap() {
            GraphicsDevice.SetRenderTarget(renderTargetNormal);
            GraphicsDevice.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Color.Black, 1.0f, 0);
            effect = depthEffect;
            effect.CurrentTechnique = effect.Techniques[0];

            foreach (EffectPass pass in effect.CurrentTechnique.Passes) {
                foreach (ModelMesh mesh in models[currentModel].Meshes) {
                    foreach (ModelMeshPart part in mesh.MeshParts) {

                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);
                        effect.Parameters["cameraPosition"].SetValue(cameraPosition);
                        effect.Parameters["cameraForward"].SetValue(Vector3.Normalize(Vector3.Subtract(cameraPosition, cameraTarget)));
                        Matrix worldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));
                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);
                        effect.Parameters["maxDepth"].SetValue((float)uIElements[2].value);
                        effect.Parameters["minDepth"].SetValue((float)uIElements[3].value);
                        pass.Apply();
                        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
                        GraphicsDevice.Indices = part.IndexBuffer;
                        GraphicsDevice.DrawIndexedPrimitives(PrimitiveType.TriangleList,
                        part.VertexOffset, part.StartIndex, part.PrimitiveCount);
                    }
                }
            }
            depthMap = (Texture2D)renderTargetNormal;
            
        }
    }
}
