using NUnit.Framework;
using NUnit.Framework.Legacy;

// Operators and implicit conversion only, no Equals override.
public class OpsOnly
{
    public int Value;
    public static implicit operator OpsOnly(int v) => new() { Value = v };
    public static bool operator ==(OpsOnly a, OpsOnly b) => a?.Value == b?.Value;
    public static bool operator !=(OpsOnly a, OpsOnly b) => !(a == b);
}

// Operators, implicit conversion and Equals/IEquatable.
public class WithEquals : System.IEquatable<WithEquals>
{
    public int Value;
    public static implicit operator WithEquals(int v) => new() { Value = v };
    public static bool operator ==(WithEquals a, WithEquals b) => a?.Value == b?.Value;
    public static bool operator !=(WithEquals a, WithEquals b) => !(a == b);
    public bool Equals(WithEquals other) => other is not null && other.Value == Value;
    public override bool Equals(object obj) => obj is WithEquals o && Equals(o);
    public override int GetHashCode() => Value;
}

public class Tests
{
    static readonly OpsOnly Ops = 4;
    static readonly WithEquals Eq = 4;

    [Test] public void OpsOnly_Operator() => Assert.That(Ops == 4);
    [Test] public void OpsOnly_ClassicAreEqual() => ClassicAssert.AreEqual(4, Ops);
    [Test] public void OpsOnly_ClassicAreEqual_Reversed() => ClassicAssert.AreEqual(Ops, 4);
    [Test] public void OpsOnly_IsEqualTo() => Assert.That(Ops, Is.EqualTo(4));
    [Test] public void OpsOnly_IsEqualTo_Converted() => Assert.That(Ops, Is.EqualTo((OpsOnly)4));
    [Test] public void OpsOnly_xUnitEqual() => Xunit.Assert.Equal(4, Ops);

    [Test] public void WithEquals_Operator() => Assert.That(Eq == 4);
    [Test] public void WithEquals_ClassicAreEqual() => ClassicAssert.AreEqual(4, Eq);
    [Test] public void WithEquals_ClassicAreEqual_Reversed() => ClassicAssert.AreEqual(Eq, 4);
    [Test] public void WithEquals_IsEqualTo() => Assert.That(Eq, Is.EqualTo(4));
    [Test] public void WithEquals_IsEqualTo_Converted() => Assert.That(Eq, Is.EqualTo((WithEquals)4));
    [Test] public void WithEquals_xUnitEqual() => Xunit.Assert.Equal(4, Eq);
}
