// Holder styr på spillerens rum, skader og fremgang gennem spillet.
 
class Context {
  Room current;
  bool done = false;
  bool won = false;
  // Reolen bliver væk, når spilleren har valgt at skubbe til den eller klatre over den.
  private bool isShelfRemoved = false;
  // Skaderne huskes hver for sig, så spilleren kan have begge på én gang.
  private bool isInjuredFromShelf = false;
  private bool isInjuredFromPassage = false;
  // Bliver true, når brandøksen har åbnet udgangen.
  public bool IsExitUnblocked = false;
  // Bliver true, når branden i kantinen er slukket.
  public bool IsCanteenFireOut = false;
  // Laboratoriets tidsstraf skal kun gives ved det første besøg.
  public bool HasVisitedLab = false;
  // Når passagen er brugt, skal vi ikke stille spørgsmålet igen.
  public bool hasSeenNarrowPassage = false;
  // Kort og turtæller hører til det spil, der er i gang.
  private readonly Minimap minimap = new Minimap();
  public TurnTimer Timer { get; } = new TurnTimer();

  // Får startrummet fra World og placerer spilleren der.
  public Context (Room node) {
    current = node;
  }
  
  // Giver adgang til det rum, spilleren står i, fx når der skal søges.
  public Room GetCurrent() {
    return current;
  }

  // Kaldes, når spilleren bruger evakueringsplanen.
  public void UnlockMinimap() {
    minimap.Unlock();
  }

  // Viser rumbeskrivelsen, udgangene og kortet, hvis det er låst op.
  public void ShowCurrentRoom() {
    // Kan slås til under test, hvis vi vil følge turantallet på skærmen.
    // Console.WriteLine("Tur: " + Timer.CurrentTurn);
    // Kortet fortæller, hvor meget plads teksten har, og hvor kortet slutter.
    var (textWidth, mapEndRow) = minimap.Show(current);
    current.Welcome(textWidth);

    // Læg skrivefeltet under kortet, så kommandoen ikke bliver skrevet oven i det.
    if (textWidth > 0 && Console.CursorTop < mapEndRow) {
      Console.SetCursorPosition(0, mapEndRow);
    }
  }
  
  // Forsøger at skifte rum og tjekker først, om vejen er åben.
  public void Transition (string destination) {
    // null betyder, at der ikke er en udgang med det navn eller den retning.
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

    // Vi spørger om passagen, indtil spilleren har valgt at gå igennem den.
    if ((current.GetName() == "Gang mod Vest" && next.GetName() == "Kontor" && !hasSeenNarrowPassage) ||
        (current.GetName() == "Kontor" && next.GetName() == "Gang mod Vest" && !hasSeenNarrowPassage)) {
      int choice = Situation.NarrowPassage(isInjuredFromShelf);
      switch (choice)
      {
        case 0: // Der kan ikke læses mere fra konsollen, så spillet afsluttes.
          MakeDone();
          return;
        case 1:
          // Et nej lader spilleren blive i det samme rum.
          return;
        case 2:
          // Et ja giver en skade og gør, at spørgsmålet ikke kommer igen.
          Console.WriteLine("du vælger at gå igennem");
          isInjuredFromPassage = true;
          current = next;
          break;
      }
      hasSeenNarrowPassage = true;
    }
    
    // Brandøksen skal åbne udgangen, før spilleren kan gå ud.
    if (next.GetName().ToLower() == "exit" && !IsExitUnblocked)
    {
      Typewriter.WriteLine("Døren er blokeret! Du skal bruge en brandøkse for komme igennem.");
      return;
    }

    // Spilleren kan først gå ind i kantinen, når branden er slukket.
    if (next.GetName().ToLower() == "kantine" && !IsCanteenFireOut)
    {
      Typewriter.WriteLine("Der er brand i kantinen! Du skal bruge en brandslukker for komme igennem.");
      return;
    }
    
    // Et rumskift starter på en ryddet skærm.
    current = next;
    GameScreens.Clear();

    // Vi ganger tiden med to for hver skade: 1 tur bliver til 2 og derefter 4.
    int turnsPerMove = 1;
    if (isInjuredFromShelf) {
      turnsPerMove *= 2;
    }
    if (isInjuredFromPassage) {
      turnsPerMove *= 2;
    }

    // Turene tælles enkeltvis, så røgen også kan ramme midt i et rumskift.
    for (int i = 0; i < turnsPerMove; i++) {
      Timer.Advance();
      if (done) {
        return;
      }
    }

    // Her er spilleren nået ud. Game venter derefter på Enter til samlingspunktet.
    if (current.GetName() == "Exit") {
      won = true;
      GameScreens.ShowWin();
      return;
    }

    ShowCurrentRoom();
    // Første besøg i laboratoriet rykker tiden frem til mindst tur 47.
    if (current.GetName() == "Laboratoriet" && !HasVisitedLab)
    {
      HasVisitedLab = true;
      Timer.SetTurn(47);
      Typewriter.WriteLineColor("Red", "Du indhånder giftige gasser, som gør dig svimmel og dårlig.");
    }
    // Reolen giver et nyt valg ved hvert besøg, indtil den er flyttet væk.
    if (current.GetName() == "Kontrolrum" && !isShelfRemoved) {
      int choice = Situation.FallenShelf(isInjuredFromPassage);
      if (choice == 0) {
        MakeDone();
        return;
      }
      if (choice == 1 || choice == 2) {
        // Skaden bliver, men reolen spærrer ikke længere passagen.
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

    // Den afsluttende quiz starter først, når spilleren er ved samlingspunktet.
    if (current.GetName() == "Samlingspunkt") {
      Quiz.StartQuiz();
      MakeDone();
    }
  }

  // Fortæller, om spilleren er nået til udgangen.
  public bool HasWon() {
    return won;
  }
  
  // Får kommandoløkken i Game til at stoppe.
  public void MakeDone () {
    done = true;
  }
  
  // Bruges til at tjekke, om spillet er afsluttet.
  public bool IsDone () {
    return done;
  }
}
