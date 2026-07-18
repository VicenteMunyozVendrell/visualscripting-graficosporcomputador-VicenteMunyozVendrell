#ifndef LAPLACIAN_EDGE_INCLUDED
#define LAPLACIAN_EDGE_INCLUDED

void LaplacianEdge_float(
    float4 ScreenPos,
    float2 TexelSize,
    float KernelSize,
    float Alpha,
    float ShapeRatio,
    float DepthStrength,
    float NormalStrength,
    float DepthSensitivity,
    out float Edge
)
{
    float3 LaplacianNormal = float3(0, 0, 0);
    float LaplacianDepth = 0;
    float CenterWeight = 0;

    float HalfKernel = floor(KernelSize * 0.5);
    float HalfKernelSq = KernelSize * KernelSize * 0.25;

    float2 RotationVector = float2(cos(Alpha), sin(Alpha));

    for (float y = -HalfKernel; y <= HalfKernel; y++)
    {
        for (float x = -HalfKernel; x <= HalfKernel; x++)
        {
            float2 rotatedOffset = float2(
                dot(RotationVector, float2(x, y)),
                dot(RotationVector, float2(y, -x))
            );

            float2 shapedOffset = rotatedOffset;
            shapedOffset.x /= max(ShapeRatio, 0.0001);

            if (dot(shapedOffset, shapedOffset) > HalfKernelSq)
                continue;

            CenterWeight++;

            float4 samplePos = ScreenPos;
            samplePos.xy += TexelSize * rotatedOffset;

            float depthSample = SHADERGRAPH_SAMPLE_SCENE_DEPTH(samplePos);
            float3 normalSample = SHADERGRAPH_SAMPLE_SCENE_NORMAL(samplePos);

            LaplacianDepth -= depthSample;
            LaplacianNormal -= normalSample;
        }
    }

    float centerDepth = SHADERGRAPH_SAMPLE_SCENE_DEPTH(ScreenPos);
    float3 centerNormal = SHADERGRAPH_SAMPLE_SCENE_NORMAL(ScreenPos);

    LaplacianDepth += centerDepth * CenterWeight;
    LaplacianNormal += centerNormal * CenterWeight;

    CenterWeight--;
    CenterWeight = 1.0 / max(CenterWeight, 0.0001);

    LaplacianDepth *= CenterWeight;
    LaplacianNormal *= CenterWeight;

    float depthEdge = abs(LaplacianDepth);
	float normalEdge = length(LaplacianNormal);

    float depthCompensation = pow(max(centerDepth, 0.0001), DepthSensitivity);
    depthEdge /= depthCompensation;

    depthEdge *= DepthStrength;
    normalEdge *= NormalStrength;

    depthEdge = saturate(depthEdge);
    normalEdge = saturate(normalEdge);

    Edge = depthEdge + normalEdge;
}

#endif