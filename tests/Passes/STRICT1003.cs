namespace Passes.STRICT1003;

// The base class of a package brings the interface.
public sealed class Signed() : Facts.FactEnvelope(() => true);

// The test class of xunit needs none.
public sealed class SignedTests
{
    [Xunit.Fact]
    public void Signed_Holds() => Xunit.Assert.True(new Signed().Holds());
}

// A using ends the stretch that the class stands for.
public sealed class Lease : System.IDisposable
{
    public void Dispose() { }
}

// .NET knows the class by its abstract base class.
public sealed class Renamer : System.Linq.Expressions.ExpressionVisitor;

public sealed class CentsConverter : System.Text.Json.Serialization.JsonConverter<int>
{
    public override int Read(ref System.Text.Json.Utf8JsonReader reader, System.Type type, System.Text.Json.JsonSerializerOptions options) =>
        reader.GetInt32();

    public override void Write(System.Text.Json.Utf8JsonWriter writer, int value, System.Text.Json.JsonSerializerOptions options) =>
        writer.WriteNumberValue(value);
}
