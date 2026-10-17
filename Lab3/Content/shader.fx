//******************
//     Parameters
//******************
Matrix View;
Matrix Projection;
Matrix World;
Matrix WorldInverseTranspose;
float4 AmbientColor;
float4 DiffuseColor;
float4 EmissiveColor;
float4 SpecularColor;
float3 DiffuseLightDirection;
float AmbientIntensity;
float DiffuseIntensity;
float Shininess;


float3 VS_vertex;
float3 VS_normal;
float3 VS_light;
float3 VS_reflect;
float3 VS_half;


/******************
      Structs
******************/
struct VertexIn
{
    float4 position : SV_Position;
    float4 Normal : NORMAL;
};

struct FragIn
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float4 Normal : TEXCOORD0;
    float4 WorldPos : TEXCOORD1;
};

//******************
//     Vertex
//******************
FragIn MainVS(VertexIn input)
{
    FragIn output;
    
    float4 worldPos = mul(input.position, World);
    float4 viewPos = mul(worldPos, View);
    output.Position = mul(viewPos, Projection);
    
    float4 normal = mul(input.Normal, WorldInverseTranspose);
    float lightIntensity = dot(normal, DiffuseLightDirection);
    output.Color = saturate(DiffuseColor * DiffuseIntensity * lightIntensity);
    
    
    return output;
}

FragIn PhongVS(VertexIn input)
{
    FragIn output;
    float4 worldPos = mul(input.position, World);
    float4 viewPos = mul(worldPos, View);
    output.position = mul(viewPos, Projection);
    
  
    
}

//******************
//     Fragments
//******************

float4 MainPS(FragIn input) : COLOR
{
    return saturate(input.color + AmbientColor * AmbientIntensity);
}

float4 ToonPS(FragIn input) : COLOR {


}

//******************
//     Techniques
//******************

technique BasicColorDrawing
{
    pass P0
    {
        VertexShader = compile vs_4_0 MainVS();
        PixelShader = compile ps_4_0 MainPS();
    }
};