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
    private readonly bool _preserveOffset;

    /// <inheritdoc/>
    public GameObject Result { get; private set; }

    /// <summary>
    /// Creates a loader that attaches the addition under the base object.
    /// </summary>
    /// <param name="baseLoader">The loader whose result becomes the placement root.</param>
    /// <param name="additionLoader">The loader whose result is attached below the base.</param>
    /// <param name="preserveOffset">
    /// When <see langword="true"/>, the addition keeps the offset it has relative to the base in
    /// the loader's own coordinate space instead of being moved to the base origin.
    /// </param>
    public CompositeLoader(ILoader baseLoader, ILoader additionLoader, bool preserveOffset = false)
    {
        _base = baseLoader;
        _addition = additionLoader;
        _preserveOffset = preserveOffset;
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

        _addition.Result.transform.SetParent(Result.transform, true);
        if (!_preserveOffset)
            _addition.Result.transform.localPosition = Vector3.zero;
        _addition.Result.SetActive(true);
    }
}
