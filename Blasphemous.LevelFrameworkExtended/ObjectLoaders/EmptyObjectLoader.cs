using Blasphemous.Framework.Levels.Loaders;
using System.Collections;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Loads no object because the <c>empty</c> creator is valid only for modifications.
/// </summary>
internal sealed class EmptyObjectLoader : ILoader
{
    /// <inheritdoc/>
    public GameObject Result => null;

    /// <inheritdoc/>
    public IEnumerator Apply()
    {
        yield break;
    }
}
