// Får teksten frem ét tegn ad gangen, som på en skrivemaskine.
static class Typewriter
{
  // Der ventes 5 millisekunder mellem tegnene.
  private const int LetterDelayMs = 5;

  // Skriver en linje langsomt. Enter får resten af linjen frem med det samme.
  public static void WriteLine(string text)
  {
    // Sendes teksten fx til en fil, skriver vi hele linjen uden ventetid.
    if (Console.IsOutputRedirected)
    {
      Console.WriteLine(text);
      return;
    }

    bool skipAnimation = false;

    // Denne måde at læse tegnene på kan også håndtere emoji.
    foreach (var letter in text.EnumerateRunes())
    {
      // Enter springer resten af animationen over.
      while (!skipAnimation && Console.KeyAvailable)
      {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
        {
          skipAnimation = true;
        }
      }

      Console.Write(letter.ToString());

      if (!skipAnimation)
      {
        Thread.Sleep(LetterDelayMs);
      }
    }

    Console.WriteLine();
  }

  // Skriver en linje i den valgte farve og sætter den gamle farve tilbage bagefter.
  public static void WriteLineColor(string color, string text)
  {
    if (Console.IsOutputRedirected)
    {
      Console.WriteLine(text);
      return;
    }

    var originalColor = Console.ForegroundColor;

    // Omsætter fx "red" til den konsolfarve, C# skal bruge.
    if (Enum.TryParse<ConsoleColor>(color, ignoreCase: true, out ConsoleColor parsedColor))
    {
      Console.ForegroundColor = parsedColor;
    }

    foreach (var letter in text.EnumerateRunes())
    {
      Console.Write(letter.ToString());
      Thread.Sleep(LetterDelayMs);
    }

    Console.WriteLine();
    // Næste besked skal have den almindelige farve igen.
    Console.ForegroundColor = originalColor;
  }
}
