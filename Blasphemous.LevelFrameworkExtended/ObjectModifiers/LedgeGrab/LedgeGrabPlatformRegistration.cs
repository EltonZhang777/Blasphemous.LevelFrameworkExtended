#nullable enable
using Blasphemous.Framework.Levels.Loaders;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>
/// Explicit opt-in used only at the checked platform creator sites in the registration table.
/// </summary>
internal static class LedgeGrabPlatformRegistration
{
    /// <summary>Wraps one allowlisted property-bound platform modifier.</summary>
    /// <param name="id">The platform registration id; must be in the frozen allowlist.</param>
    /// <param name="loader">The original loader, retained unchanged.</param>
    /// <param name="platform">The original property-bound platform modifier.</param>
    /// <returns>A level object whose modifier composes the optional grab around the original.</returns>
    /// <exception cref="InvalidOperationException">The id is not explicitly allowlisted.</exception>
    internal static LevelObject Create(string id, ILoader loader, IPropertiesContract platform)
    {
        if (!LedgeGrabPlatformAllowlist.IsAllowed(id))
        {
            throw new InvalidOperationException(
                $"Ledge grab cannot be composed for '{id}': the registration is not in the frozen allowlist.");
        }

        return new LevelObject(id, loader, new LedgeGrabPlatformModifier(platform));
    }
}
