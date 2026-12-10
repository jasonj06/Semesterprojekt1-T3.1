// Samler spillets skærme og menuer.
static class GameScreens
{
  // Viser velkomsten og eksplosionen og venter på Enter begge steder.
  public static bool ShowStart()
  {
    Typewriter.WriteLine("Velkommen til vores evakuerings spil omkring kemikalie sikkerhed, tryk enter for at forsætte");
    if (Console.ReadLine() == null)
    {
      return false;
    }

    Clear();

    Typewriter.WriteLine("Du starter din dag på arbejde ved Bland & Håb A/S som nyanset medarbejder, du befinder dig i receptionen.");
    Situation.Explosion();
    Console.WriteLine("Tryk Enter for at fortsætte.");
    if (Console.ReadLine() == null)
    {
      return false;
    }

    Clear();
    return true;
  }

  // Viser vejledningen på sin egen skærm og venter på Enter.
  public static bool ShowTutorial()
  {
    Clear();

    // Melanies tekst til startvejledningen.
    Typewriter.WriteLine("===== TUTORIAL GENNEMFØRT =====");
    Console.WriteLine();
    Typewriter.WriteLine("Du har nu gennemgået virksomhedens sikkerhedsprocedurer.");
    Typewriter.WriteLine("Du har lært at søge efter, finde og bruge genstande.");
    Console.WriteLine();
    Typewriter.WriteLine("Du har nu adgang til bygningens minimap,");
    Typewriter.WriteLine("som kan hjælpe dig med at navigere under evakueringen.");
    Console.WriteLine();
    Typewriter.WriteLine("----- YDERLIGERE KOMMANDOER -----");
    Typewriter.WriteLine("gå [rum]        - Bevæg dig til et tilstødende rum.");
    Typewriter.WriteLine("help            - Se en liste over tilgængelige kommandoer.");
    Console.WriteLine();
    Typewriter.WriteLine("Du er nu klar til at bevæge dig rundt i bygningen.");
    Typewriter.WriteLine("Husk, at dine beslutninger kan have konsekvenser.");
    Typewriter.WriteLine("===============================");
    Console.WriteLine();

    Typewriter.WriteLine("Tryk Enter for at vende tilbage til rummet.");
    if (Console.ReadLine() == null)
    {
      return false;
    }

    Clear();
    return true;
  }

  // Rydder skærmen og viser, at spilleren er kommet ud.
  public static void ShowWin()
  {
    Clear();

    Console.WriteLine();
    // De fem linjer tegner den store overskrift med bloktegn.
    Console.WriteLine("██  █ █     ███ █ █  █  █ █ █ █ ███ ██  ███ ██  ███  █ ");
    Console.WriteLine("█ █ █ █     █   █ █ █ █ ██  █ █ █   █ █ █   █ █ █    █ ");
    Console.WriteLine("█ █ █ █     ██  █ █ ███ █   █ █ ██  ██  ██  █ █ ██   █ ");
    Console.WriteLine("█ █ █ █     █   █ █ █ █ ██  █ █ █   █ █ █   █ █ █      ");
    Console.WriteLine("██  ███     ███  █  █ █ █ █ ███ ███ █ █ ███ ██  ███  █ ");
    Console.WriteLine();
    Console.WriteLine("Du evakuerede!");
    Console.WriteLine();
    Console.WriteLine("Tryk Enter for at gå til Samlingspunkt.");
  }

  // Info og help viser den samme liste.
  public static void ShowCommands()
  {
    Typewriter.WriteLine("--- Kommandoer ---");
    Typewriter.WriteLine(" - gå <rumnavn>  Gå til et rum");
    Typewriter.WriteLine(" - søg  Søg efter genstande i rummet");
    Typewriter.WriteLine(" - tag <genstand>  Saml en genstand op");
    Typewriter.WriteLine(" - brug <genstand>  Brug en genstand fra din inventory");
    Typewriter.WriteLine(" - inventory, inv  Vis dine genstande");
    Typewriter.WriteLine(" - info, help  Vis alle kommandoer");
    Typewriter.WriteLine(" - stop, exit, quit, bye  Afslut spillet");
  }

  // Viser spillerens genstande med et nummer foran hver plads.
  public static void ShowInventory(Inventory inventory)
  {
    List<Item> items = inventory.GetItems();
    // Vi viser mindst fire pladser, også når spilleren ikke har nogen genstande.
    int numberOfSlots = Math.Max(4, items.Count);

    Console.WriteLine("--- Inventory ---");
    for (int i = 0; i < numberOfSlots; i++)
    {
      string slot = (i + 1) + ".";
      if (i < items.Count)
      {
        slot += " " + items[i].GetName();
      }
      Console.WriteLine(slot);
    }

    if (inventory.FindItem("Evakueringsplan") != null)
    {
      Typewriter.WriteLine("Skriv brug Evakueringsplan for at læse planen og låse minimappet op.");
    }
  }

  // Ryd kun skærmen, når spillet kører i en konsol.
  public static void Clear()
  {
    if (!Console.IsOutputRedirected)
    {
      Console.Clear();
    }
  }
}
