namespace Lektion03Objekorientering;

public class Mekaniker : Medarbejder
{
    public int SvendeprøveÅr { get; set; }
    public double Timeløn { get; set; }

    public Mekaniker(CprNr cpr, string navn, Adresse adresse, int svendeprøveÅr, double timeløn) 
        : base(cpr, navn, adresse)
    {
        SvendeprøveÅr = svendeprøveÅr;
        Timeløn = timeløn;
    }

    public override double BeregnUgeløn()
    {
        return Timeløn * TimerPrUge;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Type: Mekaniker, Svendeprøve: {SvendeprøveÅr}, Timeløn: {Timeløn:C}";
    }
}
