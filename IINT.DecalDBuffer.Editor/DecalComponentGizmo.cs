using Stride.Assets.Editor.AssetEditors.Gizmos;
using Stride.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Engine.Gizmos;
using Stride.Graphics;
using Stride.Graphics.GeometricPrimitives;
using Stride.Rendering;
using Stride.Rendering.Materials;
using Stride.Rendering.Materials.ComputeColors;
using System.Diagnostics.CodeAnalysis;
using static Stride.Core.BuildEngine.Builder;

namespace IINT.DecalDBuffer.Editor;

/// <summary>
/// A billboard drawn at the entity in the scene editor, so the component shows where it is.
/// </summary>
[GizmoComponent(typeof(DecalComponent), true)]
public class DecalComponentGizmo : IEntityGizmo
{
#pragma warning disable CS8618
    public DecalComponentGizmo(DecalComponent component)
#pragma warning restore CS8618 
    {
        _decal = component;
    }

    bool _isSelected;
    DecalComponent _decal;
    ModelComponent _bbox;
    Material _matDefault;
    Material _matSelected;

    public bool IsSelected
    {
        get
        {
            return _isSelected;
        }
        set
        {
            _isSelected = value;
            _bbox.Materials[0] = value ? _matSelected : _matDefault;
            _bbox.Enabled = _isSelected || _isEnabled;
        }
    }

    bool _isEnabled;
    public bool IsEnabled
    {
        get
        {
            return _isEnabled;
        }
        set
        {
            _bbox.Enabled = value;
            _isEnabled = value;
        }
    }
    public float SizeFactor { get; set; }

    public void Dispose()
    {
        _bbox.Entity.Scene = null;
        _bbox.Entity.Dispose();
    }

    public bool HandlesComponentId(OpaqueComponentId pickedComponentId, [MaybeNullWhen(false)] out Entity selection)
    {
        if (pickedComponentId.Match(_bbox))
        {
            selection = _decal.Entity;
            return true;
        }
        selection = null;
        return false;
    }

    public void Initialize(IServiceRegistry services, Scene editorScene)
    {
        var graphicsDevice = services.GetSafeServiceAs<IGraphicsDeviceService>().GraphicsDevice;

        var sphere = GeometricPrimitive.Cube.New(graphicsDevice);

        var vertexBuffer = sphere.VertexBuffer;
        var indexBuffer = sphere.IndexBuffer;
        var vertexBufferBinding = new VertexBufferBinding(vertexBuffer, new VertexPositionNormalTexture().GetLayout(), vertexBuffer.ElementCount);
        var indexBufferBinding = new IndexBufferBinding(indexBuffer, sphere.IsIndex32Bits, indexBuffer.ElementCount);

        _matDefault = Material.New(graphicsDevice, new MaterialDescriptor
        {
            Attributes =
            {
                Emissive = new MaterialEmissiveMapFeature(new ComputeColor(new Color4(0.75f,0.25f,0.25f,0.05f).ToColorSpace(graphicsDevice.ColorSpace))) { UseAlpha = true },
                Transparency = new MaterialTransparencyBlendFeature()
            },
        });

        _matSelected = Material.New(graphicsDevice, new MaterialDescriptor
        {
            Attributes =
            {
                Emissive = new MaterialEmissiveMapFeature(new ComputeColor(new Color4(1.0f,0.25f,0.25f,0.05f).ToColorSpace(graphicsDevice.ColorSpace))) { UseAlpha = true },
                Transparency = new MaterialTransparencyBlendFeature()
            },
        });

        _bbox = new ModelComponent
        {
            Model = new Model
            {
                (_isSelected ? _matSelected : _matDefault),
                new Mesh
                {
                    Draw = new MeshDraw
                    {
                        StartLocation = 0,
                        PrimitiveType = PrimitiveType.TriangleList,
                        VertexBuffers = new[] { vertexBufferBinding },
                        IndexBuffer = indexBufferBinding,
                        DrawCount = indexBuffer.ElementCount,
                    }
                }
            },
            RenderGroup = IEntityGizmo.PickingRenderGroup, // This RenderGroup allows scene picking/selection, use a different one if you don't want selection
            Enabled = _isSelected || _isEnabled
        };

        var entity = new Entity($"{nameof(Decal)} for {_decal.Entity.Name}") { _bbox };
        entity.Transform.UseTRS = false; // We're controlling the matrix directly in this case
        entity.Scene = editorScene;

        vertexBuffer.DisposeBy(entity);
        indexBuffer.DisposeBy(entity); // Attach buffers to the entity for manual disposal later
    }

    public void Update()
    {
        _bbox.Entity.Transform.LocalMatrix = _decal.Entity.Transform.WorldMatrix;
    }
}
