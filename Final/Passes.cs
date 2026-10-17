
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SimpleEngine;

namespace Final {
    class EdgePass : IRenderPass {

        public Effect effect { get; }
        public RenderTarget2D output { get; set; }
        public Texture2D depthMap;
        public float normalThreshold;
        public float depthThreshold;
        public int edgeWidth = 1;

        public EdgePass(Effect fx, Texture2D _depthMap, float n, float d) {
            effect = fx;
            depthMap = _depthMap;
            normalThreshold = n;
            depthThreshold = d;
            output = RenderPipeline.InitRenderTarget();
        }
        public void Apply(RenderContext context) {
            effect.CurrentTechnique = effect.Techniques[0];
            effect.Parameters["DepthAndNormalTexture"].SetValue(depthMap);
            effect.Parameters["edgeWidth"].SetValue(edgeWidth);
            effect.Parameters["windowDim"].SetValue(new Vector2(context.gpu.Viewport.Width, context.gpu.Viewport.Height));
            effect.CurrentTechnique.Passes[0].Apply();

        }
    }

    class SketchPass : IRenderPass {

        public Effect effect { get; }
        public RenderTarget2D output { get; set; }
        public Texture2D depthMap, noise, edgeMap;
        public Vector4 color;
        public int layers = 1;
        public Vector4 control;
        public float angle = 0;

        public SketchPass(Effect fx, Texture2D _depthMap, Texture2D _noise) {
            effect = fx;
            noise = _noise;
            depthMap = _depthMap;
            output = RenderPipeline.InitRenderTarget();
            color = Color.Black.ToVector4();
        }
        public void Apply(RenderContext context) {
            var m = new Matrix(
                control.X, control.Y, 0, 0,
                control.Z, control.W, 0, 0,
                0, 0, 1, 0,
                0, 0, 0, 1
            );
            effect.CurrentTechnique = effect.Techniques[context.passIndex];
            effect.Parameters["DepthAndNormalTexture"].SetValue(depthMap);
            effect.Parameters["EdgeTexture"].SetValue(context.passIndex == 0 ? context.previousPass : context.inputTexture);
            effect.Parameters["NoiseTexture"].SetValue(noise);
            effect.Parameters["UncertaintyMatrix"].SetValue(m);
            effect.Parameters["outlineColor"].SetValue(color);
            effect.Parameters["offset"].SetValue(new Vector2(angle, angle));
            effect.Parameters["PreviousPass"].SetValue(context.previousPass);
            effect.CurrentTechnique.Passes[0].Apply();
        }
    }

    class ShadowPass : IRenderPass {
        public Effect effect { get; }
        public RenderTarget2D output { get; set; }
        public Texture2D shadowTextureBright, shadowTextureDark, depthMap, worldMap, noise, CastShadowMap;
        public Vector3 lightPosition;
        public Vector3 shadowColor;
        public Vector3 lightColor;
        public Matrix View;
        public Matrix Projection;
        public Vector4 control;

        public float detail, angle = 0, a1, a2, shadowOpacity = 1f, lightIntensity = 1;


        public ShadowPass(Effect fx, Texture2D _shadowBright, Texture2D _shadowDark, Texture2D _depthMap, Texture2D _noise) {
            effect = fx;
            shadowTextureBright = _shadowBright;
            depthMap = _depthMap;
            shadowTextureDark = _shadowDark;
            noise = _noise;
            lightColor = Color.White.ToVector3();
            shadowColor = Color.Black.ToVector3();
            output = RenderPipeline.InitRenderTarget();
        }
        public void Apply(RenderContext context) {
            var m = new Matrix(
                    control.X, control.Y, 0, 0,
                    control.Z, control.W, 0, 0,
                    0, 0, 1, 0,
                    0, 0, 0, 1
                );
            Matrix worldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(Matrix.Identity));
            effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);
            effect.Parameters["WorldTexture"].SetValue(worldMap);
            effect.Parameters["DepthAndNormalTexture"].SetValue(depthMap);
            effect.Parameters["CastShadows"].SetValue(CastShadowMap);
            effect.Parameters["lightPos"].SetValue(lightPosition);
            effect.Parameters["lightColor"].SetValue(lightColor);
            effect.Parameters["noiseTexture"].SetValue(noise);
            effect.Parameters["detail"].SetValue(detail);
            effect.Parameters["UncertaintyMatrix"].SetValue(m);
            effect.Parameters["LightView"].SetValue(View);
            effect.Parameters["lightIntensity"].SetValue(lightIntensity);
            effect.Parameters["LightProjection"].SetValue(Projection);
            effect.Parameters["shadowDark"].SetValue(shadowTextureDark);
            effect.Parameters["shadowBright"].SetValue(shadowTextureBright);
            effect.Parameters["offset"].SetValue(new Vector2(angle, angle));
            effect.Parameters["opacity"].SetValue(shadowOpacity);
            effect.Parameters["PreviousPass"].SetValue(context.previousPass);
            effect.CurrentTechnique = effect.Techniques[0];
            effect.CurrentTechnique.Passes[0].Apply();
        }
    }
}
