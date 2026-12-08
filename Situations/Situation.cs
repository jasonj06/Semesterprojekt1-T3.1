static class Situation
{
  public static int FallenShelf()
  {
    Console.WriteLine();
    Console.WriteLine("--- Væltet reol - spærret flugtvej ---");
    Typewriter.WriteLine("En tung reol er væltet i kontrolrummet og blokerer passagen til Gang mod Nord.");
    Typewriter.WriteLine("Hvad vil du gøre?");
    Console.WriteLine("1. Skub reolen væk.");
    Console.WriteLine("2. Klatr over reolen.");
    Console.WriteLine("3. Gå tilbage og fortsæt ad en anden vej.");

    Console.Write("> ");
    string? input = Console.ReadLine();
    while (input != "1" && input != "2" && input != "3")
    {
      if (input == null)
      {
        return 0;
      }

      Typewriter.WriteLine("Skriv 1, 2 eller 3 for at vælge.");
      Console.Write("> ");
      input = Console.ReadLine();
    }

    int choice = int.Parse(input);
    if (choice == 1)
    {
      Typewriter.WriteLine("Du skubber til reolen, men den vælter yderligere og rammer dit ben.");
    }
    else if (choice == 2)
    {
      Typewriter.WriteLine("Du klatrer op på reolen, men mister balancen og falder ned. Du slår dit ben.");
    }

    if (choice == 1 || choice == 2)
    {
      Typewriter.WriteLine("Smerten i dit ben tvinger dig til at halte. Du kan ikke længere gå særligt hurtigt.");
    }

    return choice;
  }

  public static void Explosion()
  {
    Typewriter.WriteLine("En dyb rumlen bryder gennem maskinernes støj.");
    Typewriter.WriteLine("Gulvet begynder at vibrere under dine fødder.");
    Pause(500);
    Console.WriteLine();

    // Restore the normal text color after the explosion.
    ConsoleColor previousColor = Console.ForegroundColor;
    try
    {
      if (!Console.IsOutputRedirected)
      {
        Console.ForegroundColor = ConsoleColor.Red;
      }

      Typewriter.WriteLine("       KRRRRRRR...");
      Pause(300);
      Typewriter.WriteLine("   KRRRRRRRRRR...");
      Pause(500);
      Console.WriteLine();
      Typewriter.WriteLine("          B R A A A G !");
      Pause(400);
      Console.WriteLine();
      Typewriter.WriteLine("             EKSPLOSION!");
      Pause(600);
      Console.WriteLine();
    }
    finally
    {
      if (!Console.IsOutputRedirected)
      {
        Console.ForegroundColor = previousColor;
      }
    }

    Typewriter.WriteLine("En voldsom trykbølge slår gennem fabrikken.");
    Typewriter.WriteLine("Gulvet gynger. Vinduer klirrer, og støv vælter");
    Typewriter.WriteLine("ned fra loftet omkring dig.");
    Console.WriteLine();
    Typewriter.WriteLine("Lyset går ud.");
    Pause(1000);
    Console.WriteLine();
    Typewriter.WriteLine("Et øjeblik er alt mørkt.");
    Pause(1000);
    Console.WriteLine();
    Typewriter.WriteLine("Så tænder det røde nødlys.");
    Typewriter.WriteLine("Evakueringsalarmen skærer gennem luften.");
    Console.WriteLine();
    Typewriter.WriteLine("Du skal finde sikkert ud af bygningen.");
    Pause(700);
    Console.WriteLine();
  }

  private static void Pause(int milliseconds)
  {
    if (!Console.IsOutputRedirected)
    {
      Thread.Sleep(milliseconds);
    }
  }
}
