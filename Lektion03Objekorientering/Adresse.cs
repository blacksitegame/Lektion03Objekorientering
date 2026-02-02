namespace Lektion03Objekorientering;

public class Adresse
{
    public string Vejnavn { get; set; }
    public string Nummer { get; set; }
    public string Postnummer { get; set; }
    public string By { get; set; }

    public Adresse(string vejnavn, string nummer, string postnummer, string by)
    {
        Vejnavn = vejnavn;
        Nummer = nummer;
        Postnummer = postnummer;
        By = by;
    }

    public override string ToString()
    {
        return $"{Vejnavn} {Nummer}, {Postnummer} {By}";
    }
}
