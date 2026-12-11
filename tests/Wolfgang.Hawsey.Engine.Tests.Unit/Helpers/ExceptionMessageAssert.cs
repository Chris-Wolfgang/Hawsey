using System;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

/// <summary>
/// Checks that the engine explained an exception in its own words, without pinning
/// the wording: the message text is not part of the engine's contract, but an empty
/// one would leave a caller with nothing to show. Kills Stryker's string mutants,
/// which replace each message with <c>""</c>.
/// </summary>
internal static class ExceptionMessageAssert
{
    /// <summary>
    /// Asserts <paramref name="exception"/> carries a non-blank message.
    /// </summary>
    public static void HasOwnMessage(InvalidOperationException exception)
    {
        Assert.False
        (
            string.IsNullOrWhiteSpace(exception.Message),
            "The exception has no message of its own."
        );
    }



    /// <summary>
    /// Asserts <paramref name="exception"/> says more than the runtime adds by itself
    /// (the parameter name and actual value), on every target framework.
    /// </summary>
    public static void HasOwnMessage(ArgumentOutOfRangeException exception)
    {
        var runtimeOnly = new ArgumentOutOfRangeException(exception.ParamName, exception.ActualValue, string.Empty).Message;

        Assert.NotEqual
        (
            runtimeOnly,
            exception.Message
        );
    }
}
