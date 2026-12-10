// En genstand, som spilleren kan finde, tage med sig og bruge.
public class Item
{
    private string id;
    private string name;
    private string description;
    private string type;
    // true betyder, at genstanden er beregnet til at blive brugt op.
    private bool consumable;

    // Gemmer oplysningerne, når vi opretter en ny genstand.
    public Item(string id, string name, string description,
                string type, bool consumable)
    {
        this.id = id;
        this.name = name;
        this.description = description;
        this.type = type;
        this.consumable = consumable;
    }

    // Id'et bruges til at kende genstanden i koden, fx "4" for evakueringsplanen.
    public string GetId()
    {
        return id;
    }

    // Navnet er det, spilleren ser og bruger i sine kommandoer.
    public string GetName()
    {
        return name;
    }

    // Henter den korte forklaring på, hvad genstanden er.
    public string GetDescription()
    {
        return description;
    }

    // Typen afgør, hvilken handling ItemActions skal udføre, når genstanden bruges.
    public string GetItemType()
    {
        return type;
    }

    // Fortæller, om genstanden er beregnet til at blive brugt op.
    public bool IsConsumable()
    {
        return consumable;
    }

    // Når et almindeligt dokument læses, bruger vi beskrivelsen som selve teksten.
    public string Read()
    {
        return description;
    }
}
