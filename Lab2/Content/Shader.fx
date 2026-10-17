float Time;
float3 offset;

Matrix View;
Matrix Projection;
Matrix World;


struct VertexIn
{
    float4 position : SV_Position;
    float4 color : COLOR0;
};

struct FragIn
{
    float4 position : POSITION0;
    float4 color : COLOR0;
};


FragIn MainVS(VertexIn input)
{
    FragIn output;
    
    float4 worldPos = mul(input.position, World);
    float4 viewPos = mul(worldPos, View);
    output.position = mul(viewPos, Projection);
    
    output.color = input.color;
    
    return output;
}

float4 MainPS(FragIn input) : COLOR
{
    return input.color;
}

technique BasicColorDrawing
{
    pass P0
    {
        VertexShader = compile vs_4_0 MainVS();
        PixelShader = compile ps_4_0 MainPS();
    }
};