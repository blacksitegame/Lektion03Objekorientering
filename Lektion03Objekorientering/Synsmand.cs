namespace Lektion03Objekorientering;

public class Synsmand : Mekaniker
{
    public int AntalSynPrUge { get; set; }

    public Synsmand(CprNr cpr, string navn, Adresse adresse, int svendeprøveÅr, double timeløn, int antalSynPrUge)
        : base(cpr, navn, adresse, svendeprøveÅr, timeløn)
    {
        AntalSynPrUge = antalSynPrUge;
    }

    public override double BeregnUgeløn()
    {
        return AntalSynPrUge * 290;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Type: Synsmand, Syn/uge: {AntalSynPrUge}";
    }
}
