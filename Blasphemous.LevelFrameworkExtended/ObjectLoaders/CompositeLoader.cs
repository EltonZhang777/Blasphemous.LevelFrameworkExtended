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
    private readonly CompositeLifecycle<GameObject> _lifecycle;

    /// <inheritdoc/>
    public GameObject Result => _lifecycle.Result;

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
        _lifecycle = new CompositeLifecycle<GameObject>(
            preserveOffset,
            AttachAddition,
            DeactivateBase,
            DestroyBase);
    }

    /// <inheritdoc/>
    public IEnumerator Apply()
    {
        yield return _base.Apply();

        _lifecycle.AcceptBase(_base.Result);
        if (_lifecycle.Result == null)
            yield break;

        yield return _addition.Apply();

        _lifecycle.AcceptAddition(_addition.Result);
    }

    /// <summary>Attaches the completed addition below the accepted base.</summary>
    private static void AttachAddition(GameObject baseObject, GameObject addition, bool preserveOffset)
    {
        // worldPositionStays: true turns the difference between the two donor world positions
        // into the addition's local position. The framework later moves the finished template to
        // the origin; children keep this local offset and every placement carries it along.
        addition.transform.SetParent(baseObject.transform, true);
        if (!preserveOffset)
            addition.transform.localPosition = Vector3.zero;
        addition.SetActive(true);
    }

    /// <summary>Deactivates a base whose addition is missing.</summary>
    private static void DeactivateBase(GameObject baseObject)
    {
        baseObject.SetActive(false);
    }

    /// <summary>Destroys a base whose addition is missing.</summary>
    private static void DestroyBase(GameObject baseObject)
    {
        Object.Destroy(baseObject);
    }
}
