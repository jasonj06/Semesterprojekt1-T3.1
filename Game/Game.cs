// Starter spillet og tager imod spillerens kommandoer.

class Game
{
  // Rummene skal oprettes, før vi kan placere spilleren i receptionen.
  static World world = new World();
  // Context holder styr på, hvor spilleren er, og om spillet er slut.
  static Context context = new Context(world.GetEntry());

  // Her ligger de genstande, spilleren har taget med sig.
  public static Inventory inventory = new Inventory();

  // Brandspredningen bruger turantallet til at afgøre, hvornår røgen bliver værre.
  static BrandSpredning brandSpredning = new BrandSpredning();

  // Viser starten og holder derefter spillet i gang, indtil det afsluttes.
  static void Main(string[] args)
  {

    // Kan slås til, hvis vi vil prøve quizzen før resten af spillet.
    //Quiz.StartQuiz();

    // UTF-8 gør, at konsollen kan vise danske bogstaver og emoji.
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.InputEncoding = System.Text.Encoding.UTF8;
    if (!GameScreens.ShowStart())
    {
      return;
    }

    // Vis receptionen og den første besked om at søge efter planen.
    context.ShowCurrentRoom();
    // Vi gemmer den gamle farve, så kun denne besked bliver gul.
    ConsoleColor previousColor = Console.ForegroundColor;
    if (!Console.IsOutputRedirected)
    {
      Console.ForegroundColor = ConsoleColor.Yellow;
    }
    Typewriter.WriteLine("Skriv søg for at undersøge rummet og finde evakueringsplanen.");
    if (!Console.IsOutputRedirected)
    {
      Console.ForegroundColor = previousColor;
    }

    // Tjek brandspredningen, hver gang turantallet ændres.
    context.Timer.TurnChanged += (turn) =>
    {
      if (brandSpredning.CheckTurn(turn, context.HasVisitedLab))
      {
        context.MakeDone();
      }
    };

    // Efter hver handling spørger vi igen, så længe spillet ikke er slut.
    while (context.IsDone() == false)
    {
      // Tegnet > viser, at spilleren kan skrive en kommando.
      Console.Write("> ");
      string? line = Console.ReadLine();
      if (line == null) continue;

      // Det første ord er kommandoen. Resten kan være et rum- eller genstandsnavn.
      string[] elements = line.Split(" ");
      string command = elements[0];
      // Et navn som "Gang mod Nord" skal blive samlet igen efter opdelingen.
      string target = string.Join(" ", GetParameters(elements)).Trim(' ', '"');

      // Vi sammenligner med små bogstaver, så fx GÅ og gå virker ens.
      switch (command.ToLowerInvariant())
      {
        case "stop":
        case "exit":
        case "quit":
        case "bye":
          context.MakeDone();
          break;
        case "gå":
          // Der skal stå et navn eller en retning efter gå.
          if (target.Length == 0)
          {
            Typewriter.WriteLine("Skriv gå efterfulgt af rummets navn.");
            break;
          }
          context.Transition(target);
          // Efter udgangen venter vi på Enter, før spilleren går til samlingspunktet.
          if (context.HasWon() && !context.IsDone())
          {
            if (Console.ReadLine() == null)
            {
              context.MakeDone();
              break;
            }
            context.Transition("Samlingspunkt");
          }
          break;
        case "søg":
          context.GetCurrent().Search();
          break;
        case "tag":
          // Vi skal vide, hvilken af rummets genstande spilleren vil tage.
          if (target.Length == 0)
          {
            Typewriter.WriteLine("Skriv tag efterfulgt af genstandens navn.");
            break;
          }
          context.GetCurrent().TakeItem(target, inventory);
          break;
        case "brug":
          ItemActions.Use(target, inventory, context);
          break;
        case "inventory":
        case "inv":
          GameScreens.ShowInventory(inventory);
          break;
        case "info":
        case "help":
          GameScreens.ShowCommands();
          break;
        default:
          // En ukendt kommando giver en besked, og spilleren kan prøve igen.
          Typewriter.WriteLine("Dette er ikke en mulig kommando '" + command);
          break;
      }
    }
    // Slutbeskeden afhænger af, om spilleren nåede ud.
    if (context.HasWon())
    {
      Typewriter.WriteLine("Tak fordi du spillede!");
    }
    else
    {
      Typewriter.WriteLine("Du tog de forkerte beslutninger og blev fanget i bygningen.");
    }
  }

  // Samler ordene efter kommandoen i et nyt array.
  private static string[] GetParameters(string[] input)
  {
    // Kommandoen selv skal ikke med, så vi skal bruge én plads mindre.
    string[] output = new string[input.Length - 1];
    // Vi begynder ved input[1], fordi input[0] er selve kommandoen.
    for (int i = 0; i < output.Length; i++)
    {
      output[i] = input[i + 1];
    }
    return output;
  }
}
