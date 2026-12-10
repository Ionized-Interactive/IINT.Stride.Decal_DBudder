using Stride.Core;
using Stride.Core.Assets;

namespace IINT.DecalDBuffer.Assets;

/// <summary>
/// An asset of the plugin, compiled to <see cref="Decal"/> by <see cref="DecalDBufferAssetCompiler"/>.
/// </summary>
[DataContract("DecalDBufferAsset")]
[AssetDescription(".sddecaldbuffer")]
[AssetContentType(typeof(Decal))]
[AssetFormatVersion("IINT.DecalDBuffer", "1.0.0.0")]
[Display(100, "IINT.DecalDBuffer")]
public class DecalDBufferAsset : Asset
{
    
}
