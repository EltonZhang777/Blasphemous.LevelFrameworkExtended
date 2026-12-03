using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Centers a grouped object and adds static collision for its solid areas
/// </summary>
public class CenteredColliderModifier : IModifier
{
    private readonly CenterObjectModifier _center;
    private readonly Rect[] _solidAreas;
    private readonly Vector2[][] _solidPolygons;

    /// <summary>
    /// Creates a centered collider modifier with solid areas in the source object's local space
    /// </summary>
    public CenteredColliderModifier(string name, Rect[] solidAreas, params string[] children)
        : this(name, solidAreas, new Vector2[][] { }, children) { }

    /// <summary>
    /// Creates a centered collider modifier with rectangular and polygonal solid areas in the source object's local space
    /// </summary>
    public CenteredColliderModifier(string name, Rect[] solidAreas, Vector2[][] solidPolygons, params string[] children)
    {
        _center = new CenterObjectModifier(name, children);
        _solidAreas = solidAreas;
        _solidPolygons = solidPolygons;
    }

    /// <summary>
    /// Applies centering and non-trigger collision on the solid floor layer
    /// </summary>
    public void Apply(GameObject obj, ObjectData data)
    {
        _center.Apply(obj, data);

        if (obj.GetComponentsInChildren<Renderer>().Length == 0)
        {
            return;
        }

        obj.layer = LayerMask.NameToLayer("Floor");
        foreach (Rect area in _solidAreas)
        {
            BoxCollider2D collider = obj.AddComponent<BoxCollider2D>();
            collider.offset = area.center;
            collider.size = area.size;
        }

        foreach (Vector2[] area in _solidPolygons)
        {
            PolygonCollider2D collider = obj.AddComponent<PolygonCollider2D>();
            collider.pathCount = 1;
            collider.SetPath(0, area);
        }
    }
}
