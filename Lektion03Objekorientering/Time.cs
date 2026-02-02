namespace Lektion03Objekorientering;

public struct Time
{
    private int _secondsSinceMidnight;
    private const int _maxSeconds = 24 * 3600;

    public int Hour
    {
        get { return _secondsSinceMidnight / 3600; }
        set
        {
            int temp = _secondsSinceMidnight % 3600;
            _secondsSinceMidnight = (temp + value * 3600) % _maxSeconds;
        }
    }

    public int Min
    {
        get { return (_secondsSinceMidnight % 3600) / 60; }
        set
        {
            int h = Hour;
            int s = Sek;
            int total = h * 3600 + value * 60 + s;
            _secondsSinceMidnight = total % _maxSeconds;
        }
    }

    public int Sek
    {
        get { return _secondsSinceMidnight % 60; }
        set
        {
            int h = Hour;
            int m = Min;
            int total = h * 3600 + m * 60 + value;
            _secondsSinceMidnight = total % _maxSeconds;
        }
    }

    public Time(string time)
    {
        // Format: "hh:mm:ss"
        string[] parts = time.Split(':');
        if (parts.Length != 3) throw new ArgumentException("Invalid time format");
        
        int h = int.Parse(parts[0]);
        int m = int.Parse(parts[1]);
        int s = int.Parse(parts[2]);

        _secondsSinceMidnight = (h * 3600 + m * 60 + s) % _maxSeconds;
    }

    public Time(int h, int m, int s)
    {
        _secondsSinceMidnight = (h * 3600 + m * 60 + s) % _maxSeconds;
    }

    public override string ToString()
    {
        return $"{Hour:D2}:{Min:D2}:{Sek:D2}";
    }
}
