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
    /// When <see langword="true"/>, the addition keeps the world-space offset it had relative to
    /// the base in the donor scene (for example the altar art about five units above its
    /// interaction root) instead of being moved to the base origin. Both loaders must return
    /// clones at their original world positions for that difference to be the donor offset;
    /// <see cref="DonorLoader"/> does, the framework's <c>SceneLoader</c> does not (its clone
    /// keeps the donor's local coordinates under <c>Main.Instance.transform</c>).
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

        // worldPositionStays: true turns the difference between the two donor world positions
        // into the addition's local position. The framework later moves the finished template to
        // the origin; children keep this local offset and every placement carries it along.
        _addition.Result.transform.SetParent(Result.transform, true);
        if (!_preserveOffset)
            _addition.Result.transform.localPosition = Vector3.zero;
        _addition.Result.SetActive(true);
    }
}
