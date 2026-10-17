float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float2 windowDim;
float normalThreshold;
float depthThreshold;
int edgeWidth;
texture DepthAndNormalTexture;
sampler normalMap = sampler_state
{
    Texture = <DepthAndNormalTexture>;
    MipFilter = NONE;
    MinFilter = POINT;
    MagFilter = POINT;  
    AddressU = CLAMP;
    AddressV = CLAMP;
};
struct VS_OUTPUT
{
    float4 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
};
VS_OUTPUT RenderSceneVS(float4 vPos : POSITION, float2 TexCoord : TEXCOORD0)
{
    VS_OUTPUT Output;
    Output.Position = vPos;
    vPos.xy = sign(vPos.xy);
    Output.TexCoord.x = (vPos.x + 1.0f) * 0.5f;
    Output.TexCoord.y = 1.0f - (vPos.y + 1.0f) * 0.5f;
    return Output;
}
float4 RenderScenePS0(VS_OUTPUT Input) : COLOR0
{
    float2 center = Input.TexCoord.xy;
    float2 offset = float2((edgeWidth / windowDim.x), (edgeWidth / windowDim.y));
    
    float4 nw = float4(center.x + offset.x, center.y + offset.y, 1, 1);
    float4 ne = float4(center.x - offset.x, center.y + offset.y, 1, 1);
    float4 sw = float4(center.x + offset.x, center.y - offset.y, 1, 1);
    float4 se = float4(center.x - offset.x, center.y - offset.y, 1, 1);
    
    float4 mapNW = tex2D(normalMap, nw.xy);
    float4 mapNE = tex2D(normalMap, ne.xy);
    float4 mapSW = tex2D(normalMap, sw.xy);
    float4 mapSE = tex2D(normalMap, se.xy);
    
    mapNW.xyz = (mapNW.xyz * 2) - 1;
    mapSW.xyz = (mapSW.xyz * 2) - 1;
    mapNE.xyz = (mapNE.xyz * 2) - 1;
    mapSE.xyz = (mapSE.xyz * 2) - 1;
  
    
    float normDisc;
    float dot0 = dot(mapNW.xyz, mapSE.xyz);
    float dot1 = dot(mapNE.xyz, mapSW.xyz);
    normDisc = saturate(1 - 0.5 * (dot0 + dot1));
    normDisc = normDisc < 0.2 ? 0 : 1;
    
    float depthDisc;
    float depth_disc0 = abs(mapNW.w - mapSE.w);
    float depth_disc1 = abs(mapNE.w - mapSW.w);
    depthDisc = depth_disc0 * depth_disc1;
    
    depthDisc = depthDisc < 0.002 ? 0 : 1;
    //return float4(depthDisc + normDisc, depthDisc + normDisc, depthDisc + normDisc, 1);
    
    //return float4(depthDisc, depthDisc, 0, 1);
    
    if(depthDisc > 0 || normDisc > 0)
        return float4(0, 0, 0, 1);
    return float4(1, 1, 1, 1);
}

technique RenderScene0
{
    pass P0
    {
        VertexShader = compile vs_4_0 RenderSceneVS();
        PixelShader = compile ps_4_0 RenderScenePS0();
    }
}