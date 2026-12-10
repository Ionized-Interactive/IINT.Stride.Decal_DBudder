using Stride.Core;
using Stride.Core.Assets;
using Stride.Rendering;

namespace IINT.DecalDBuffer.Assets;

/// <summary>
/// An asset of the plugin, compiled to <see cref="Decal"/> by <see cref="DecalDBufferAssetCompiler"/>.
/// </summary>
[DataContract("DecalAsset")]
[AssetDescription(".sddecaldbuffer")]
[AssetContentType(typeof(Decal))]
[AssetFormatVersion("IINT.DecalDBuffer", "1.0.0.0")]
[Display(100, "Decal")]
public class DecalAsset : Asset
{
    public required Material Material { get; set; }
}
