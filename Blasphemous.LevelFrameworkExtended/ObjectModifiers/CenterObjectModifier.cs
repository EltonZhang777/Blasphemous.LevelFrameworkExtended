using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Names a grouped object and places its rendered bounds at the requested position
/// </summary>
public class CenterObjectModifier : IModifier
{
    private readonly string _name;
    private readonly HashSet<string> _children;

    /// <summary>
    /// Creates a modifier with the specified object name and optional child selectors
    /// </summary>
    public CenterObjectModifier(string name, params string[] children)
    {
        _name = name;
        _children = new HashSet<string>(children);
    }

    /// <summary>
    /// Reanchors the clone so <c>data.position</c> is the center of its rendered art
    /// </summary>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = _name;

        for (int i = obj.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = obj.transform.GetChild(i);
            if (_children.Count > 0 && !_children.Contains(Selector(child)))
            {
                child.gameObject.SetActive(false);
            }
        }

        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        obj.transform.position += (Vector3)data.position - bounds.center;
    }

    private static string Selector(Transform child)
    {
        Vector3 position = child.localPosition;
        return string.Format(CultureInfo.InvariantCulture, "{0}@{1:R},{2:R}", child.name, position.x, position.y);
    }
}
