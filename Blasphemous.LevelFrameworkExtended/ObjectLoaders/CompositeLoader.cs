using Blasphemous.Framework.Levels.Loaders;
using System.Collections;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Loads a base object and attaches another scene object to it.
/// </summary>
public class CompositeLoader : ILoader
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
        IEnumerator baseRoutine = _base.Apply();
        while (baseRoutine.MoveNext())
            yield return baseRoutine.Current;

        Result = _base.Result;
        if (Result == null)
            yield break;

        IEnumerator additionRoutine = _addition.Apply();
        while (additionRoutine.MoveNext())
            yield return additionRoutine.Current;

        if (_addition.Result == null)
            yield break;

        _addition.Result.transform.SetParent(Result.transform);
        _addition.Result.transform.localPosition = Vector3.zero;
        _addition.Result.SetActive(true);
    }
}
