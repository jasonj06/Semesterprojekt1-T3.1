// Håndterer, hvad der sker, når spilleren bruger en genstand.
static class ItemActions
{
  // Finder genstanden og udfører den handling, der hører til.
  public static void Use(string itemName, Inventory inventory, Context context)
  {
    // Spilleren skal skrive navnet på en genstand efter kommandoen brug.
    if (itemName.Length == 0)
    {
      Typewriter.WriteLine("Skriv brug efterfulgt af genstandens navn.");
      return;
    }

    // Man kan kun bruge en genstand, man allerede har taget med sig.
    Item? item = inventory.FindItem(itemName);
    if (item == null)
    {
      Typewriter.WriteLine("Du har ikke " + itemName + " i din inventory.");
      return;
    }

    // Planen bruges op, når den låser kortet op og viser vejledningen.
    if (item.GetId() == "4")
    {
      inventory.RemoveItem(item);
      context.UnlockMinimap();

      if (!GameScreens.ShowTutorial())
      {
        context.MakeDone();
        return;
      }
      context.ShowCurrentRoom();
      return;
    }

    // Resten af genstandene håndteres efter deres type.
    switch (item.GetItemType())
    {
      case "Førstehjælp":
        // Behandlingen koster 20 ture, så branden kan nå at sprede sig imens.
        inventory.RemoveItem(item);
        Typewriter.WriteLine("Du bruger førstehjælpskassen. Du bruger førstehjælpskassen til at behandle dine skader og forbrændinger, men dette tager dig lang tid.");

        // Gå én tur frem ad gangen, så hændelser også bliver udløst undervejs.
        for (int i = 0; i < 20; i++)
        {
          context.Timer.Advance();
          if (context.IsDone())
          {
            // Vi stopper straks, hvis spillet tabes midt i behandlingen.
            return;
          }
        }

        break;
      case "Dokument":
        // Et almindeligt dokument viser blot sin beskrivelse.
        Typewriter.WriteLine(item.Read());
        break;
      case "Sikkerhedsudstyr":
        // Branden i kantinen slukkes fra førstehjælpsrummet ved siden af.
        if (context.GetCurrent().GetName().ToLower() == "førstehjælpsrum")
        {
          context.IsCanteenFireOut = true;
          Typewriter.WriteLine("Du slukkede branden i kantinen.");
        }
        else
        {
          Typewriter.WriteLine("Du kan ikke bruge " + item.GetName() + " her.");
        }
        break;
      case "Værktøj":
        // Brandøksen åbner vejen fra kontoret til udgangen.
        if (context.GetCurrent().GetName().ToLower() == "kontor")
        {
          context.IsExitUnblocked = true;
          Typewriter.WriteLine("Du svinger med alt din kraft brandøksen og smadre blokeringen til udgangen");
        }
        else
        {
          Typewriter.WriteLine("Du kan ikke bruge " + item.GetName() + " her.");
        }
        break;
      default:
        // Andre typer har endnu ikke en handling, så spilleren får en besked.
        Typewriter.WriteLine("Du kan ikke bruge " + item.GetName() + " her.");
        break;
    }
  }
}
