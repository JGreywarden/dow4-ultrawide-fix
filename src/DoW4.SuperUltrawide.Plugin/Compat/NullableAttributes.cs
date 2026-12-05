// los ensamblados de interop exponen como públicos sus propios NullableAttribute y
// NullableContextAttribute, con constructores que el compilador no sabe usar (error CS0656).
// al definirlos aquí el compilador usa estos y nullable puede seguir activado en el plugin.
namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.All, Inherited = false)]
internal sealed class NullableAttribute : Attribute
{
    public NullableAttribute(byte flag)
    {
        NullableFlags = new[] { flag };
    }

    public NullableAttribute(byte[] flags)
    {
        NullableFlags = flags;
    }

    public byte[] NullableFlags { get; }
}

[AttributeUsage(AttributeTargets.All, Inherited = false)]
internal sealed class NullableContextAttribute : Attribute
{
    public NullableContextAttribute(byte flag)
    {
        Flag = flag;
    }

    public byte Flag { get; }
}
