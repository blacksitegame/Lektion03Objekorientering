namespace Lektion03Objekorientering;

public class Værkfører : Mekaniker
{
    public int UdnævnelsesÅr { get; set; }
    public double TillægPrUge { get; set; }

    public Værkfører(CprNr cpr, string navn, Adresse adresse, int svendeprøveÅr, double timeløn, int udnævnelsesÅr, double tillægPrUge)
        : base(cpr, navn, adresse, svendeprøveÅr, timeløn)
    {
        UdnævnelsesÅr = udnævnelsesÅr;
        TillægPrUge = tillægPrUge;
    }

    public override double BeregnUgeløn()
    {
        return base.BeregnUgeløn() + TillægPrUge;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Type: Værkfører, Udnævnt: {UdnævnelsesÅr}, Tillæg: {TillægPrUge:C}";
    }
}
