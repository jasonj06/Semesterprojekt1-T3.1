// Opretter rummene, lægger genstande i dem og forbinder rummene med hinanden.

class World {
  // Det rum, hvor spilleren starter.
  Room entry;


  // Her bygger vi hele fabrikken, inden spillet starter.
  public World()
  {
      // Hvert rum får et navn, en forkortelse, en plads på kortet og en beskrivelse.
      // Kolonnen vokser mod højre på kortet, og rækken vokser nedad.
      Room reception = new Room("Reception", "RE", 0, 2,
          "Du står i receptionen. Alarmen lyder, og området er forladt. " +
          "På skranken ligger papirer og forskellige efterladte genstande. " +
          "Måske er der noget brugbart");

      Room teknikrum = new Room("Teknikrum", "TR", 3, 1,
          "Du træder ind i teknikrummet. Maskinerne summer, og advarselslamper blinker. " +
          "Værktøj og teknisk udstyr ligger spredt omkring dig. " +
          "Det kunne være værd at undersøge rummet nærmere.");

      Room mellemgang = new Room("Mellemgang", "MG", 1, 2,
          "Du befinder dig i en smal mellemgang. Nødlyset blinker, " +
          "og du kan høre alarmen i det fjerne. " +
          "Langs væggene står enkelte skabe.");

      Room kontrolrum = new Room("Kontrolrum", "KR", 1, 1,
          "Du træder ind i kontrolrummet. Flere skærme viser advarsler, " +
          "og der ligger dokumenter på arbejdsstationerne. " +
          "Måske kan du finde oplysninger, som hjælper dig videre.");

      Room gangmodvest = new Room("Gang mod Vest", "GV", 1, 3,
          "Du bevæger dig ned ad gangen mod vest. Luften føles varm, " +
          "og der lugter svagt af røg." +
          "Det kan være en god idé at se sig omkring.");

      Room faellesomraade = new Room("Fællesområde", "FO", 2, 2,
          "Du kommer ind i fællesområdet. Stole er væltet, og papirer ligger på gulvet. " +
          "På væggen hænger forskellige opslag om virksomhedens sikkerhedsprocedurer. ");

      Room gangmodnord = new Room("Gang mod Nord", "GN", 2, 1,
          "Du træder ind i en lang gang mod nord. Nødlyset oplyser kun dele af området, men du kan se en advarelseslampe ved labratoriet. " +
          "Du tager en dyb indånding og lugter noget usædvanligt");

      Room laboratoriet = new Room("Laboratoriet", "LA", 2, 0,
          "Du træder forsigtigt ind i laboratoriet. Flere arbejdsstationer er forladte, " +
          "Der står forskelligt sikkerhedsudstyr i lokalet, som måske kan blive nyttigt senere.");

      Room kemikalielager = new Room("Kemikalielager", "KL", 0, 3,
          "Du befinder dig i kemikalielageret. Store beholdere står på hylderne, " +
          "og en kraftig lugt får dig til at være ekstra opmærksom. ");

      Room kontor = new Room("Kontor", "KO", 2, 3,
          "Du kommer ind på et forladt kontor. Computerskærmene lyser stadig, " +
          "og mapper ligger spredt over skrivebordene. ");

      Room foerstehjaelp = new Room("Førstehjælpsrum", "FH", 3, 3,
          "Du træder ind i førstehjælpsrummet. Et grønt førstehjælpsskilt hænger på væggen, " +
          "og skabe med medicinsk udstyr står langs siderne. ");

      Room kantine = new Room("Kantine", "KA", 4, 3,
          "Du befinder dig i kantinen." +
          "På opslagstavlen hænger forskellige dokumenter og billeder.");

      Room depot = new Room("Depot", "DE", 5, 3,
          "Du træder ind i depotet. Et lille mørkt rum med hylderne fyldt med kasser, værktøj og udstyr.");

      Room omklaedningsrum = new Room("Omklædningsrum", "OM", 4, 4,
          "Du kommer ind i omklædningsrummet. Flere skabe står åbne, " +
          "og arbejdstøj ligger spredt på bænkene. ");

      Room udgang = new Room("Exit", "EX", 2, 4,
          "Du får øje på bygningens udgang. Den friske luft kan næsten mærkes, " +
          "men du skal stadig sikre dig, at du kan komme sikkert ud.");

      Room samlingspunkt = new Room("Samlingspunkt", "SP", 2, 5,
          "Du er nået frem til samlingsstedet uden for bygningen. " +
          "Andre medarbejdere er samlet her, mens beredskabet arbejder på at håndtere ulykken. " +
          "Du er nu i sikkerhed. " +
          "Bereskabet vil stille dig nogle spørgsmål");

  // Her bestemmer vi, hvilke genstande der ligger i hvilke rum fra starten.

  // Brandslukkeren ligger i teknikrummet.
  teknikrum.AddItem(new Item("1", "Brandslukker",
      "Bruges til at slukke en mindre brand, hvis det er sikkert",
      "Sikkerhedsudstyr", true));

  // Førstehjælpskassen ligger i førstehjælpsrummet.
  foerstehjaelp.AddItem(new Item("3", "Førstehjælpskasse",
      "Bruges til at behandle skader og forbrændinger",
      "Førstehjælp", true));

  // Planen findes i receptionen og bruges til at låse kortet op.
  reception.AddItem(new Item("4", "Evakueringsplan",
      "Låser minimappet op, når du bruger den",
      "Dokument", true));

  // Øksen skal hentes i depotet, før udgangen kan åbnes.
  depot.AddItem(new Item("5", "Brandøkse",
      "Bruges til at åbne bestemte blokerede passager",
      "Værktøj", false));


    // En forbindelse går kun én vej, så vi opretter også vejen tilbage.
    // Først forbindelserne i venstre side af kortet.
    reception.AddEdge("east", mellemgang);
    reception.AddEdge("south", kemikalielager);

    kemikalielager.AddEdge("north", reception);
    kemikalielager.AddEdge("east", gangmodvest);

    mellemgang.AddEdge("west", reception);
    mellemgang.AddEdge("north", kontrolrum);
    mellemgang.AddEdge("east", faellesomraade);
    mellemgang.AddEdge("south", gangmodvest);

    kontrolrum.AddEdge("south", mellemgang);
    kontrolrum.AddEdge("east", gangmodnord);

    gangmodvest.AddEdge("west", kemikalielager);
    gangmodvest.AddEdge("north", mellemgang);
    gangmodvest.AddEdge("east", kontor);

    // De midterste rum, udgangen og samlingspunktet.
    laboratoriet.AddEdge("south", gangmodnord);

    gangmodnord.AddEdge("north", laboratoriet);
    gangmodnord.AddEdge("west", kontrolrum);
    gangmodnord.AddEdge("east", teknikrum);
    gangmodnord.AddEdge("south", faellesomraade);

    faellesomraade.AddEdge("north", gangmodnord);
    faellesomraade.AddEdge("west", mellemgang);
    faellesomraade.AddEdge("south", kontor);

    kontor.AddEdge("north", faellesomraade);
    kontor.AddEdge("west", gangmodvest);
    kontor.AddEdge("east", foerstehjaelp);
    kontor.AddEdge("south", udgang);

    udgang.AddEdge("north", kontor);
    udgang.AddEdge("south", samlingspunkt);

    samlingspunkt.AddEdge("north", udgang);

    // Rummene i højre side af bygningen.

    teknikrum.AddEdge("west", gangmodnord);

    foerstehjaelp.AddEdge("west", kontor);
    foerstehjaelp.AddEdge("east", kantine);

    kantine.AddEdge("west", foerstehjaelp);
    kantine.AddEdge("east", depot);
    kantine.AddEdge("south", omklaedningsrum);

    depot.AddEdge("west", kantine);

    omklaedningsrum.AddEdge("north", kantine);

    this.entry = reception; // Spilleren starter i receptionen.
  }

  // Giver startrummet videre til Context, når spillet oprettes.
  public Room GetEntry () {
    return entry;
  }
}
