using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Soenneker.Extensions.Spans.ReadOnly.Strings;

/// <summary>
/// A collection of helpful ReadOnlySpan (string) extension methods
/// </summary>
public static class ReadOnlySpanStringExtension
{
    /// <summary>
    /// Determines whether any element in the specified span contains the given substring, using the specified string
    /// comparison option.
    /// </summary>
    /// <remarks>Null elements within the span are ignored during the search. The search uses the specified
    /// StringComparison value for each element.</remarks>
    /// <param name="span">The read-only span of strings to search.</param>
    /// <param name="part">The substring to seek within each element of the span. Cannot be null.</param>
    /// <param name="comparison">One of the enumeration values that specifies the rules for the substring search, such as case sensitivity and
    /// culture.</param>
    /// <returns>true if any non-null element in the span contains the specified substring; otherwise, false.</returns>
    [Pure, MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ContainsAPart(ReadOnlySpan<string> span, string part, StringComparison comparison)
    {
        if (comparison == StringComparison.Ordinal && part is { Length: 1 })
        {
            char target = part[0];
            foreach (string? item in span)
            {
                if (item is not null && item.Contains(target))
                    return true;
            }

            return false;
        }

        if (comparison == StringComparison.OrdinalIgnoreCase && part is { Length: 1 } && char.IsAscii(part[0]))
        {
            char target = part[0];
            // Resolve the two ordinal ASCII forms once for the entire span.
            char lower = char.ToLowerInvariant(target);
            char upper = char.ToUpperInvariant(target);
            foreach (string? item in span)
            {
                if (item is not null && item.AsSpan().IndexOfAny(lower, upper) >= 0)
                    return true;
            }

            return false;
        }

        for (int i = 0; i < span.Length; i++)
        {
            string? current = span[i];

            if (current is not null && current.IndexOf(part, comparison) >= 0)
                return true;
        }

        return false;
    }

    /// <summary>
    /// Concatenates the elements of a read-only span of strings, using the specified separator character between each
    /// element. Optionally inserts a space after each separator.
    /// </summary>
    /// <remarks>Separators are based on element positions. A null element contributes no text, but its position
    /// is still represented by adjacent, leading, or trailing separators.</remarks>
    /// <param name="span">A read-only span of strings to join. Null elements contribute no text.</param>
    /// <param name="separator">The character to use as a separator between each string element.</param>
    /// <param name="includeSpace">true to insert a space character after each separator; otherwise, false.</param>
    /// <returns>A string consisting of each element's text separated by the specified character, with optional
    /// spaces after each separator. Returns an empty string if the span is empty.</returns>
    [Pure, MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string JoinStrings(ReadOnlySpan<string?> span, char separator, bool includeSpace)
    {
        if (span.Length == 0)
            return string.Empty;

        if (span.Length == 1)
            return span[0] ?? string.Empty;

        if (!includeSpace)
            return string.Join(separator, span);

        if (separator == ',')
            return string.Join(", ", span);

        // Write the custom two-character separator directly into the final string.
        long length = 2L * (span.Length - 1);
        foreach (string? item in span)
            length += item?.Length ?? 0;

        if (length > int.MaxValue)
            throw new OutOfMemoryException();

        return string.Create((int)length, new JoinState(span, separator), static (destination, state) =>
        {
            int position = 0;
            for (int i = 0; i < state.Items.Length; i++)
            {
                if (i != 0)
                {
                    destination[position++] = state.Separator;
                    destination[position++] = ' ';
                }

                ReadOnlySpan<char> item = state.Items[i];
                item.CopyTo(destination[position..]);
                position += item.Length;
            }

            if (position != destination.Length)
                throw new InvalidOperationException("The input changed during the join.");
        });
    }
}
