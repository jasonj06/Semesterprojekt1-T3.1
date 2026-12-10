// Et lille kort, der husker de rum, spilleren har besøgt.
class Minimap
{
  // Vi viser højst to felter i hver retning fra spillerens rum.
  private const int Radius = 2;
  // Et rum fylder seks tegn. Mellem rummene er der plads til en forbindelsesstreg.
  private const int TileWidth = 6;
  // Hele bredden regnes ud fra felterne og mellemrummene mellem dem.
  private const int MapWidth = (2 * Radius + 1) * (TileWidth + 1) - 1;
  // Besøgte rum gemmes under deres kolonne- og rækkenummer, så vi kan finde dem igen.
  private readonly Dictionary<(int, int), Room> visited = new Dictionary<(int, int), Room>();
  // Kortet er skjult, indtil spilleren har brugt evakueringsplanen.
  private bool unlocked = false;

  // Kaldes, når evakueringsplanen er brugt. Herefter må kortet vises.
  public void Unlock()
  {
    unlocked = true;
  }

  // Viser kortet og giver tekstbredden og kortets nederste linje tilbage.
  public (int TextWidth, int EndRow) Show(Room current)
  {
    // Besøget huskes, selv om spilleren endnu ikke har låst kortet op.
    visited[(current.MapColumn, current.MapRow)] = current;
    if (!unlocked)
    {
      return (0, 0);
    }

    // Først bygger vi kortet som en liste af tekstlinjer.
    List<string> lines = DrawRooms(current);

    if (!Console.IsOutputRedirected)
    {
      // Kortet placeres fra højre kant af konsollen.
      int left = Console.WindowWidth - MapWidth - 1;
      int top = Console.CursorTop;
      int endRow = top + lines.Count;
      // Vi bruger kun sideplaceringen, hvis der er plads til både tekst og kort.
      if (left >= 44 && endRow < Console.BufferHeight)
      {
        for (int i = 0; i < lines.Count; i++)
        {
          Console.SetCursorPosition(left, top + i);
          Console.Write(lines[i]);
        }
        // Sæt markøren tilbage, så rumbeskrivelsen starter til venstre for kortet.
        Console.SetCursorPosition(0, top);
        return (left - 4, endRow);
      }
    }

    // På en smal skærm får kortet sine egne linjer over rummets tekst.
    foreach (string line in lines)
    {
      Console.WriteLine(line);
    }
    return (0, 0);
  }

  // Bygger felterne og stregerne rundt om spillerens placering.
  private List<string> DrawRooms(Room current)
  {
    List<string> lines = new List<string>();
    int lastRow = current.MapRow + Radius;
    int lastColumn = current.MapColumn + Radius;

    // Vi går række for række gennem det udsnit af kortet, der skal vises.
    for (int row = current.MapRow - Radius; row <= lastRow; row++)
    {
      string rooms = "";
      string doors = "";
      for (int column = current.MapColumn - Radius; column <= lastColumn; column++)
      {
        visited.TryGetValue((column, row), out Room? room);
        // Ukendte rum fyldes med mellemrum, så kortets opstilling stadig passer.
        if (room == null)
        {
          rooms += new string(' ', TileWidth);
        }
        else
        {
          // Nålen viser spillerens rum. To mellemrum holder de andre felter lige brede.
          string marker = room == current ? "📍" : "  ";
          rooms += "[" + room.MapLabel + marker + "]";
        }

        // En streg kræver, at begge rum er besøgt og har en forbindelse mellem sig.
        rooms += column < lastColumn && HasDoor(room, column + 1, row) ? "-" : " ";
        doors += HasDoor(room, column, row + 1) ? "  |    " : new string(' ', TileWidth + 1);
      }

      // Efter rækken med rum kommer rækken med lodrette forbindelser.
      lines.Add(rooms.TrimEnd());
      if (row < lastRow)
      {
        lines.Add(doors.TrimEnd());
      }
    }
    

    // Fjern tomme linjer øverst og nederst, så kortet ikke fylder unødigt.
    while (lines[0].Length == 0)
    {
      lines.RemoveAt(0);
    }
    while (lines[lines.Count - 1].Length == 0)
    {
      lines.RemoveAt(lines.Count - 1);
    }
    lines.Insert(0, "Minimap");
    return lines;
  }

  // Tjekker, om nabofeltet er besøgt, og om de to rum er forbundet.
  private bool HasDoor(Room? room, int column, int row)
  {
    return room != null &&
           visited.TryGetValue((column, row), out Room? neighbor) &&
           (room.HasExitTo(neighbor) || neighbor.HasExitTo(room));
  }
}
