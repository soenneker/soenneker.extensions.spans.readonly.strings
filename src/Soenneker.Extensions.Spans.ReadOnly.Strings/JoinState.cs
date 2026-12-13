using System;

namespace Soenneker.Extensions.Spans.ReadOnly.Strings;

internal readonly ref struct JoinState(ReadOnlySpan<string?> items, char separator)
{
    internal readonly ReadOnlySpan<string?> Items = items;
    internal readonly char Separator = separator;
}
