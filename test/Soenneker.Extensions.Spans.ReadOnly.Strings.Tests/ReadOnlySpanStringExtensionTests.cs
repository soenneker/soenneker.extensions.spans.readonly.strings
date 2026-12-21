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

    [Test]
    public async System.Threading.Tasks.ValueTask Single_character_search_matches_ordinal_ignore_case()
    {
        string[] values = [null!, "", "K", "ſ", "ı", "İ", "Σ", "abc/DEF", "漢字", "\0"];
        foreach (string part in new[] { "a", "e", "C", "F", "k", "s", "i", "/", "σ", "漢", "\0", "de", "" })
        {
            bool expected = System.Array.Exists(values, value => value?.IndexOf(part, System.StringComparison.OrdinalIgnoreCase) >= 0);
            bool actual = ReadOnlySpanStringExtension.ContainsAPart(values, part, System.StringComparison.OrdinalIgnoreCase);
            await Assert.That(actual).IsEqualTo(expected);
        }
    }
}
