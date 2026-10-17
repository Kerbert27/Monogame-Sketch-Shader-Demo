//******************
//     Parameters
//******************
Matrix View;
Matrix Projection;
Matrix World;
Matrix WorldInverseTranspose;
float4 AmbientColor;
float4 DiffuseColor;
float4 SpecularColor;
float AmbientIntensity;
float DiffuseIntensity;
float SpecularIntensity;
float Shininess;
float3 CameraPos;
float3 LightPos;

float Reflectivity;
float3 eta;
float fresnelBias;
float fresnelPower;
float fresnelScale;

float3 VS_vertex;
float3 VS_normal;
float3 VS_light;
float3 VS_reflect;
float3 VS_half;

texture skyboxTexture;
texture decalMap;


/******************
      Samplers
******************/
samplerCUBE SkyBoxSampler = sampler_state
{
    texture = <skyboxTexture>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = Mirror;
    AddressV = Mirror;
};

sampler tsampler1 = sampler_state
{
    texture = <decalMap>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = Wrap;
    AddressV = Wrap;
};


/******************
      Structs
******************/
struct VertexIn
{
    float4 Position : SV_Position;
    float4 Normal : NORMAL;
    float2 UV : TEXCOORD0;
};

struct FragIn
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float4 Normal : TEXCOORD0;
    float4 WorldPos : TEXCOORD1;
    float2 UV : TEXCOORD3;
};

//******************
//     Vertex
//******************
FragIn GourardVS(VertexIn input)
{
    FragIn output;
    
    float4 worldPos = mul(input.Position, World);
    float4 viewPos = mul(worldPos, View);
    output.Position = mul(viewPos, Projection);
    
    float4 color = (0, 0, 0, 0);
    
    VS_vertex = normalize(CameraPos - worldPos.xyz);
    VS_normal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);
    VS_light = normalize(LightPos);
    VS_reflect = reflect(-VS_light, VS_normal);
    
    float4 ambient = AmbientColor * AmbientIntensity;
    float4 diffuse = DiffuseColor * DiffuseIntensity * max(0, dot(VS_normal, VS_light));
    float4 specular = SpecularIntensity * SpecularColor * pow(max(0, dot(VS_vertex, VS_reflect)), Shininess);
    output.Color = saturate(ambient + diffuse + specular);
    output.Color.w = 1;
    output.UV = input.UV;
    
    
    return output;
}

FragIn PhongVS(VertexIn input)
{
    FragIn output;
    float4 worldPosition = mul(input.Position, World);
    float4 viewPosition = mul(worldPosition, View);
    output.Position = mul(viewPosition, Projection);
    output.WorldPos = worldPosition;
    output.Normal = mul(input.Normal, WorldInverseTranspose);
    output.Color = 0;
    output.UV = input.UV;
    return output;
}

//******************
//     Fragments
//******************

float4 GouraudPS(FragIn input) : COLOR
{
    return input.Color;
}

float4 PhongPS(FragIn input) : COLOR
{
    float3 N = normalize(input.Normal.xyz);
    float3 V = normalize(CameraPos - input.WorldPos.xyz);
    float3 L = normalize(LightPos);
    float3 R = reflect(-L, N);
    float4 ambient = AmbientColor * AmbientIntensity;
    float4 diffuse = DiffuseIntensity * DiffuseColor * max(0, dot(N,L));
    float4 specular = SpecularIntensity * SpecularColor * pow(max(0, dot(V, R)), Shininess);
    float4 color = saturate(ambient + diffuse + specular);
    color.a = 1;
    return color;

}

float4 PhongBlinnPS(FragIn input) : COLOR
{

    float3 N = normalize(input.Normal.xyz);
    float3 V = normalize(CameraPos - input.WorldPos.xyz);
    float3 L = normalize(LightPos);
    float3 H = normalize(LightPos + V);
    float4 ambient = AmbientColor * AmbientIntensity;
    float4 diffuse = DiffuseIntensity * DiffuseColor * max(0, dot(N, L));
    float4 specular = SpecularIntensity * SpecularColor * pow(max(0, dot(H, N)), Shininess);
    float4 color = saturate(ambient + diffuse + specular);
    color.a = 1;
    return color;
}

float4 SchlickPS(FragIn input) : COLOR
{
    float3 N = normalize(input.Normal.xyz);
    float3 V = normalize(CameraPos - input.WorldPos.xyz);
    float3 L = normalize(LightPos);
    float3 R = reflect(-L, N);
    float4 T = max(0, dot(V, R));
    float4 ambient = AmbientColor * AmbientIntensity;
    float4 diffuse = DiffuseIntensity * DiffuseColor * max(0, dot(N, L));
    float4 specular = SpecularIntensity * SpecularColor * T / (Shininess - T * Shininess + T);
    float4 color = saturate(ambient + diffuse + specular);
    color.a = 1;
    return color;

}


float4 ToonPS(FragIn input) : COLOR
{
    float3 N = normalize(input.Normal.xyz);
    float3 V = normalize(CameraPos - input.WorldPos.xyz);
    float3 L = normalize(LightPos);
    float3 R = reflect(-L, N);
    float D = dot(V, R);
    if (D < -0.7)
    {
        return DiffuseColor * float4(0, 0, 0, 1);
    }
    else if (D < 0.2)
    {
        return DiffuseColor * float4(0.25, 0.25, 0.25, 1);
    }
    else if (D < 0.97)
    {
        return DiffuseColor * float4(0.5, 0.5, 0.5, 1);
    }
    else
    {
        return DiffuseColor * float4(1, 1, 1, 1);
    }

}

float4 HalfLifePS(FragIn input) : COLOR
{
    float3 N = normalize(input.Normal.xyz);
    float3 V = normalize(CameraPos - input.WorldPos.xyz);
    float3 L = normalize(LightPos);
    float3 R = reflect(-L, N);
    float4 ambient = AmbientColor * AmbientIntensity;
    float4 diffuse = DiffuseIntensity * DiffuseColor * pow(0.5 * (dot(N, L) + 1), 2);
    float4 specular = SpecularIntensity * SpecularColor * pow(max(0, dot(V, R)), Shininess);
    float4 color = saturate(ambient + diffuse + specular);
    color.a = 1;
    return color;

}

float4 ReflectionPS(FragIn input) : COLOR {
    float3 I = normalize(input.WorldPos.xyz - CameraPos);
    float3 N = normalize(input.Normal.xyz);
    float3 R = reflect(I, N);
    
    float4 reflectedColor = texCUBE(SkyBoxSampler, R);
    float4 decalColor = tex2D(tsampler1, input.UV);
    
    return lerp(decalColor, reflectedColor, Reflectivity);



}

float4 RefrationPS(FragIn input) : COLOR {
    float3 I = normalize(input.WorldPos.xyz - CameraPos);
    float3 N = normalize(input.Normal.xyz);
    float3 R = refract(I, N, length(eta));
    
    
    float4 reflectedColor = texCUBE(SkyBoxSampler, R);
    float4 decalColor = tex2D(tsampler1, input.UV); 
    
    return lerp(decalColor, reflectedColor, Reflectivity);


}

float4 DispersionPS(FragIn input) : COLOR {
    float3 I = normalize(input.WorldPos.xyz - CameraPos);
    float3 N = normalize(input.Normal.xyz);
    float3 R = reflect(I, N);
    float3 Tred = refract(I, N, eta.x);
    float3 Tgreen = refract(I, N, eta.y);
    float3 Tblue = refract(I, N, eta.z);
    
    float RC = fresnelBias + fresnelScale * pow(1 + dot(I, N), fresnelPower);
    float4 refractedColor;
    refractedColor.r = texCUBE(SkyBoxSampler, Tred).r;
    refractedColor.g = texCUBE(SkyBoxSampler, Tgreen).g;
    refractedColor.b = texCUBE(SkyBoxSampler, Tblue).b;
    refractedColor.a = 1;
    float4 reflectedColor = texCUBE(SkyBoxSampler, R);
    return lerp(refractedColor, reflectedColor, RC);


}

float4 FresnelPS(FragIn input) : COLOR {
    float3 I = normalize(input.WorldPos.xyz - CameraPos);
    float3 N = normalize(input.Normal.xyz);
    float3 Reflect = refract(I, N, eta);
    float3 Refract = reflect(I, N);

    //float RC = max(0, min(1, fresnelBias + pow(1 + dot(I, N), fresnelPower)));
    float RC = fresnelBias + fresnelScale * pow(1 + dot(I, N), fresnelPower);
    
    float4 reflectedColor = texCUBE(SkyBoxSampler, Reflect);
    float4 refractedColor = texCUBE(SkyBoxSampler, Refract);
    
    return lerp(refractedColor, reflectedColor, RC);
}

//******************
//     Techniques
//******************

technique Gouraud
{
    pass P0
    {
        VertexShader = compile vs_4_0 GourardVS();
        PixelShader = compile ps_4_0 GouraudPS();
    }
};

technique PhongPixel
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 PhongPS();
    }
};

technique PhongBlinn
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 PhongBlinnPS();
    }
};

technique Schlick
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 SchlickPS();
    }
};

technique Toon
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 ToonPS();
    }
};

technique HalfLife
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 HalfLifePS();
    }
};

technique Reflection
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 ReflectionPS();
    }
}

technique Refraction
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 RefrationPS();
    }
}

technique Fresnel
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 FresnelPS();
    }
}

technique Dispersion
{
    pass P0
    {
        VertexShader = compile vs_4_0 PhongVS();
        PixelShader = compile ps_4_0 DispersionPS();
    }
}