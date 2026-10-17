float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float3 CameraPosition;
float3 LightPosition;
float4 AmbientColor;
float AmbientIntensity;
float4 DiffuseColor;
float DiffuseIntensity;
float4 SpecularColor;
float SpecularIntensity;
float Shininess;
texture normalMap;

sampler tsampler1 = sampler_state
{
    texture = <normalMap>;
    magfilter = LINEAR; // None, POINT, LINEAR, Anisotropic
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = Wrap; // Clamp, Mirror, MirrorOnce, Wrap, Border
    AddressV = Wrap;
};

struct VertexShaderInput
{
	float4 Position : POSITION0;
	float2 TexCoord : TEXCOORD0;
    float4 Normal : NORMAL0;
    float4 Tangent : TANGENT0;
    float4 Binormal : BINORMAL0;
};

struct VertexShaderOutput
{
	float4 Position : SV_POSITION;
	float3 WorldPosition : TEXCOORD0;
    float3 Normal : TEXCOORD1;
    float3 Tangent : TEXCOORD2;
    float3 Binormal : TEXCOORD3;
    float2 TexCoord : TEXCOORD4;
};

VertexShaderOutput MainVS(in VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPos = mul(input.Position, World);
    float4 view = mul(worldPos, View);
    float4 proj = mul(view, Projection);
    output.Position = proj;
    output.WorldPosition = worldPos.xyz;
    output.Normal = input.Normal;
    output.Normal = normalize(mul(input.Normal,WorldInverseTranspose).xyz);
    output.Tangent = normalize(mul(input.Tangent,WorldInverseTranspose).xyz);
    output.Binormal = normalize(mul(input.Binormal,WorldInverseTranspose).xyz);
    return output;
    
}

float4 MainPS(VertexShaderOutput input) : COLOR
{
    float3 normalTex = (tex2D(tsampler1, input.TexCoord).xyz - float3(0.5, 0.5, 0.5)) * 2;
    
    float3 L = normalize(LightPosition - input.WorldPosition);
    float3 V = normalize(CameraPosition - input.WorldPosition);
    float3 N = normalize(input.Normal);
    float3 T = normalize(input.Tangent);
    float3 B = normalize(input.Binormal);
    float3 H = normalize(L + V);
    float3 bumpNormal = normalize(
        normalTex.x * T +
        normalTex.y * B +
        normalTex.z * N
    );

    float3 R = reflect(L, bumpNormal);
    float4 ambient = AmbientColor * AmbientIntensity;
    float4 diffuse = DiffuseIntensity * DiffuseColor * max(0, dot(N, L));
    diffuse.a = 1;
    float4 specular = SpecularColor * SpecularIntensity * pow(saturate(dot(H, bumpNormal)), Shininess);
    float4 color = saturate(ambient + diffuse + specular);
    color.a = 1;
    return color;
}

technique BasicColorDrawing
{
	pass P0
	{
		VertexShader = compile vs_4_0 MainVS();
		PixelShader = compile ps_4_0 MainPS();
	}
};