using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Loaders;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.ObjectLoaders;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Blasphemous.ModdingAPI;
using System.Collections;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>Defines one registered Level Framework object creator.</summary>
/// <param name="id">The registered object type.</param>
/// <param name="loader">Loads the source object.</param>
/// <param name="modifier">Applies changes to the loaded object.</param>
internal class LevelObject(string id, ILoader loader, IModifier modifier)
{
    /// <summary>Gets whether a source object is being loaded from a scene.</summary>
    internal static bool IsLoadingSceneObject { get; private set; }

    public string id = id;
    public ILoader loader = loader;
    public IModifier modifier = modifier;

    /// <summary>Registers this object creator with the mod service provider.</summary>
    /// <remarks>
    /// A modifier that adopts <see cref="IPropertiesContract"/> is wrapped so its properties are
    /// parsed before its own logic runs. Every other modifier is registered exactly as before, so
    /// an unmarked creator cannot enter that path.
    /// </remarks>
    /// <param name="provider">The provider that stores object creators.</param>
    public void Register(ModServiceProvider provider)
    {
        IModifier registered = modifier is IPropertiesContract consumer
            ? new PropertiesContractDecorator(consumer)
            : modifier;
        provider.RegisterObjectCreator(id, new ObjectCreator(new SceneLoaderScope(loader), registered));
    }

    /// <summary>Tracks scene loading while delegating to the wrapped loader.</summary>
    /// <param name="inner">The loader to wrap.</param>
    private sealed class SceneLoaderScope(ILoader inner) : ILoader
    {
        /// <summary>Gets the object produced by the wrapped loader.</summary>
        public GameObject Result => inner.Result;

        /// <summary>Runs the wrapped loader and tracks active scene loads.</summary>
        public IEnumerator Apply()
        {
            bool loadsSceneObject = inner is SceneLoader || inner is CompositeLoader || inner is ISceneLoadingLoader;
            if (loadsSceneObject)
                IsLoadingSceneObject = true;

            try
            {
                yield return inner.Apply();
            }
            finally
            {
                if (loadsSceneObject)
                    IsLoadingSceneObject = false;
            }
        }
    }
}
