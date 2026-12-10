using System.Threading.Tasks;
using Stride.Core.Assets;
using Stride.Core.Assets.Compiler;
using Stride.Core.BuildEngine;
using Stride.Core.Serialization.Contents;

namespace IINT.DecalDBuffer.Assets;

[AssetCompiler(typeof(DecalDBufferAsset), typeof(AssetCompilationContext))]
public class DecalDBufferAssetCompiler : AssetCompilerBase
{
    // The types of the asset whose references (to a texture, a model, another asset of the plugin) the game needs at
    // runtime: the build compiles the assets they reference into the game too. This asset holds none yet; without
    // this, a reference added to it later fails the game build with "Could not find content [...], referenced by [...]".
    public override IEnumerable<Type> GetRuntimeTypes(AssetItem assetItem)
    {
        yield return typeof(DecalDBufferAsset);
    }

    protected override void Prepare(AssetCompilerContext context, AssetItem assetItem, string targetUrlInStorage, AssetCompilerResult result)
    {
        result.BuildSteps = new AssetBuildStep(assetItem);
        // An asset being compiled belongs to a package
        result.BuildSteps.Add(new DecalDBufferCommand(targetUrlInStorage, (DecalDBufferAsset)assetItem.Asset, assetItem.Package!));
    }

    private class DecalDBufferCommand : AssetCommand<DecalDBufferAsset>
    {
        public DecalDBufferCommand(string url, DecalDBufferAsset parameters, IAssetFinder assetFinder)
            : base(url, parameters, assetFinder)
        {
        }

        protected override Task<ResultStatus> DoCommandOverride(ICommandContext commandContext)
        {
            var contentManager = new ContentManager(MicrothreadLocalDatabases.ProviderService);
            contentManager.Save(Url, new DecalDBufferData { Speed = Parameters.Speed });
            return Task.FromResult(ResultStatus.Successful);
        }
    }
}
