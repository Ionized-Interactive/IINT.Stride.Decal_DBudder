using Stride.Engine;
using Stride.Engine.Gizmos;
using Stride.Assets.Editor.AssetEditors.Gizmos;

namespace IINT.DecalDBuffer.Editor;

/// <summary>
/// A billboard drawn at the entity in the scene editor, so the component shows where it is.
/// </summary>
[GizmoComponent(typeof(DecalComponent), true)]
public class DecalDBufferComponentGizmo : BillboardingGizmo<DecalComponent>
{
    public DecalDBufferComponentGizmo(EntityComponent component)
        : base(component, "IINT.DecalDBuffer", DecalDBufferEditorPlugin.LoadResource("DecalDBufferGizmo.png"))
    {
    }
}
