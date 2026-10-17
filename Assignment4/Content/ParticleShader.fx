float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 InverseCamera; //Inverse Camera Matrix
texture2D Texture;
float3 lightPosition;
float3 cameraPosition;
float3 DiffuseColor;
float3 AmbientColor;
float3 SpecularColor;
float Shininess;

sampler ParticleSampler = sampler_state
{
    texture = <Texture>;
    MipFilter = LINEAR;
    MinFilter = LINEAR;
    MagFilter = LINEAR;
    AddressU = Wrap; // Clamp, Mirror, MirrorOnce, Wrap, Border
    AddressV = Wrap;
};

struct VertexShaderInput
{
    float4 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
    float4 ParticlePosition : POSITION1;
    float4 ParticleParamater : POSITION2; // x: Scale x/y: Color
};

struct VertexShaderOutput
{
    float4 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
    float4 WorldPos : TEXCOORD1;
    float3 WorldNormal : TEXCOORD2;
    float4 Color : COLOR0;
};

VertexShaderOutput ParticleVertexShader(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPosition = mul(input.Position, InverseCamera);
    output.WorldPos = worldPosition;
    worldPosition.xyz = worldPosition.xyz * sqrt(input.ParticleParamater.x);
    worldPosition += input.ParticlePosition;
    output.Position = mul(mul(mul(worldPosition, World), View), Projection);
    output.TexCoord = input.TexCoord;
    output.Color = 1 - input.ParticleParamater.x / input.ParticleParamater.y;
    output.WorldNormal = float3(1, 1, 1);
    return output;
}

float4 ParticlePixelShader(VertexShaderOutput input) : COLOR
{
    float4 color = 0;
    color = tex2D(ParticleSampler, input.TexCoord);
    color *= input.Color;
    return color;
}

float4 PhongPixel(VertexShaderOutput input) : COLOR0
{
    float3 lightDirection = normalize(lightPosition - input.WorldPos.xyz);
    float3 viewDirection = normalize(cameraPosition - input.WorldPos.xyz);
    input.WorldNormal = normalize(input.WorldNormal);
    float3 reflectDirection = -reflect(lightDirection, input.WorldNormal);
	// Now, compute the lighint components
    float diffuse = max(dot(lightDirection, input.WorldNormal), 0);
    float specular = pow(max(dot(reflectDirection, viewDirection), 0), Shininess);
    return float4(AmbientColor + diffuse * DiffuseColor + specular * SpecularColor, 1);
}

technique Particles
{
	pass P0
	{
		VertexShader = compile vs_4_0 ParticleVertexShader();
		PixelShader = compile ps_4_0 ParticlePixelShader();
	}
};

technique Phong
{
    pass P0
    {
        VertexShader = compile vs_4_0 ParticleVertexShader();
        PixelShader = compile ps_4_0 PhongPixel();
    }
};
