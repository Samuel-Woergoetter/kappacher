namespace Rittertunier;

public class NameSchonVorhandenException : Exception
{
    public NameSchonVorhandenException(string message)
    {
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}