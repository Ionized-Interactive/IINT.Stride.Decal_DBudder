using Stride.Core.Annotations;
using Stride.Engine;
using Stride.Rendering;
using Stride.Rendering.Images;
using System;
using System.Collections.Generic;
using System.Text;

namespace IINT.DecalDBuffer
{
    public class DecalProcessor : EntityProcessor<DecalComponent>
    {
        public DecalProcessor()
        {
            Order = 0;
        }

        public override void Draw(RenderContext context)
        {
            
        }

        protected override void OnSystemAdd()
        {
            
        }

        protected override void OnSystemRemove()
        {

        }

        protected override void OnEntityComponentAdding(Entity entity, [NotNull] DecalComponent component, [NotNull] DecalComponent data)
        {
            
        }
    }
}
