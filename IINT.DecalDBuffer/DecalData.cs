using Stride.Core;
using Stride.Core.Serialization;
using Stride.Core.Serialization.Contents;
using Stride.Engine;
using Stride.Rendering;

// The asset files of this plugin and the type their compiled content loads as, for the asset URL constants generator
[assembly: AssetFileExtension(".sddecaldbuffer", typeof(IINT.DecalDBuffer.Decal))]

namespace IINT.DecalDBuffer;

/// <summary>
/// The runtime content a IINT.DecalDBuffer asset compiles to. A member of this type references the content (an asset
/// picker in the editor) instead of holding a copy.
/// </summary>
[DataContract]
[ContentSerializer(typeof(DataContentSerializer<Decal>))]
[ReferenceSerializer, DataSerializerGlobal(typeof(ReferenceSerializer<Decal>), Profile = "Content")]
public class Decal
{
#pragma warning disable CS8618
    public Decal()
#pragma warning restore CS8618
    {
    }

    public Material Material { get; set; }
}