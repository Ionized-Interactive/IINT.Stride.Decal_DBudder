using Stride.Core;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Rendering.Compositing;
using System;
using System.Collections.Generic;
using System.Text;

namespace IINT.DecalDBuffer
{
    /// <summary>
    /// Forward renderer with Normal/spec/roughness GBuffer
    /// </summary>
    [DataContract(nameof(ForwardRenderer_GBuffer))]
    [Display("Forward Renderer + GBuffer")]
    public class ForwardRenderer_GBuffer : ForwardRenderer
    {
        protected override void ValidateOpaqueStageOutput(RenderOutputValidator renderOutputValidator, RenderContext renderContext)
        {
            renderOutputValidator.Add<ColorTargetSemantic>(renderContext.RenderOutput.RenderTargetFormat0);

            // Normal buffer is required for the DBuffer combine pass.
            renderOutputValidator.Add<NormalTargetSemantic>(Platform.Type == PlatformType.Android || Platform.Type == PlatformType.iOS
                ? PixelFormat.R16G16B16A16_Float
                : PixelFormat.R10G10B10A2_UNorm);
            
            renderOutputValidator.Add<SpecularColorRoughnessTargetSemantic>(PixelFormat.R8G8B8A8_UNorm);

            //Initial behiavour copied from Stride's "ForwardRenderer" class.
            if (PostEffects != null)
            {
                if (PostEffects.RequiresVelocityBuffer)
                {
                    renderOutputValidator.Add<VelocityTargetSemantic>(PixelFormat.R16G16_Float);
                }

                if (SubsurfaceScatteringBlurEffect != null)
                {
                    // TODO: This is just a workaround for now, because I can't sample an integer texture in a post process.
                    //       Should use this instead: PixelFormat.R8_UInt
                    renderOutputValidator.Add<MaterialIndexTargetSemantic>(PixelFormat.R16_Float);
                }
            }
        }
    }
}
