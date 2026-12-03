using Blasphemous.Framework.Levels.Loaders;
using System.Collections;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Loads a base object and attaches another scene object to it.
/// </summary>
internal sealed class CompositeLoader : ILoader
{
    private readonly ILoader _base;
    private readonly ILoader _addition;

    /// <inheritdoc/>
    public GameObject Result { get; private set; }

    /// <summary>
    /// Creates a loader that attaches the addition under the base object.
    /// </summary>
    public CompositeLoader(ILoader baseLoader, ILoader additionLoader)
    {
        _base = baseLoader;
        _addition = additionLoader;
    }

    /// <inheritdoc/>
    public IEnumerator Apply()
    {
        yield return _base.Apply();

        Result = _base.Result;
        if (Result == null)
            yield break;

        yield return _addition.Apply();

        if (_addition.Result == null)
            yield break;

        _addition.Result.transform.SetParent(Result.transform);
        _addition.Result.transform.localPosition = Vector3.zero;
        _addition.Result.SetActive(true);
    }
}
