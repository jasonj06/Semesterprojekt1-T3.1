// Holder styr på, hvor mange ture der er gået i spillet.
class TurnTimer
{
  // Andre klasser kan læse tallet, men kun denne klasse kan ændre det.
  public int CurrentTurn { get; private set; } = 0;

  // Brandspredningen tilmelder sig her og får besked med det nye turantal.
  public event Action<int>? TurnChanged;

  // Går én tur frem og giver besked til dem, der følger turtælleren.
  public void Advance()
  {
    CurrentTurn++;
    // Spørgsmålstegnet gør, at vi kun sender beskeden, hvis nogen har tilmeldt sig.
    TurnChanged?.Invoke(CurrentTurn);
  }

  // Sætter turantallet direkte til et bestemt tal, fx efter et besøg i laboratoriet.
  public void SetTurn(int turn)
  {
    // Tiden må kun gå fremad, så vi ikke kan sætte turantallet ned igen.
    if (turn > CurrentTurn)
    {
      CurrentTurn = turn;
      TurnChanged?.Invoke(CurrentTurn);
    }
  }
}
