float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float3 CameraPosition;
texture decalMap;
texture environmentMap;

sampler tsampler1 = sampler_state
{
    texture = <decalMap>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = Wrap;
    AddressV = Wrap;
};

samplerCUBE SkyBoxSampler = sampler_state
{
    texture = <environmentMap>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = Mirror;
    AddressV = Mirror;
};

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Normal : NORMAL;
    float2 TextureCoordinate : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float2 TextureCoordinate : TEXCOORD0;
    float3 Reflection : TEXCOORD1;
};

VertexShaderOutput MainVS(VertexShaderInput input)
{
    VertexShaderOutput output;
    
    float4 worldPos = mul(input.Position, World);
    float4 viewPos = mul(worldPos, View);
    output.Position = mul(viewPos, Projection);
    float3 normal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);
    output.TextureCoordinate = input.TextureCoordinate;
    
    float3 I = normalize(worldPos.xyz - CameraPosition);
    output.Reflection = reflect(I, normal);
    
    return output;    
}

float4 MainPS(VertexShaderOutput input) : COLOR
{
    float4 reflectionColor = texCUBE(SkyBoxSampler, input.Reflection);
    float4 diffuseColor = tex2D(tsampler1, input.TextureCoordinate);
    return lerp(reflectionColor, diffuseColor, 0.1);
}

technique BasicColorDrawing
{
    pass P0
    {
        VertexShader = compile vs_4_0 MainVS();
        PixelShader = compile ps_4_0 MainPS();
    }
};