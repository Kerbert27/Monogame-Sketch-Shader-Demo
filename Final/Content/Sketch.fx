float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float4x4 UncertaintyMatrix;
float2 offset;
float4 outlineColor;
texture DepthAndNormalTexture;
texture EdgeTexture;
texture NoiseTexture;
texture PreviousPass;
sampler normalMap = sampler_state
{
    Texture = <DepthAndNormalTexture>;
    MipFilter = NONE;
    MinFilter = POINT;
    MagFilter = POINT;
};
sampler edgeMap = sampler_state
{
    Texture = <EdgeTexture>;
    MipFilter = NONE;
    MinFilter = POINT;
    MagFilter = POINT;
};
sampler noiseMap = sampler_state
{
    Texture = <NoiseTexture>;
    MipFilter = NONE;
    MinFilter = POINT;
    MagFilter = POINT;
};
sampler PrevMap = sampler_state
{
    Texture = <PreviousPass>;
    MipFilter = NONE;
    MinFilter = POINT;
    MagFilter = POINT;
};

struct VS_INPUT
{
    float4 Position : POSITION0;
};
struct VS_OUTPUT
{
    float4 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
};
VS_OUTPUT RenderSceneVS(VS_INPUT input)
{
    VS_OUTPUT Output;
    float4 vPos = input.Position;
    Output.Position = vPos;
    vPos.xy = sign(vPos.xy);
    Output.TexCoord.x = (vPos.x + 1.0f) * 0.5f;
    Output.TexCoord.y = 1.0f - (vPos.y + 1.0f) * 0.5f;
    return Output;
}

float4 RenderScenePS0(VS_OUTPUT Input) : COLOR0
{

    float2 pertTex = Input.TexCoord + mul(UncertaintyMatrix, tex2D(noiseMap, Input.TexCoord + offset)).xy;
    
    //float4 prev = tex2D(PrevMap, Input.TexCoord);
    
    float4 norm = tex2D(normalMap, pertTex);
    float depth = norm.a;
    float4 edge = tex2D(edgeMap, pertTex);
    
    if (depth >= 1)
        return float4(1, 1, 1, depth);

    
    float4 color = 1 - ((1 - edge) * depth);
    color = lerp(outlineColor, float4(1, 1, 1, 1), color);
    color.a = depth;
    
    //return prev;
    
    //return float4(depth, depth, depth, edge.a);
    return color;
}

float4 RenderScenePS1(VS_OUTPUT Input) : COLOR0
{
    float2 pertTex = Input.TexCoord + mul(UncertaintyMatrix, tex2D(noiseMap, Input.TexCoord + offset)).xy;

    float4 prev = tex2D(PrevMap, Input.TexCoord);
    float prevDepth = prev.w;
    
    float4 norm = tex2D(normalMap, pertTex);
    float depth = norm.w;
    float4 edge = tex2D(edgeMap, pertTex);

    if (depth >= 1)
        return float4(1, 1, 1, depth);
    
    if(prevDepth >= 1)
        prevDepth = depth;


    float4 current = 1 - ((1 - edge) * (depth + prevDepth));
    //current.a += prevDepth;
    float dist = length(current.xyz - float3(1.0, 1.0, 1.0));

    
    float whiteMask = 1.0 - saturate(dist / sqrt(3.0));
    float4 color = lerp(outlineColor, float4(1, 1, 1, 1), current);
    color = lerp(color, prev, whiteMask);
    color.a = depth + prevDepth;
    //return float4(color.a, color.a, color.a, 1);
    return color;
    
}

technique PrePass
{
    pass P0
    {
        VertexShader = compile vs_4_0 RenderSceneVS();
        PixelShader = compile ps_4_0 RenderScenePS0();
    }
}

technique PostPass
{
    pass P0
    {
        VertexShader = compile vs_4_0 RenderSceneVS();
        PixelShader = compile ps_4_0 RenderScenePS1();
    }
}