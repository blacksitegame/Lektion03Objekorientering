namespace Lektion03Objekorientering;

public class Medarbejder : IHarAdresse
{
    public CprNr Cpr { get; set; }
    public string Navn { get; set; }
    public Adresse Adresse { get; set; }

    private const int _timerPrUge = 37;

    public int TimerPrUge
    {
        get { return _timerPrUge; }
    }

    public Medarbejder(CprNr cpr, string navn, Adresse adresse)
    {
        Cpr = cpr;
        Navn = navn;
        Adresse = adresse;
    }

    public virtual double BeregnUgeløn()
    {
        return 0.0;
    }

    public override string ToString()
    {
        return $"Navn: {Navn}, Cpr: {Cpr}, Adresse: {Adresse}, Ugeløn: {BeregnUgeløn():C}";
    }
}
