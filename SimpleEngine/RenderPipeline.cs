using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SimpleEngine {

    public struct RenderContext {
        public GraphicsDevice gpu;
        public RenderTarget2D previousPass;
        public Texture2D inputTexture;
        public int passIndex;
    };

    public interface IRenderPass {
        Effect effect { get; }
        RenderTarget2D output { get; set; }
        void Apply(RenderContext context);

    }
    public class RenderPipeline {
        private VertexPositionTexture[] vertices = {
            new VertexPositionTexture(new Vector3(1, 1, 0), new Vector2(1, 0)),
            new VertexPositionTexture(new Vector3(1, -1, 0), new Vector2(1, 1)),
            new VertexPositionTexture(new Vector3(-1, -1, 0), new Vector2(0, 1)),
            new VertexPositionTexture(new Vector3(-1, 1, 0), new Vector2(0, 0)),
            new VertexPositionTexture(new Vector3(1, 1, 0), new Vector2(1, 0)),
            new VertexPositionTexture(new Vector3(-1, -1, 0), new Vector2(0, 1))
        };
        public static GraphicsDevice gpu { get; set; }

        RenderTarget2D bufferA, bufferB;
        RenderContext context;
        private bool flip = false;
        public RenderTarget2D CurrentOutput => flip ? bufferB : bufferA;
        public int PassIndex { get; private set; }
        public RenderPipeline(GraphicsDevice _gpu, SpriteBatch _sb) {
            gpu = _gpu;
            spriteBatch = _sb;
            context = new RenderContext {
                gpu = gpu,
                previousPass = InitRenderTarget()
            };

            bufferA = InitRenderTarget();

            bufferB = InitRenderTarget();
        }

        public void AddPass(IRenderPass pass, int passIndex = 0, Texture2D inputTex = null) {
            RenderTarget2D input = flip ? bufferB : bufferA;
            RenderTarget2D output = flip ? bufferA : bufferB;

            gpu.SetRenderTarget(output);
            gpu.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Color.Black, 1.0f, 0);

            context.passIndex = passIndex;
            context.inputTexture = inputTex;
           
            pass.Apply(context);
            
            gpu.DrawUserPrimitives<VertexPositionTexture>(PrimitiveType.TriangleList, vertices, 0, vertices.Length / 3);

            CopyRenderTarget(output, context.previousPass);

            RenderPipeline.CopyRenderTarget(output, pass.output);

            flip = !flip;
        }

        public void Render(RenderTarget2D target = null) {
            if (target == null)
                target = CurrentOutput;
            gpu.SetRenderTarget(null);
            spriteBatch.Begin();
            spriteBatch.Draw((Texture2D)target, new Vector2(0, 0), null, Color.White, 0,
            new Vector2(0, 0), 1f, SpriteEffects.None, 1);
            spriteBatch.End();
        }

        static RenderTarget2D newRT;
        static SpriteBatch spriteBatch;
        public static RenderTarget2D InitRenderTarget(SurfaceFormat format = SurfaceFormat.Color) {
            PresentationParameters pp = gpu.PresentationParameters;

            newRT = new RenderTarget2D(gpu, pp.BackBufferWidth, pp.BackBufferHeight, false, format, DepthFormat.Depth24);

            return newRT;
        }

        public static void CopyRenderTarget(RenderTarget2D source, RenderTarget2D dest) {
            gpu.SetRenderTarget(dest);
            gpu.Clear(ClearOptions.Target | ClearOptions.DepthBuffer, Color.Black, 1.0f, 0);

            spriteBatch.Begin();
            spriteBatch.Draw(source, Vector2.Zero, Color.White);
            spriteBatch.End();

            gpu.SetRenderTarget(null);
        }
    }
}
