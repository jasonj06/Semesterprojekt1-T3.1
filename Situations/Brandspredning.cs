// Reagerer på turantallet med røg og afslutning af spillet.
public class BrandSpredning
{
    // Viser beskeden for den aktuelle tur. true betyder, at Game skal stoppe spillet.
    public bool CheckTurn(int turn, bool hasVisitedLab)
    {
        // Laboratoriet kan springe tiden frem til tur 47, så vi har også en slutning ved 50.
        if (turn >= 50)
        {
            if (hasVisitedLab)
            {
                Typewriter.WriteLineColor("Red", "De gifte gasser fra Laboratoriet har overmandet dig, og du besvimmer i røgen. Game Over!");
            }
            else
            {
                Typewriter.WriteLineColor("Red", "Du besvimmer fordi røgen overmander dig. Game Over!");
            }
            return true;
        }
        // Tur 5, 15 og 30 giver advarsler om røg. På tur 35 taber spilleren.
        switch (turn)
        {
            case 5:
                Typewriter.WriteLineColor("red", "Der kommer en dump lyd fra gangen, og en svag lugt af røg breder sig.");
                break;

            case 15:
                Typewriter.WriteLineColor("red", "Røg siver nu ind under dørene. Du begynder at hoste.");
                break;

            case 30:
                Typewriter.WriteLineColor("red", "Røgen er tyk og sort. Det svier i øjnene – du skal ud nu!");
                break;

            case 35:
                Typewriter.WriteLineColor("red", "Røgen overmander dig, og du besvimer. Game Over!");
                return true; // Signalerer at spillet er tabt
        }

        return false; // Spillet fortsætter
    }
}
