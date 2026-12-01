// KMP
// Time Complexity: O(n+m)
// Space Complexity: O(m)

using System;

public class KMP
{
    private static int kmp(string text, string pattern, int[] LPS)
    {
        int p1 = 0, p2 = 0;
        while (p1 < text.Length)
        {
            if (p2 == pattern.Length)
            {
                return p1 - p2; // index of pattern starting in the text.
            }
            else if (text[p1] == pattern[p2])
            {
                p1++;
                p2++;
            }
            else if (p2 > 0)
            {
                p2 = LPS[p2 - 1];
            }
            else
            {
                p1++;
            }
        }
        if (p1 == text.Length && p2 == pattern.Length)
        {
            return p1 - p2; // index of pattern starting in the text.
        }

        return -1;
    }

    // LPS
    // Time Complexity: O(m)
    // Space Complexity: O(m)
    private static int[] LPS(string pattern)
    {
        int p1 = 0, p2 = 1;
        int[] LPS = new int[pattern.Length];
        LPS[0] = 0; // as single character has no prefix = suffix, so lenght = 0
        while (p2 < pattern.Length)
        {
            if (pattern[p1] == pattern[p2])
            {
                LPS[p2] = p1 + 1; // It's like, hey suffix you have twins prefix of length LPS[p2]
                p1++;
                p2++;
            }
            else
            {
                if (p1 > 0)
                {
                    p1 = LPS[p1 - 1];
                }
                else
                {
                    LPS[p2] = 0;
                    p2++;
                }
            }
        }

        return LPS;
    }

    public static int Run(string text, string pattern)
    {
        if (pattern.Length > text.Length) return -1;
        else if (pattern.Length == text.Length && pattern != text) return -1;
        else if (pattern.Length == text.Length && pattern == text) return 0;

        int[] lps = LPS(pattern);

        Console.WriteLine("LPS: " + string.Join(", ", lps));

        return kmp(text, pattern, lps);
    }
}
