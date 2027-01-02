using Blasphemous.LevelFrameworkExtended.ObjectLoaders;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.DonorLoaderRuntimeApiTests;

/// <summary>
/// Guards the donor loader's use of Unity's runtime scene API. The compile-time GameLibs
/// reference is publicized while the runtime UnityEngine.CoreModule keeps Scene.handle internal,
/// so an IL-level check catches a regression without launching the game.
/// </summary>
public class DonorLoaderRuntimeApiTests
{
    private static readonly OpCode[] OneByteOpCodes = new OpCode[256];
    private static readonly OpCode[] TwoByteOpCodes = new OpCode[256];

    static DonorLoaderRuntimeApiTests()
    {
        foreach (FieldInfo field in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (!(field.GetValue(null) is OpCode operation))
            {
                continue;
            }

            ushort value = unchecked((ushort)operation.Value);
            if (value < 0x100)
            {
                OneByteOpCodes[value] = operation;
            }
            else if ((value & 0xFF00) == 0xFE00)
            {
                TwoByteOpCodes[value & 0xFF] = operation;
            }
        }
    }

    [Fact]
    public void SceneIdentityNeverCallsTheRuntimeInaccessibleHandleGetter()
    {
        List<string> calls = GetCalledMembers(typeof(DonorLoader));

        Assert.Contains("System.Object.GetHashCode", calls);
        Assert.DoesNotContain(calls, name => name == "UnityEngine.SceneManagement.Scene.get_handle");
    }

    private static List<string> GetCalledMembers(Type root)
    {
        const BindingFlags declared =
            BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static
            | BindingFlags.Public | BindingFlags.NonPublic;
        List<string> calls = new();
        foreach (Type type in WithNestedTypes(root))
        {
            foreach (MethodBase method in type.GetMethods(declared))
            {
                byte[]? il = method.GetMethodBody()?.GetILAsByteArray();
                if (il == null)
                {
                    continue;
                }

                int index = 0;
                while (index < il.Length)
                {
                    OpCode operation = il[index] == 0xFE
                        ? TwoByteOpCodes[il[++index]]
                        : OneByteOpCodes[il[index]];
                    index++;

                    int operandSize = GetOperandSize(operation.OperandType, il, index);
                    if (operation.OperandType == OperandType.InlineMethod)
                    {
                        MethodBase? callee = ResolveMethod(method, BitConverter.ToInt32(il, index));
                        if (callee?.DeclaringType != null)
                        {
                            calls.Add(callee.DeclaringType.FullName + "." + callee.Name);
                        }
                    }

                    index += operandSize;
                }
            }
        }

        return calls;
    }

    private static IEnumerable<Type> WithNestedTypes(Type type)
    {
        yield return type;
        foreach (Type nested in type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            foreach (Type descendant in WithNestedTypes(nested))
            {
                yield return descendant;
            }
        }
    }

    private static MethodBase? ResolveMethod(MethodBase caller, int token)
    {
        return caller.Module.ResolveMethod(token, null, null);
    }

    private static int GetOperandSize(OperandType operandType, byte[] il, int offset)
    {
        return operandType switch
        {
            OperandType.InlineNone => 0,
            OperandType.ShortInlineBrTarget
                or OperandType.ShortInlineI
                or OperandType.ShortInlineVar => 1,
            OperandType.InlineVar => 2,
            OperandType.InlineBrTarget
                or OperandType.InlineField
                or OperandType.InlineI
                or OperandType.InlineMethod
                or OperandType.InlineSig
                or OperandType.InlineString
                or OperandType.InlineTok
                or OperandType.InlineType
                or OperandType.ShortInlineR => 4,
            OperandType.InlineI8 or OperandType.InlineR => 8,
            OperandType.InlineSwitch => 4 + (4 * BitConverter.ToInt32(il, offset)),
            _ => throw new NotSupportedException("Unsupported IL operand type " + operandType + ".")
        };
    }
}
