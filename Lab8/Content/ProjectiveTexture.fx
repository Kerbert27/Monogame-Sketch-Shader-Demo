
float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float4x4 LightViewMatrix;
float4x4 LightProjectionMatrix;
float3 CameraPosition;
float3 LightPosition;

texture ProjecttiveTexture;
sampler TextureSampler = sampler_state
{
    Texture = <ProjectiveTexture>;
    MinFilter = none;
    MagFilter = none;
    MipFilter = none;
    AddressU = border;
    AddressV = border;
};

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Normal : NORMAL0;
    float2 TexCoord : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : POSITION0;
    float3 Normal : TEXCOORD0;
    float2 TexCoord : TEXCOORD1;
    float4 WorldPosition : TEXCOORD2;
};

struct ShadowVertexInput
{
    float4 Position : POSITION0;
};

struct ShadowVertexOutput
{
    float4 Position : SV_Position;
    float4 Position2D : TEXCOORD0;
};

VertexShaderOutput VSFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPos = mul(input.Position, World);
    float4 viewPosition = mul(worldPos, View);
    output.Position = mul(viewPosition, Projection);
    output.WorldPosition = worldPos;
    output.Normal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);
    output.TexCoord = input.TexCoord;
    return output;
}

float4 PSFunction(VertexShaderOutput input) : COLOR0
{
    float4 projTexCoord = mul(mul(input.WorldPosition, LightViewMatrix), LightProjectionMatrix);
    
    projTexCoord /= projTexCoord.w;
    projTexCoord.xy = projTexCoord.xy * 0.5 + float2(0.5, 0.5);
    projTexCoord.y = 1.0 - projTexCoord.y;
    float depth = 1.0 - projTexCoord.z;
    float4 color = depth > 0 ? tex2D(TextureSampler, projTexCoord.xy) : float4(0, 0, 0, 1);
    if (color.x == 0 && color.y == 1 && color.z == 1)
        color.xyz = float3(0, 0, 0);
    
    float3 N = normalize(input.Normal);
    float3 L = normalize(LightPosition - input.WorldPosition.xyz);
    if (dot(L, N) < 0)
        color = 0;
    
    
    return color;
}

ShadowVertexOutput ShadowMapVertexShader(ShadowVertexInput input)
{
    ShadowVertexOutput output;
    output.Position = mul(mul(input.Position, LightViewMatrix), LightProjectionMatrix);
    output.Position2D = output.Position;
    return output;
}

float4 ShadowMapPixelShader(ShadowVertexOutput input) : COLOR0
{
    float4 projTexCoord = input.Position;
    projTexCoord.xy = input.Position2D.xy * 0.5 + float2(0.5, 0.5);
    projTexCoord.y = 1.0 - input.Position2D.y;
    float depth = 1.0 - input.Position.z;
	float4 color = (depth > 0) ? depth : 0;
    return color;
}

technique Technique1
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 VSFunction();
        PixelShader = compile ps_4_0 PSFunction();
    }
}

technique ShadowMap
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 ShadowMapVertexShader();
        PixelShader = compile ps_4_0 ShadowMapPixelShader();
    }
}