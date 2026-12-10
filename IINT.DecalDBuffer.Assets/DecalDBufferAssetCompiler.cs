using Stride.Core.Assets;
using Stride.Core.Assets.Compiler;
using Stride.Core.BuildEngine;
using Stride.Core.Serialization;
using Stride.Core.Serialization.Contents;
using System.Threading.Tasks;

namespace IINT.DecalDBuffer.Assets;

[AssetCompiler(typeof(DecalAsset), typeof(AssetCompilationContext))]
public class DecalDBufferAssetCompiler : AssetCompilerBase
{
    // The types of the asset whose references (to a texture, a model, another asset of the plugin) the game needs at
    // runtime: the build compiles the assets they reference into the game too. This asset holds none yet; without
    // this, a reference added to it later fails the game build with "Could not find content [...], referenced by [...}".
    public override IEnumerable<Type> GetRuntimeTypes(AssetItem assetItem)
    {
        yield return typeof(DecalAsset);
    }

    protected override void Prepare(AssetCompilerContext context, AssetItem assetItem, string targetUrlInStorage, AssetCompilerResult result)
    {
        result.BuildSteps = new AssetBuildStep(assetItem);
        // An asset being compiled belongs to a package
        result.BuildSteps.Add(new DecalDBufferCommand(targetUrlInStorage, (DecalAsset)assetItem.Asset, assetItem.Package!));
    }

    public override IEnumerable<ObjectUrl> GetInputFiles(AssetItem assetItem)
    {
        var asset = (DecalAsset)assetItem.Asset;
        var materialUrl = AttachedReferenceManager.GetUrl(asset.Material);
#pragma warning disable CS8604
        yield return new ObjectUrl(UrlType.Content, materialUrl);
#pragma warning restore CS8604
    }

    private class DecalDBufferCommand : AssetCommand<DecalAsset>
    {
        public DecalDBufferCommand(string url, DecalAsset parameters, IAssetFinder assetFinder)
            : base(url, parameters, assetFinder)
        {
        }

        protected override Task<ResultStatus> DoCommandOverride(ICommandContext commandContext)
        {
            var contentManager = new ContentManager(MicrothreadLocalDatabases.ProviderService);
            contentManager.Save(Url, new Decal { Material = Parameters.Material });
            return Task.FromResult(ResultStatus.Successful);
        }
    }
}
