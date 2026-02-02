namespace Lektion03Objekorientering;

public class CprNr
{
    public string BirthDate { get; set; }
    public string SequenceNumber { get; set; }

    public CprNr(string bDate, string sNumber)
    {
        BirthDate = bDate;
        SequenceNumber = sNumber;
    }

    public override string ToString()
    {
        return $"{BirthDate}-{SequenceNumber}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is CprNr other)
        {
            return BirthDate == other.BirthDate && SequenceNumber == other.SequenceNumber;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(BirthDate, SequenceNumber);
    }
}
