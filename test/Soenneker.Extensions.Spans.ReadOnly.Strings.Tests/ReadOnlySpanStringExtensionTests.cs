using TUnit.Assertions;
using TUnit.Assertions.Extensions;
using TUnit.Core;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Spans.ReadOnly.Strings.Tests;

public sealed class ReadOnlySpanStringExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.ValueTask JoinStrings_preserves_empty_positions_with_custom_spacing()
    {
        string?[] values = [null, "alpha", "", "β", null];
        await Assert.That(ReadOnlySpanStringExtension.JoinStrings(values, '|', true)).IsEqualTo(string.Join("| ", values));
        await Assert.That(ReadOnlySpanStringExtension.JoinStrings([null, null], ';', true)).IsEqualTo("; ");
        await Assert.That(ReadOnlySpanStringExtension.JoinStrings([], '|', true)).IsEqualTo(string.Empty);
    }
}
