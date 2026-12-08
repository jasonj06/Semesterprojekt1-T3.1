/* Context class to hold all context relevant to a session.
 */
 
class Context {
  Room current;
  bool done = false;
  bool won = false;
  private bool hasSeenFallenShelf = false;
  private bool isInjured = false;
  public bool IsExitUnblocked = false;
  public bool IsCanteenFireOut = false;
  public bool HasVisitedLab = false;
  public bool hasPassedNarrowPassage = false;
  public bool hasSeenNarrowPassage = false;
  private readonly Minimap minimap = new Minimap();
  public TurnTimer Timer { get; } = new TurnTimer();

  public Context (Room node) {
    current = node;
  }
  
  public Room GetCurrent() {
    return current;
  }

  public void UnlockMinimap() {
    minimap.Unlock();
  }

  public void ShowCurrentRoom() {
    var (textWidth, mapEndRow) = minimap.Show(current);
    current.Welcome(textWidth);

    // Keep the command prompt below the map.
    if (textWidth > 0 && Console.CursorTop < mapEndRow) {
      Console.SetCursorPosition(0, mapEndRow);
    }
  }
  
  public void Transition (string destination) {
    Room? next = current.FollowEdge(destination);
    if (next == null) {
      Typewriter.WriteLine("Du kan ikke gå til " + destination + " herfra.");
      return;
    }

    // The fallen shelf blocks the same passage from both sides.
    if ((current.GetName() == "Kontrolrum" && next.GetName() == "Gang mod Nord") ||
        (current.GetName() == "Gang mod Nord" && next.GetName() == "Kontrolrum")) {
      Typewriter.WriteLine("Den væltede reol spærrer passagen mellem Kontrolrum og Gang mod Nord.");
      return;
    }

    // Message regarding narrow passage
    if ((current.GetName() == "Gang mod Vest" && next.GetName() == "Kontor" && !hasSeenNarrowPassage) ||
        (current.GetName() == "Kontor" && next.GetName() == "Gang mod Vest" && !hasSeenNarrowPassage)) {
      int choice = Situation.NarrowPassage();
      switch (choice)
      {
        case 0: // null case
          MakeDone();
          break;
        case 1:
          return;
        case 2:
        Console.WriteLine("du vælger at gå igennem");
        hasPassedNarrowPassage = true;
        current = next;
        break;
      }
      hasSeenNarrowPassage = true;
    }
    
    if(next.GetName().ToLower() == "exit" && !IsExitUnblocked)
    {
        Typewriter.WriteLine("Døren er blokeret! Du skal bruge en brandøkse for komme igennem.");
        return;
    }

    if(next.GetName().ToLower() == "kantine" && !IsCanteenFireOut)
    {
        Typewriter.WriteLine("Der er brand i kantinen! Du skal bruge en brandslukker for komme igennem.");
        return;
    }
    
    current = next;
    if (!Console.IsOutputRedirected) {
      Console.Clear();
    }

    // En skade fra reolen eller passagen gør, at et rumskift tager to ture.
    int turnsPerMove = 1;
    if (isInjured || hasPassedNarrowPassage) {
      turnsPerMove = 2;
    }

    // Tæl turene enkeltvis, så hændelser stadig sker undervejs.
    for (int i = 0; i < turnsPerMove; i++) {
      Timer.Advance();
      if (done) {
        return;
      }
    }

    if (current.GetName() == "Exit") {
      won = true;
      ShowWinScreen();
      return;
    }

    ShowCurrentRoom();
    if(current.GetName() == "Laboratoriet" && !HasVisitedLab)
    {
        HasVisitedLab = true;
        Timer.SetTurn(47);
        Typewriter.WriteLineColor("Red", "Du indhånder giftige gasser, som gør dig svimmel og dårlig.");
    }
    if (current.GetName() == "Kontrolrum" && !hasSeenFallenShelf) {
      int choice = Situation.FallenShelf();
      if (choice == 0) {
        MakeDone();
        return;
      }
      if (choice == 1 || choice == 2) {
        isInjured = true;
      }
      hasSeenFallenShelf = true;
    }

    if (current.GetName() == "Samlingspunkt") {
      Quiz.StartQuiz();
      MakeDone();
    }
  }

  private void ShowWinScreen() {
    if (!Console.IsOutputRedirected) {
      Console.Clear();
    }

    Console.WriteLine();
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

  public bool HasWon() {
    return won;
  }
  
  public void MakeDone () {
    done = true;
  }
  
  public bool IsDone () {
    return done;
  }
}

