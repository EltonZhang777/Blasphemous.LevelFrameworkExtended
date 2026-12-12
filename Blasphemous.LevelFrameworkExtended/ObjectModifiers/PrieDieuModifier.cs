using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Places a Prie-Dieu clone with its own save identity.
/// </summary>
/// <remarks>
/// The checkpoint behaviour comes from the donor's own <c>PrieDieu</c> component, so nothing is
/// reimplemented here. The donor stores a fixed <c>UniqueId</c>; rewriting it from the edit id is
/// what keeps two placed shrines from sharing one "lighted" record.
/// </remarks>
internal sealed class PrieDieuModifier : IModifier
{
    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.type;
        DonorIdentity.Assign(obj, data.id, data.type);
    }
}
