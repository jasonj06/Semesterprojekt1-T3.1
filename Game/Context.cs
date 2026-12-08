/* Context class to hold all context relevant to a session.
 */
 
class Context {
  Room current;
  bool done = false;
  bool won = false;
  private bool isShelfRemoved = false;
  private bool isInjuredFromShelf = false;
  private bool isInjuredFromPassage = false;
  public bool IsExitUnblocked = false;
  public bool IsCanteenFireOut = false;
  public bool HasVisitedLab = false;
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
    // Console.WriteLine("Tur: " + Timer.CurrentTurn);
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

    // Reolen spærrer fra begge sider, indtil spilleren har fået den væk.
    if (!isShelfRemoved &&
        ((current.GetName() == "Kontrolrum" && next.GetName() == "Gang mod Nord") ||
         (current.GetName() == "Gang mod Nord" && next.GetName() == "Kontrolrum"))) {
      Typewriter.WriteLine("Den væltede reol spærrer passagen mellem Kontrolrum og Gang mod Nord.");
      return;
    }

    // Message regarding narrow passage
    if ((current.GetName() == "Gang mod Vest" && next.GetName() == "Kontor" && !hasSeenNarrowPassage) ||
        (current.GetName() == "Kontor" && next.GetName() == "Gang mod Vest" && !hasSeenNarrowPassage)) {
      int choice = Situation.NarrowPassage(isInjuredFromShelf);
      switch (choice)
      {
        case 0: // null case
          MakeDone();
          return;
        case 1:
          return;
        case 2:
          Console.WriteLine("du vælger at gå igennem");
          isInjuredFromPassage = true;
          current = next;
          break;
      }
      hasSeenNarrowPassage = true;
    }
    
    if (next.GetName().ToLower() == "exit" && !IsExitUnblocked)
    {
      Typewriter.WriteLine("Døren er blokeret! Du skal bruge en brandøkse for komme igennem.");
      return;
    }

    if (next.GetName().ToLower() == "kantine" && !IsCanteenFireOut)
    {
      Typewriter.WriteLine("Der er brand i kantinen! Du skal bruge en brandslukker for komme igennem.");
      return;
    }
    
    current = next;
    GameScreens.Clear();

    // Hver skade fordobler tiden: én skade giver 2 ture, begge giver 4.
    int turnsPerMove = 1;
    if (isInjuredFromShelf) {
      turnsPerMove *= 2;
    }
    if (isInjuredFromPassage) {
      turnsPerMove *= 2;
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
      GameScreens.ShowWin();
      return;
    }

    ShowCurrentRoom();
    if (current.GetName() == "Laboratoriet" && !HasVisitedLab)
    {
      HasVisitedLab = true;
      Timer.SetTurn(47);
      Typewriter.WriteLineColor("Red", "Du indhånder giftige gasser, som gør dig svimmel og dårlig.");
    }
    if (current.GetName() == "Kontrolrum" && !isShelfRemoved) {
      int choice = Situation.FallenShelf(isInjuredFromPassage);
      if (choice == 0) {
        MakeDone();
        return;
      }
      if (choice == 1 || choice == 2) {
        isInjuredFromShelf = true;
        isShelfRemoved = true;
      }

      // Valg 3 fører tilbage til gangen. De andre valg bliver i kontrolrummet.
      if (choice == 3) {
        Transition("Mellemgang");
        return;
      }
      ShowCurrentRoom();

    }

    if (current.GetName() == "Samlingspunkt") {
      Quiz.StartQuiz();
      MakeDone();
    }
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
