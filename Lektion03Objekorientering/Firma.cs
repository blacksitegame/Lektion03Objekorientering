namespace Lektion03Objekorientering;

public class Firma : IHarAdresse
{
    public string Navn { get; set; }
    public Adresse Adresse { get; set; }

    public Firma(string navn, Adresse adresse)
    {
        Navn = navn;
        Adresse = adresse;
    }

    public override string ToString()
    {
        return $"Firma: {Navn}, Adresse: {Adresse}";
    }
}
