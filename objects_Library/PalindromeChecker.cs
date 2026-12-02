namespace Week2Lab;

public static class PalindromeChecker
{
    // Uses the IntStack class to compare the input with its reverse.
    // Spaces, punctuation and letter case are ignored.
    public static bool IsPalindrome(string input)
    {
        if (input == null)
        {
            return false;
        }

        string cleaned = "";
        foreach (char character in input)
        {
            if (char.IsLetterOrDigit(character))
            {
                cleaned += char.ToLower(character);
            }
        }

        IntStack characters = new IntStack(Math.Max(cleaned.Length, 1));
        foreach (char character in cleaned)
        {
            characters.Push(character);
        }

        foreach (char character in cleaned)
        {
            if (characters.Pop() != character)
            {
                return false;
            }
        }

        return true;
    }
}
