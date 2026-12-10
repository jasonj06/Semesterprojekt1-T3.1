// Et rum har en beskrivelse, genstande og udgange til andre rum.

class Room : Node
{
  // Beskrivelsen sættes, når rummet oprettes, og ændres ikke bagefter.
  private readonly string entryMessage;
  private Inventory roomItems = new Inventory();
  // Vi husker, om der er søgt i rummet, før genstandene må tages.
  private bool searched = false;

  // Kortet bruger forkortelsen og de to tal til at placere rummet.
  public string MapLabel { get; }
  public int MapColumn { get; }
  public int MapRow { get; }

  // Gemmer rummets oplysninger. base(name) giver navnet videre til Node.
  public Room(string name, string mapLabel, int mapColumn, int mapRow, string entryMessage) : base(name)
  {
    MapLabel = mapLabel;
    MapColumn = mapColumn;
    MapRow = mapRow;
    this.entryMessage = entryMessage;
  }

  // Kortet bruger det her til at tjekke, om der er en udgang til et bestemt rum.
  public bool HasExitTo(Room room)
  {
    return edges.ContainsValue(room);
  }

  // Lægger en genstand i rummet, når World bygger spillet.
  public void AddItem(Item item)
  {
    roomItems.AddItem(item);
  }

  // Viser rummets genstande og gør det muligt at tage dem bagefter.
  public void Search()
  {
    searched = true;
    List<Item> items = roomItems.GetItems();
    if (items.Count == 0)
    {
      Typewriter.WriteLine("Du finder ingen genstande i rummet.");
      return;
    }

    Typewriter.WriteLine("Du fandt følgende genstande:");
    // Vi viser også den kommando, der tager hver genstand.
    foreach (Item item in items)
    {
      Console.WriteLine(" - " + item.GetName() + " (tag " + item.GetName() + ")");
    }
  }

  // Flytter den valgte genstand fra rummet til spilleren, hvis der er søgt først.
  public void TakeItem(string itemName, Inventory inventory)
  {
    if (!searched)
    {
      Typewriter.WriteLine("Skriv søg for at lede efter genstande i rummet først.");
      return;
    }

    Item? item = roomItems.FindItem(itemName);
    if (item == null)
    {
      Typewriter.WriteLine("Der er ingen genstand med navnet " + itemName + " i rummet.");
      return;
    }

    // Genstanden fjernes fra rummet, så den ikke kan tages flere gange.
    inventory.AddItem(item);
    roomItems.RemoveItem(item);
    Typewriter.WriteLine("Du tog " + item.GetName() + ".");
    if (item.GetId() == "4")
    {
      Typewriter.WriteLine("Skriv inv for at se evakueringsplanen i din inventory.");
    }
  }

  // Viser beskrivelsen og navnene på de rum, man kan gå til.
  public void Welcome(int textWidth)
  {
    WriteEntryMessage(textWidth);
    Console.WriteLine("Du kan gå til:");
    foreach (KeyValuePair<string, Node> exit in edges)
    {
      // Retningerne gemmes på engelsk i Node, men vises på dansk til spilleren.
      string direction = exit.Key switch
      {
        "north" => "nord",
        "south" => "syd",
        "west" => "vest",
        "east" => "øst",
        _ => exit.Key
      };
      Console.WriteLine(" - " + exit.Value.GetName() + " (" + direction + ")");
    }
  }

  // Deler lange linjer op, så rumbeskrivelsen ikke rammer kortet.
  private void WriteEntryMessage(int width)
  {
    // 0 betyder, at der ikke skal holdes plads fri til et kort i siden.
    if (width == 0)
    {
      Typewriter.WriteLine(entryMessage);
      return;
    }

    foreach (string paragraph in entryMessage.ReplaceLineEndings("\n").Split('\n'))
    {
      string line = paragraph;
      while (line.Length > width)
      {
        // Del ved det sidste mellemrum, der kan være plads til på linjen.
        int end = line.LastIndexOf(' ', width);
        if (end <= 0)
        {
          // Et ord, der er længere end linjen, må deles ved kanten i stedet.
          end = width;
        }
        Typewriter.WriteLine(line[..end]);
        line = line[end..].TrimStart();
      }
      Typewriter.WriteLine(line);
    }
  }

  // Gør det muligt at skrive en dansk retning efter gå, fx gå nord.
  public override Room? FollowEdge(string destination)
  {
    string mappedDestination = destination.ToLowerInvariant() switch
    {
      "nord" => "north",
      "syd" => "south",
      "vest" => "west",
      "øst" => "east",
      _ => destination
    };
    return (Room?)base.FollowEdge(mappedDestination);
  }
}
