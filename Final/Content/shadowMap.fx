
matrix World;
matrix View;
matrix Projection;
matrix WorldInverseTranspose;
matrix InverseProjection;
matrix InverseView;
matrix UncertaintyMatrix;
matrix LightView;
matrix LightProjection;
texture shadowBright;
texture shadowDark;
texture DepthAndNormalTexture;
texture WorldTexture;
texture PreviousPass;
texture noiseTexture;
texture CastShadows;
float3 lightPos;
float4 shadowColor;
float4 lightColor;
float2 offset;
float detail;
float opacity;
float lightIntensity;
const float4x2 poissonDisk = float4x2(
  float2( -0.94201624, -0.39906216 ),
  float2( 0.94558609, -0.76890725 ),
  float2( -0.094184101, -0.92938870 ),
  float2( 0.34495938, 0.29387760 )
);


sampler normalMap = sampler_state
{
    Texture = <DepthAndNormalTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = clamp;
    AddressV = clamp;
};

sampler2D CastShadowsMap = sampler_state
{
    Texture = <CastShadows>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = clamp;
    AddressV = clamp;
};

sampler worldMap = sampler_state
{
    Texture = <WorldTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
};

sampler previousMap = sampler_state
{
    Texture = <PreviousPass>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = CLAMP;
    AddressV = CLAMP;
};

sampler shadowBrightMap = sampler_state
{
    Texture = <shadowBright>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Wrap;
    AddressV = Wrap;
};

sampler shadowDarkMap = sampler_state
{
    Texture = <shadowDark>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Wrap;
    AddressV = Wrap;
};
sampler noiseMap = sampler_state
{
    Texture = <noiseTexture>;
    MipFilter = NONE;
    MinFilter = LINEAR;
    MagFilter = LINEAR;
};

struct VertexShaderOutput
{
	float4 Position : SV_POSITION;
    float2 UV : TEXCOORD3;
};

VertexShaderOutput ShadowMapVS(float4 vPos : POSITION, float2 TexCoord : TEXCOORD0)
{
    VertexShaderOutput Output;
    Output.Position = vPos;
    vPos.xy = sign(vPos.xy);
    Output.UV.x = (vPos.x + 1.0f) * 0.5f;
    Output.UV.y = 1.0f - (vPos.y + 1.0f) * 0.5f;
    return Output;
}

float3 Hatching(float2 uv, float intensity)
{
    half3 hatch0 = tex2D(shadowDarkMap, uv).rgb;
    half3 hatch1 = tex2D(shadowBrightMap, uv).rgb;

    half3 overbright = max(0, intensity - 1.0);

    float3 weightsA = saturate((intensity * 6.0) + half3(-0, -1, -2));
    float3 weightsB = saturate((intensity * 6.0) + half3(-3, -4, -5));

    weightsA.xy -= weightsA.yz;
    weightsA.z -= weightsB.x;
    weightsB.xy -= weightsB.yz;

    hatch0 = hatch0 * weightsA;
    hatch1 = hatch1 * weightsB;

    float3 hatching = overbright + hatch0.r +
    	hatch0.g + hatch0.b +
    	hatch1.r + hatch1.g +
    	hatch1.b;

    return hatching;
}

float4 ShadowMapPS(VertexShaderOutput input) : COLOR
{
    
    float2 noiseOffset = tex2D(noiseMap, input.UV + offset);
    float2 pertTex = input.UV + mul(UncertaintyMatrix, tex2D(noiseMap, input.UV + offset)).xy;
    
    float4 normal = tex2D(normalMap, pertTex);
    float depth = normal.w;
    float4 prev = tex2D(previousMap, input.UV);
    
    if (length(normal.xyz) == 0)
        return float4(1, 1, 1, 1);
    
    if(prev.r < 1)
        return prev;
    
  
    float4 worldPos = tex2D(worldMap, pertTex);
    float3 L = normalize(lightPos - worldPos.xyz);

    float NdotL = saturate(dot(normal.xyz * 2 - 1, L));
    
    float3 diffuse = lightColor.rgb * NdotL;

    float intensity = dot(diffuse, float3(0.2326, 0.7152, 0.0722));
    
    
    float4 proj = mul(mul(worldPos, LightView), LightProjection);
    float4 projL =  proj / proj.w;
    proj.xy = 0.5 * proj.xy + float2(0.5, 0.5);
    proj.y = 1.0 - proj.y;
    projL.xy = 0.5 * projL.xy + float2(0.5, 0.5);
    projL.y = 1.0 - projL.y;

    
    
    /*for (int i = 0; i < 4; i++)
    {
        if (tex2D(CastShadowsMap, projL.xy + poissonDisk[i] / 100.0).z < (1-projL.z) + 0.01)
        {
            intensity += 1;
        }
    }*/

    float depthFromLight = tex2D(CastShadowsMap, projL.xy).z;
    if ((1 - projL.z) + 0.01 < depthFromLight)
       intensity = -0.5;
    

    

    

    
        float2 uvX = proj.yz;
    float2 uvY = proj.xz;
    float2 uvZ = proj.xy;
    
    
    intensity *= lightIntensity;
    

    if (intensity <= 0)
        intensity = 0.1;
    
    float3 hatchX = Hatching(uvX / detail, intensity);
    float3 hatchY = Hatching(uvY / detail, intensity);
    float3 hatchZ = Hatching(uvZ / detail, intensity);
        
    float3 hatch = hatchX * normal.x + hatchY * normal.y + hatchZ * normal.z;
    

    hatch = lerp(float3(1, 1, 1), hatch, opacity);
    float3 color = lerp(float3(0, 0, 0), normal.xyz, intensity * intensity);
    
    return float4(hatch, 1);
    //}
    //return float4(1, 1, 1, 1);

}



technique ShadowMap
{
    pass Pass0
    {
        VertexShader = compile vs_4_0 ShadowMapVS();
        PixelShader = compile ps_4_0 ShadowMapPS();
    }
}