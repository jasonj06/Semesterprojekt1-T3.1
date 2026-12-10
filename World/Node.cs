// Fælles kode til rummenes navne og forbindelser. Room arver fra denne klasse.

class Node {
  protected string name;
  // En retning gemmes sammen med det rum, den fører til.
  // OrdinalIgnoreCase gør, at store og små bogstaver bliver behandlet ens.
  protected Dictionary<string, Node> edges = new Dictionary<string, Node>(StringComparer.OrdinalIgnoreCase);
  
  // Gemmer det navn, vi giver stedet, når det oprettes.
  public Node (string name) {
    this.name = name;
  }
  
  // Henter navnet, fx når udgangene skal vises til spilleren.
  public String GetName () {
    return name;
  }
  
  // Tilføjer en udgang herfra til et andet rum.
  public void AddEdge (string name, Node node) {
    edges.Add(name, node);
  }
  
  // Finder det rum, spilleren vil gå til. Et ukendt navn giver null tilbage.
  public virtual Node? FollowEdge (string destination) {
    // Først ser vi, om spilleren skrev en retning.
    if (edges.TryGetValue(destination, out Node? next)) {
      return next;
    }

    // Ellers leder vi efter et rumnavn blandt udgangene.
    foreach (Node node in edges.Values) {
      if (string.Equals(node.GetName(), destination, StringComparison.OrdinalIgnoreCase)) {
        return node;
      }
    }

    return null;
  }
}

