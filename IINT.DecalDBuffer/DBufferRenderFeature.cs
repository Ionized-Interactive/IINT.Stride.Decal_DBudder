using Stride.Core.Mathematics;
using Stride.Graphics;
using Stride.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace IINT.DecalDBuffer
{
    public class DBufferRenderFeature : RootEffectRenderFeature
    {
        Texture _albedo;
        Texture _normal_roughness;

        public DBufferRenderFeature()
        {
        }

        public override Type SupportedRenderObjectType => typeof(DecalComponent);

        int _width(RenderDrawContext ctx)
        {
            return ctx.GraphicsDevice.Presenter.BackBuffer.Width;
        }

        int _height(RenderDrawContext ctx)
        {
            return ctx.GraphicsDevice.Presenter.BackBuffer.Height;
        }

        PixelFormat _format(RenderDrawContext ctx)
        {
            return ctx.GraphicsDevice.Presenter.BackBuffer.Format;
        }

        public override void Prepare(RenderDrawContext context)
        {
            _albedo = Texture.New2D(
                context.GraphicsDevice,
                _width(context),
                _height(context),
                _format(context),
                TextureFlags.ShaderResource | TextureFlags.RenderTarget
            );

            _normal_roughness = Texture.New2D(
                context.GraphicsDevice,
                _width(context),
                _height(context),
                PixelFormat.R8G8B8A8_UNorm,
                TextureFlags.ShaderResource | TextureFlags.RenderTarget
            );
        }
    }
}
