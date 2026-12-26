namespace Turkish.HRSolutions.Tools;

/// <summary>
/// The tool cannot do what was asked. The message says what is missing and how to correct it.
/// </summary>
public sealed class ToolRefusalException : Exception
{
    /// <summary>Creates the exception without a message.</summary>
    public ToolRefusalException()
    {
    }

    /// <summary>Creates the exception with the message that the user sees.</summary>
    public ToolRefusalException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with the message that the user sees and its cause.</summary>
    public ToolRefusalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
