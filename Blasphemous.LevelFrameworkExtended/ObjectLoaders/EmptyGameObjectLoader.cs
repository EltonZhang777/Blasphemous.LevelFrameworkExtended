using Blasphemous.Framework.Levels.Loaders;
using System.Collections;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Loads a bare <see cref="GameObject"/> for creators that supply their own collider.
/// </summary>
/// <remarks>
/// Unlike <see cref="EmptyObjectLoader"/>, this loader returns a real object, so the creator can
/// be used for additions. That loader stays <c>null</c> because the <c>empty</c> creator is valid
/// only for modifications.
/// </remarks>
internal sealed class EmptyGameObjectLoader : ILoader
{
    /// <inheritdoc/>
    public GameObject Result { get; private set; }

    /// <inheritdoc/>
    public IEnumerator Apply()
    {
        Result = new GameObject();
        yield break;
    }
}
