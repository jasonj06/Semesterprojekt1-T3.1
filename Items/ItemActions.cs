// Håndterer, hvad der sker, når spilleren bruger en genstand.
static class ItemActions
{
  public static void Use(string itemName, Inventory inventory, Context context)
  {
    if (itemName.Length == 0)
    {
      Typewriter.WriteLine("Skriv brug efterfulgt af genstandens navn.");
      return;
    }

    Item? item = inventory.FindItem(itemName);
    if (item == null)
    {
      Typewriter.WriteLine("Du har ikke " + itemName + " i din inventory.");
      return;
    }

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

    switch (item.GetItemType())
    {
      case "Førstehjælp":
        inventory.RemoveItem(item);
        Typewriter.WriteLine("Du bruger førstehjælpskassen. Du bruger førstehjælpskassen til at behandle dine skader og forbrændinger, men dette tager dig lang tid.");

        // Gå én tur frem ad gangen, så hændelser også bliver udløst undervejs.
        for (int i = 0; i < 20; i++)
        {
          context.Timer.Advance();
          if (context.IsDone())
          {
            return;
          }
        }

        break;
      case "Dokument":
        Typewriter.WriteLine(item.Read());
        break;
      case "Sikkerhedsudstyr":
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
        Typewriter.WriteLine("Du kan ikke bruge " + item.GetName() + " her.");
        break;
    }
  }
}
