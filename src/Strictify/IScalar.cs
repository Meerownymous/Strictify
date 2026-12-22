namespace Strictify;

/// <summary>One value that the code gives.</summary>
public interface IScalar<out T>
{
    /// <summary>The value.</summary>
    T Value();
}
