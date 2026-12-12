namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Marks a loader that opens a temporary scene, so the level-loading guards cover its whole run.
/// </summary>
/// <remarks>
/// <see cref="Components.LevelObject.SceneLoaderScope"/> raises <c>IsLoadingSceneObject</c> for a
/// loader that opens a scene additively, which is what keeps camera cleanup out of a temporary
/// scene. A loader implementing this interface is treated the same way without duplicating the
/// flag logic inside the loader itself.
/// </remarks>
internal interface ISceneLoadingLoader
{
}
