static class Situation
{
  public static int FallenShelf(bool isAlreadyInjured)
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
    else
    {
      Typewriter.WriteLine("Du vender om for at finde en anden vej.");
    }

    if (choice == 1 || choice == 2)
    {
      Typewriter.WriteLine("Smerten i dit ben tvinger dig til at halte. Du kan ikke længere gå særligt hurtigt.");
      if (isAlreadyInjured)
      {
        Typewriter.WriteLine("Du har nu to skader. Hvert rumskift tager 4 ture.");
      }
      else
      {
        Typewriter.WriteLine("Hvert rumskift tager nu 2 ture.");
      }
      Typewriter.WriteLine("Reolen vælter til siden, og passagen til Gang mod Nord er nu fri.");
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

  public static int NarrowPassage(bool isAlreadyInjured)
  {
    Typewriter.WriteLineColor("red","Mellem Kontor og Gang mod vest er en meget snæver passage med væltet objekter. " +
                                    "Du kan måske eller måske ikke lige nå at presse dig igennem.");
    Typewriter.WriteLineColor("red","Skriv \"ja\" for at fortsætte igennem, \"nej\" hvis ikke.");

    Console.Write("> ");
    string? input = Console.ReadLine();
    while (input != "ja" && input != "nej") {
      if (input == null) {
        return 0;
      }
      Typewriter.WriteLine("Du skrev ikke ja eller nej, prøv igen...");
      Console.Write("> ");
      input = Console.ReadLine();
    }
    if (input == "nej") {
      return 1;
    }

    if (input == "ja") {
      Typewriter.WriteLine("Du forsøger at krybe dig gennem den snævre passage.");
      Typewriter.WriteLine("Du skynder dig, men pludselig rammer dit ben noget skarpt.");
      Typewriter.WriteLine("Du kigger et kort øjeblik ned, og ser en kæmpe flænge i dit ben. Du bløder.");
      Typewriter.WriteLine("Du rykker genstanden du skåret dig på til siden.");
      if (isAlreadyInjured)
      {
        Typewriter.WriteLine("Du har nu to skader. Hvert rumskift tager 4 ture.");
      }
      else
      {
        Typewriter.WriteLine("Det er nu sværere for dig at gå. Hvert rumskift tager 2 ture.");
      }
      Console.WriteLine("Tryk Enter for at fortsætte");
      Console.ReadLine();
      return 2;
    }

    // Snæver passage mellem "gang mod vest" og "kontor" (øst for "gang mod vest")
    // Stiller spørgsmål til om man vil gå gennem passagen
    // Hvis ja: hver bevægelse increaser Tur med 2 (incremental så brandspredning stadig virker)

    return 0;
  }


  private static void Pause(int milliseconds)
  {
    if (!Console.IsOutputRedirected)
    {
      Thread.Sleep(milliseconds);
    }
  }
}
