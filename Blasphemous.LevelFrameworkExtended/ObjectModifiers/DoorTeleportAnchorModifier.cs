using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Blasphemous.ModdingAPI;
using Framework.FrameworkCore;
using Tools.Level.Interactables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Configures a door clone as a teleport anchor, or leaves it in place and inert when the
/// configuration is invalid.
/// </summary>
/// <remarks>
/// The arrival point is written in the door clone's local space, so a placement rotation or scale
/// moves the arrival point with the door. A failed configuration is never thrown: the Door
/// component and the interaction children are disabled instead, and the level keeps loading.
/// </remarks>
public class DoorTeleportAnchorModifier : IModifier, IPropertiesContract
{
    /// <summary>The registered type id of a door teleport anchor.</summary>
    public const string TypeId = "interactable-doorTeleportAnchor";

    private const string InteractableChildName = "Interactable";
    private const string InteractorChildName = "Interactor";

    /// <summary>
    /// Parses this object's properties, reports their diagnostics and delegates.
    /// This overload exists for callers that do not go through the registration path.
    /// </summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        PropertiesDiagnosticLog.Report(data.id, parsed.Diagnostics);
        Apply(obj, data, parsed);
    }

    /// <summary>
    /// Configures the door from already parsed properties, using the <c>id</c> of the level edit as
    /// the door's identificative name.
    /// </summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        if (obj == null)
        {
            LogFailure(data, "the loaded object is null, so it cannot be configured.");
            return;
        }

        obj.name = $"Door[{data.id}]";

        PropertiesBindResult<DoorTeleportAnchorProperties> bound =
            PropertiesBinder.Bind<DoorTeleportAnchorProperties>(parsed);
        PropertiesDiagnosticLog.Report(data.id, bound.Diagnostics);

        Door door = obj.GetComponent<Door>();
        if (door == null)
        {
            MakeInert(obj, null);
            LogFailure(data, "the loaded object has no Door component.");
            return;
        }

        DoorTeleportAnchorProperties props = bound.Value;
        if (props == null)
        {
            MakeInert(obj, door);
            LogFailure(data, "the properties could not be bound.");
            return;
        }

        string error;
        if (!props.TryValidate(out error))
        {
            MakeInert(obj, door);
            LogFailure(data, error);
            return;
        }

        Transform spawnPoint = door.spawnPoint;
        if (spawnPoint == null)
        {
            MakeInert(obj, door);
            LogFailure(data, "the Door component has no spawn point.");
            return;
        }

        door.identificativeName = data.id;
        door.targetScene = props.TargetScene;
        door.targetDoor = props.TargetDoor;
        door.exitOrientation = props.ExitOrientation == "left"
            ? EntityOrientation.Left
            : EntityOrientation.Right;
        spawnPoint.localPosition = new Vector3(
            props.SpawnOffsetX.Value,
            props.SpawnOffsetY.Value,
            0f);
        DoorTeleportAnchorRegistry.Register(door);
    }

    /// <summary>
    /// Leaves the object in the scene but disables the door and its interaction points.
    /// </summary>
    /// <param name="obj">The loaded object.</param>
    /// <param name="door">The door component, or <see langword="null"/> when it was missing.</param>
    internal static void MakeInert(GameObject obj, Door door)
    {
        if (door != null)
        {
            door.enabled = false;
        }

        DisableChild(obj, InteractableChildName);
        DisableChild(obj, InteractorChildName);
    }

    /// <summary>Disables every collider and behaviour on one named child.</summary>
    /// <param name="obj">The loaded object that may hold the child.</param>
    /// <param name="childName">Name of the child to disable.</param>
    private static void DisableChild(GameObject obj, string childName)
    {
        if (obj == null || obj.transform == null)
        {
            return;
        }

        Transform child = obj.transform.Find(childName);
        if (child == null)
        {
            return;
        }

        Collider2D[] colliders = child.GetComponents<Collider2D>();
        if (colliders != null)
        {
            foreach (Collider2D collider in colliders)
            {
                if (collider != null)
                {
                    collider.enabled = false;
                }
            }
        }

        Behaviour[] behaviours = child.GetComponents<Behaviour>();
        if (behaviours != null)
        {
            foreach (Behaviour behaviour in behaviours)
            {
                if (behaviour != null)
                {
                    behaviour.enabled = false;
                }
            }
        }
    }

    /// <summary>Reports one configuration failure without throwing.</summary>
    /// <param name="data">Level data whose type and instance id name the object.</param>
    /// <param name="detail">What was wrong and what was done about it.</param>
    private static void LogFailure(ObjectData data, string detail)
    {
        ModLog.Error($"{data.type} '{data.id}': {detail} "
            + "The door teleport anchor was left in place and made inert.");
    }
}
