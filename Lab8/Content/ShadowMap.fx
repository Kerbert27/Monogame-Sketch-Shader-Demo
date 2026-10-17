
matrix WorldViewProjection;

struct VertexShaderInput
{
	float4 Position : POSITION0;
};

struct VertexShaderOutput
{
	float4 Position : SV_POSITION;
	float4 Position2D : TEXCOORD0;
};

VertexShaderOutput ShadowMapVertexShader(VertexShaderInput input)
{
    VertexShaderOutput output;
    output.Position = mul(mul(input.Position, LightViewMatrix), LightProjectionMatrix);
    output.Position2D = output.Position;
    return output;
}
float4 ShadowMapPixelShader(VertexShaderOutput input) : COLOR0
{
    float4 projTexCoord = ...
	projTexCoord.xy = ...
	projTexCoord.y = ...
	float depth = ...
	float4 color = (depth > 0) ? depth : 0;
	return color;
}

technique BasicColorDrawing
{
	pass P0
	{
        VertexShader = compile VS_4_0 ShadowMapVertexShader();
        PixelShader = compile PS_4_0 ShadowMapPixelShader();
    }
};