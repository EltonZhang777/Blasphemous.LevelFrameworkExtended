using Blasphemous.Framework.Levels.Loaders;
using Blasphemous.ModdingAPI;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Loads a donor object by walking literal object names inside a donor scene.
/// </summary>
/// <remarks>
/// <para>
/// The framework's <see cref="SceneLoader"/> accepts index syntax (<c>{0}</c>) and dereferences the
/// found object before checking it, so a path that no longer matches either selects the wrong
/// object or throws. A donor must be a specific named object: the prie-dieu must be
/// <c>ACT_PrieDieu</c>, not whichever interactable happens to sit first. This loader therefore
/// walks exact names and reports a miss instead of guessing.
/// </para>
/// <para>
/// The temporary scene is opened additively with every root disabled, the named object is
/// instantiated while it is inactive, and the scene is unloaded. <see cref="IsLoadingDonorScene"/>
/// stays set for that whole window so the level initializer and camera patches skip work that
/// belongs to the real level, not to a donor scene.
/// </para>
/// <para>
/// The clone is moved to the donor's world position. <c>Object.Instantiate</c> without a parent
/// copies the donor's local position into the new root, which is wrong for a donor below a moved
/// scene root; two <see cref="DonorLoader"/> results then still share one coordinate system, so a
/// <see cref="CompositeLoader"/> can subtract them to recover the true donor offset. The
/// framework's <c>SceneLoader</c> clones under <c>Main.Instance.transform</c> and keeps local
/// coordinates, so it must not be mixed into such an offset.
/// </para>
/// </remarks>
internal sealed class DonorLoader : ILoader, ISceneLoadingLoader
{
    private readonly string _scene;
    private readonly string _path;

    /// <inheritdoc/>
    public GameObject Result { get; private set; }

    /// <summary>Gets whether a donor scene is currently open for a load.</summary>
    internal static bool IsLoadingDonorScene { get; private set; }

    /// <summary>Creates a loader for one named donor object.</summary>
    /// <param name="scene">Scene that holds the donor, such as <c>D01Z04S03_LOGIC</c>.</param>
    /// <param name="path">Slash-separated literal object names, outermost first.</param>
    internal DonorLoader(string scene, string path)
    {
        _scene = scene;
        _path = path;
    }

    /// <inheritdoc/>
    public IEnumerator Apply()
    {
        Result = null;
        IsLoadingDonorScene = true;
        try
        {
            int[] loadedBefore = GetLoadedSceneHandles();
            AsyncOperation load = SceneManager.LoadSceneAsync(_scene, LoadSceneMode.Additive);
            if (load == null)
            {
                ModLog.Error("Donor scene '" + _scene + "' could not be loaded for path '" + _path + "'.");
                yield break;
            }

            while (!load.isDone)
            {
                yield return null;
            }

            DonorSceneSelection selection = DonorSceneSelectionPolicy.Select(
                loadedBefore,
                GetLoadedSceneHandles());
            if (!selection.IsSelected)
            {
                ModLog.Error(
                    "Donor scene '" + _scene + "' for path '" + _path + "': " + selection.Diagnostic);
                yield break;
            }

            Scene donorScene;
            if (!TryFindLoadedScene(selection.Handle, out donorScene))
            {
                ModLog.Error(
                    "Donor scene '" + _scene + "' for path '" + _path
                    + "': the newly loaded handle " + selection.Handle + " is no longer a valid scene.");
                yield break;
            }

            // Only the scene added by this load is used. Its roots are stopped before reading;
            // an older same-name scene, including the level being played, is never touched.
            foreach (GameObject root in donorScene.GetRootGameObjects())
            {
                if (root.name.Length > 0 && root.name[0] != '=')
                {
                    root.SetActive(false);
                }
            }

            GameObject donor = FindDonor(donorScene);
            if (donor != null)
            {
                donor.SetActive(false);
                Result = Object.Instantiate(donor);
                // Instantiate without a parent copies the donor's local transform into the new root,
                // so a donor found below a moved root would otherwise land at its original local
                // coordinates instead of where that object really sits. Give the clone the donor's
                // world position: CompositeLoader with preserveOffset compares the two halves'
                // world positions, and both halves must be DonorLoaders for that difference to be
                // the real donor offset.
                Result.transform.position = donor.transform.position;
            }

            yield return null;
            AsyncOperation unload = SceneManager.UnloadSceneAsync(donorScene);
            if (unload != null)
            {
                while (!unload.isDone)
                {
                    yield return null;
                }
            }
        }
        finally
        {
            IsLoadingDonorScene = false;
        }
    }

    /// <summary>Snapshots the runtime-accessible identity of all scenes currently loaded.</summary>
    /// <remarks>
    /// <c>Scene.handle</c> is internal to Unity's assembly and throws <c>MethodAccessException</c>
    /// when this mod reads it at runtime, aborting the framework's sequential template-loading
    /// coroutine. <see cref="Scene.GetHashCode"/> is public and returns that same numeric scene
    /// identity in the game's Unity runtime, without crossing the assembly access boundary.
    /// </remarks>
    private static int[] GetLoadedSceneHandles()
    {
        int count = SceneManager.sceneCount;
        int[] handles = new int[count];
        for (int index = 0; index < count; index++)
        {
            handles[index] = GetSceneToken(SceneManager.GetSceneAt(index));
        }

        return handles;
    }

    /// <summary>Resolves a selected scene identity to its loaded scene without consulting any name.</summary>
    private static bool TryFindLoadedScene(int handle, out Scene scene)
    {
        int count = SceneManager.sceneCount;
        for (int index = 0; index < count; index++)
        {
            Scene candidate = SceneManager.GetSceneAt(index);
            if (GetSceneToken(candidate) == handle)
            {
                scene = candidate;
                return candidate.IsValid();
            }
        }

        scene = default(Scene);
        return false;
    }

    /// <summary>Gets the loaded scene's identity through a public Unity API.</summary>
    /// <remarks>
    /// <c>Scene.handle</c> is an internal getter in the runtime <c>UnityEngine.CoreModule</c>.
    /// The publicized compile-time reference lets that call compile, but Mono rejects it from this
    /// assembly with <c>MethodAccessException</c>. The public <see cref="object.GetHashCode"/>
    /// override returns the same stored handle token, so scene identity never touches the
    /// inaccessible getter.
    /// </remarks>
    private static int GetSceneToken(Scene scene)
    {
        return scene.GetHashCode();
    }

    /// <summary>Walks the parsed path and reports the first segment that does not exist.</summary>
    /// <param name="donorScene">Loaded donor scene to search.</param>
    /// <returns>The named object, or <see langword="null"/> after logging one diagnostic.</returns>
    private GameObject FindDonor(Scene donorScene)
    {
        if (!DonorPath.TryParse(_path, out string[] segments, out string error))
        {
            ModLog.Error("Donor '" + _scene + "': " + error);
            return null;
        }

        Transform current = null;
        for (int index = 0; index < segments.Length; index++)
        {
            string segment = segments[index];
            Transform next = index == 0
                ? FindRoot(donorScene, segment)
                : current.Find(segment);

            if (next == null)
            {
                string parent = index == 0
                    ? "the scene root"
                    : "'" + current.name + "'";
                ModLog.Error("Donor '" + _scene + "' path '" + _path + "': segment '" + segment
                    + "' was not found under " + parent + "; it holds: " + DescribeChildren(donorScene, current));
                return null;
            }

            current = next;
        }

        return current.gameObject;
    }

    /// <summary>Finds a root object by exact name, ignoring decoration markers.</summary>
    private static Transform FindRoot(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name)
            {
                return root.transform;
            }
        }

        return null;
    }

    /// <summary>Lists the names a parent holds, for the missing-segment diagnostic.</summary>
    private static string DescribeChildren(Scene scene, Transform parent)
    {
        if (parent == null)
        {
            StringBuilder roots = new();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.name.Length > 0 && root.name[0] == '=')
                {
                    continue;
                }

                if (roots.Length > 0)
                {
                    roots.Append(", ");
                }

                roots.Append(root.name);
            }

            return roots.Length == 0 ? "(none)" : roots.ToString();
        }

        StringBuilder names = new();
        for (int index = 0; index < parent.childCount; index++)
        {
            if (names.Length > 0)
            {
                names.Append(", ");
            }

            names.Append(parent.GetChild(index).name);
        }

        return names.Length == 0 ? "(none)" : names.ToString();
    }
}
