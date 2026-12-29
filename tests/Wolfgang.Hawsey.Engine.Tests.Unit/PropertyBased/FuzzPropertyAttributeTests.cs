using System;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.PropertyBased;

/// <summary>
/// Pins the <see cref="FuzzPropertyAttribute.MaxTestVariable"/> contract the weekly
/// fuzz workflow relies on. A parsing or variable-name regression would otherwise
/// silently shrink the long run to 100 cases.
/// </summary>
/// <remarks>
/// The environment variable is process-wide, so this class runs in a collection
/// with parallelization disabled and restores the original value after each case.
/// </remarks>
[Collection(nameof(FuzzEnvironmentCollection))]
public class FuzzPropertyAttributeTests
{
    [Theory]
    [InlineData("100000", 100000)]
    [InlineData("250", 250)]
    [InlineData(null, 100)]
    [InlineData("", 100)]
    public void Ctor_reads_MaxTest_from_the_environment_or_uses_100_when_it_is_not_set(string? value, int expected)
    {
        WithMaxTest(value, () => Assert.Equal(expected, new FuzzPropertyAttribute().MaxTest));
    }



    [Theory]
    [InlineData("not-a-number")]
    [InlineData("1,000,000")]
    [InlineData("1e6")]
    [InlineData(" 200000")]
    [InlineData("99999999999")]
    [InlineData("0")]
    [InlineData("-5")]
    public void Ctor_throws_when_the_environment_holds_no_positive_whole_number(string value)
    {
        WithMaxTest(value, () =>
        {
            var exception = Assert.Throws<InvalidOperationException>(() => new FuzzPropertyAttribute());

            Assert.Contains($"'{value}'", exception.Message, StringComparison.Ordinal);
        });
    }



    private static void WithMaxTest(string? value, Action test)
    {
        var original = Environment.GetEnvironmentVariable(FuzzPropertyAttribute.MaxTestVariable);

        try
        {
            Environment.SetEnvironmentVariable(FuzzPropertyAttribute.MaxTestVariable, value);

            test();
        }
        finally
        {
            Environment.SetEnvironmentVariable(FuzzPropertyAttribute.MaxTestVariable, original);
        }
    }
}
