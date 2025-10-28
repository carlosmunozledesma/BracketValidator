using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BracketValidator;

public static class BracketValidator
{
    // Define immutable, shared bracket rules
    private static readonly HashSet<char> Opening = new() { '(', '[', '{', '<' };
    private static readonly Dictionary<char, char> Matching = new()
    {
        { ')', '(' },
        { ']', '[' },
        { '}', '{' },
        { '>', '<' }
    };

    public static bool IsBalanced(string s)
    {
        // Null is considered invalid input here — return false.
        if (s == null) return false;

        // An empty string or whitespace-only string is balanced (no unmatched brackets).
        if (string.IsNullOrWhiteSpace(s)) return true;

        var stack = new Stack<char>();

        foreach (char ch in s)
        {
            // If it's an opening bracket, push it.
            if (Opening.Contains(ch))
            {
                stack.Push(ch);
                continue;
            }

            // If it's a closing bracket, validate against the top of the stack.
            if (Matching.ContainsKey(ch))
            {
                // No opening bracket available to match.
                if (stack.Count == 0) return false;

                char top = stack.Pop();

                // If the popped opening bracket doesn't match the closing one, unbalanced.
                if (top != Matching[ch]) return false;

                continue;
            }

            // If it's any other character (letters, digits, whitespace, punctuation),
            // we ignore it and continue scanning.
        }

        // All openings must have been matched — stack should be empty.
        return stack.Count == 0;
    }
}
