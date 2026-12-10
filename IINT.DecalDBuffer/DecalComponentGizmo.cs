using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.Design;

namespace IINT.DecalDBuffer;

[DataContract(nameof(DecalComponent))]
[DefaultEntityComponentProcessor(typeof(DecalProcessor))]
public class DecalComponent : EntityComponent
{
    public required Decal Decal;

    public Vector3 Forward;

    public DecalComponent()
    {
        Forward = Vector3.UnitY;
    }
}
