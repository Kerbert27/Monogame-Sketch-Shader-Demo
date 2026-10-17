float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float4x4 LightViewMatrix;
float4x4 LightProjectionMatrix;
float4 cameraPosition;
float4 cameraForward;
float minDepth = -10;
float maxDepth = 90;

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Position2D : TEXCOORD0;
    float4 Normal : NORMAL;
};
struct VertexShaderOutput
{
    float4 Position : POSITION0;
    float4 Position2D : TEXCOORD0;
    float3 Normal : TEXCOORD1;
    float4 WorldPos : TEXCOORD2;
    float4 ViewPos : TEXCOORD3;
};

VertexShaderOutput DepthMapVertexShader(VertexShaderInput input)
{
    VertexShaderOutput output;
    output.Position = mul(mul(mul(input.Position, World), View), Projection);
    output.WorldPos = mul(input.Position, World);
    output.ViewPos = mul(output.WorldPos, View);
    output.Position2D = output.Position;
    output.Normal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);
    return output;
}

VertexShaderOutput ShadowMapVertexShader(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 pos = mul(input.Position, float4x4(
    float4(1, 0, 0, 0),
    float4(0, 0, -1, 0),
    float4(0, 1, 0, 0),
    float4(0, 0, 0, 1)  
));
    output.Position = mul(mul(pos, LightViewMatrix), LightProjectionMatrix);
    output.Position2D = output.Position;
    return output;
}


float4 DepthAndNormalMapPixelShader(VertexShaderOutput input) : COLOR0
{
    float4 projTexCoord = input.Position2D / input.Position2D.w;
    projTexCoord.xy = 0.5 * projTexCoord.xy + float2(0.5, 0.5);
    projTexCoord.y = 1.0 - projTexCoord.y; // invert Y direction
    float depth = dot(input.WorldPos, cameraForward);
    // pick a stable range in world space
    depth = (depth - minDepth) / (maxDepth - minDepth);
    float4 color;
    color.rgb = normalize(input.Normal.xyz) / 2.0f + 0.5f;
    color.a = (depth > 0) ? depth : 0; // culling
    return color;
}

float4 ShadowMapPixelShader(VertexShaderOutput input) : COLOR0
{
    float4 projTexCoord = input.Position2D / input.Position2D.w;
    projTexCoord.xy = 0.5 * projTexCoord.xy + float2(0.5, 0.5);
    projTexCoord.y = projTexCoord.y; 
    float depth = 1 - projTexCoord.z; 
    float4 color;
    color = (depth > 0) ? depth : depth; 
    return color;
}

float4 DepthMapPixelShader(VertexShaderOutput input) : COLOR0
{
    float4 projTexCoord = input.Position2D / input.Position2D.w;
    projTexCoord.xy = 0.5 * projTexCoord.xy + float2(0.5, 0.5);
    projTexCoord.y = 1.0 - projTexCoord.y; // invert Y direction
    float depth = dot(input.WorldPos, cameraForward);
    // pick a stable range in world space
    depth = (depth - minDepth) / (maxDepth - minDepth);
    float4 color = float4(depth, depth, depth, 1);
    return color;
}

float4 WorldMapPS(VertexShaderOutput input) : COLOR0
{
    return input.WorldPos;
}

technique DepthAndNormalMap
{
    pass Pass0
    {
        VertexShader = compile vs_4_0 DepthMapVertexShader();
        PixelShader = compile ps_4_0 DepthAndNormalMapPixelShader();
    }
}

technique DepthMap
{
    pass Pass0
    {
        VertexShader = compile vs_4_0 DepthMapVertexShader();
        PixelShader = compile ps_4_0 DepthMapPixelShader();
    }
}

technique WorldMap
{
    pass Pass0
    {
        VertexShader = compile vs_4_0 DepthMapVertexShader();
        PixelShader = compile ps_4_0 WorldMapPS();
    }
}

technique ShadowMap
{
    pass Pass0
    {
        VertexShader = compile vs_4_0 ShadowMapVertexShader();
        PixelShader = compile ps_4_0 ShadowMapPixelShader();
    }
}