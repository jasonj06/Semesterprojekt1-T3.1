// Holder en liste over genstande. Spilleren og hvert rum har hver deres liste.
public class Inventory
{
    private List<Item> items;

    // En ny genstandsliste starter tom.
    public Inventory()
    {
        items = new List<Item>();
    }

    // Lægger en genstand ind på listen.
    public void AddItem(Item item)
    {
        items.Add(item);
    }

    // Fjerner den genstand, der bliver givet til metoden.
    public void RemoveItem(Item item)
    {
        items.Remove(item);
    }

    // Finder en genstand ud fra navnet. Store og små bogstaver gør ingen forskel.
    // Hvis navnet ikke findes, får vi null tilbage.
    public Item? FindItem(string itemName)
    {
        foreach (Item item in items)
        {
            if (string.Equals(item.GetName(), itemName, StringComparison.OrdinalIgnoreCase))
            {
                return item;
            }
        }
        return null;
    }

    // Giver listen videre, fx når genstandene skal vises på skærmen.
    public List<Item> GetItems()
    {
        return items;
    }

    // Tjekker, om listen indeholder en genstand med det id.
    public bool HasItem (string id)
    {
        foreach(Item item in items)
        {
            if (item.GetId() == id)
            {
                return true;
            }
        }
        return false;
    }
}
