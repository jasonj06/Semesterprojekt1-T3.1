/* Main class for launching the game
 */

class Game
{
  // Creates the game world, including its rooms and connections.
  static World world = new World();
  // Tracks the current room and whether the game has ended, starting in the entry room.
  static Context context = new Context(world.GetEntry());

  public static Inventory inventory = new Inventory();

  static BrandSpredning brandSpredning = new BrandSpredning();

  static void Main(string[] args)
  {

    //Quiz.StartQuiz();

    Console.OutputEncoding = System.Text.Encoding.UTF8;
    Console.InputEncoding = System.Text.Encoding.UTF8;
    if (!GameScreens.ShowStart())
    {
      return;
    }

    // Displays the starting room's welcome message.
    context.ShowCurrentRoom();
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

    // Keeps asking for commands until the context marks the game as finished.
    while (context.IsDone() == false)
    {
      // Shows a prompt and reads a line typed by the player.
      Console.Write("> ");
      string? line = Console.ReadLine();
      if (line == null) continue;

      string[] elements = line.Split(" ");
      string command = elements[0];
      // Keep the whole room or item name, including any spaces.
      string target = string.Join(" ", GetParameters(elements)).Trim(' ', '"');

      // Match commands even when the player uses capital letters.
      switch (command.ToLowerInvariant())
      {
        case "stop":
        case "exit":
        case "quit":
        case "bye":
          context.MakeDone();
          break;
        case "gå":
          if (target.Length == 0)
          {
            Typewriter.WriteLine("Skriv gå efterfulgt af rummets navn.");
            break;
          }
          context.Transition(target);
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
          // Handles input that does not match any of the commands above.
          Typewriter.WriteLine("Dette er ikke en mulig kommando '" + command);
          break;
      }
    }
    if (context.HasWon())
    {
      Typewriter.WriteLine("Tak fordi du spillede!");
    }
    else
    {
      Typewriter.WriteLine("Du tog de forkerte beslutninger og blev fanget i bygningen.");
    }
  }

  // Returns the words after the command.
  private static string[] GetParameters(string[] input)
  {
    // Reserves space for every word except the first word, which is the command.
    string[] output = new string[input.Length - 1];
    // Copies the remaining words into the parameter array, keeping their original order.
    for (int i = 0; i < output.Length; i++)
    {
      output[i] = input[i + 1];
    }
    return output;
  }
}
