Shader "Environment/Panel Triplanar"
{
    Properties
    {
        [MainTexture] _BaseMap ("Panel (Tiling = repeats per world unit)", 2D) = "white" {}
        [MainColor] _BaseColor ("Tint", Color) = (1,1,1,1)
        _Smoothness ("Smoothness", Range(0,1)) = 0.1
        _Metallic ("Metallic", Range(0,1)) = 0
        [Toggle(_OBJECT_LOCKED)] _ObjectLocked ("Lock texture to object", Float) = 0
        [Toggle(_WARNING_TRIM)] _WarningTrim ("Warning trim on cube edges", Float) = 0
        [NoScaleOffset] _WarningMap ("Warning stripes", 2D) = "white" {}
        [HideInInspector] _Cull ("Cull", Float) = 2
        [HideInInspector] _ZWrite ("ZWrite", Float) = 1
        [HideInInspector] _Surface ("Surface", Float) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForwardOnly" }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex PanelVertex
            #pragma fragment PanelFragment
            #pragma shader_feature_local_fragment _OBJECT_LOCKED
            #pragma shader_feature_local_fragment _WARNING_TRIM
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

            TEXTURE2D(_WarningMap);
            SAMPLER(sampler_WarningMap);

            Varyings PanelVertex(Attributes input)
            {
                Varyings output = LitPassVertex(input);
                // Keep the original cube UVs for the border, independent of panel tiling.
                output.uv = input.texcoord;
                return output;
            }

            half3 ProjectTile(TEXTURE2D_PARAM(tex, samp), float3 p, half3 weights)
            {
                return SAMPLE_TEXTURE2D(tex, samp, p.zy * _BaseMap_ST.xy + _BaseMap_ST.zw).rgb * weights.x
                     + SAMPLE_TEXTURE2D(tex, samp, p.xz * _BaseMap_ST.xy + _BaseMap_ST.zw).rgb * weights.y
                     + SAMPLE_TEXTURE2D(tex, samp, p.xy * _BaseMap_ST.xy + _BaseMap_ST.zw).rgb * weights.z;
            }

            half4 PanelFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                InputData lighting;
                InitializeInputData(input, half3(0,0,1), lighting);
                InitializeBakedGIData(input, lighting);

                #if defined(_OBJECT_LOCKED)
                    // Keep the projection attached through translation and rotation.
                    // The lengths of the local axes preserve tile size on stretched cubes.
                    float3x3 axes = (float3x3)GetObjectToWorldMatrix();
                    float3 axisScale = float3(length(axes._m00_m10_m20),
                                              length(axes._m01_m11_m21),
                                              length(axes._m02_m12_m22));
                    float3 p = TransformWorldToObject(input.positionWS) * axisScale;
                    half3 projectionNormal = TransformWorldToObjectNormal(lighting.normalWS);
                #else
                    float3 p = GetAbsolutePositionWS(input.positionWS);
                    half3 projectionNormal = lighting.normalWS;
                #endif
                half3 weights = projectionNormal * projectionNormal;
                weights *= weights;
                weights /= dot(weights, half3(1,1,1));
                half3 albedo = ProjectTile(TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap), p, weights);
                #if defined(_WARNING_TRIM)
                    float2 edge = min(input.uv, 1.0 - input.uv);
                    half3 stripe = ProjectTile(TEXTURE2D_ARGS(_WarningMap, sampler_WarningMap), p * 1.5, weights);
                    albedo = lerp(stripe, albedo, step(0.10, min(edge.x, edge.y)));
                #endif

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = albedo * _BaseColor.rgb;
                surface.normalTS = half3(0,0,1);
                surface.metallic = _Metallic;
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                surface.alpha = 1;
                half4 color = UniversalFragmentPBR(lighting, surface);
                color.rgb = MixFog(color.rgb, lighting.fogCoord);
                return color;
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
