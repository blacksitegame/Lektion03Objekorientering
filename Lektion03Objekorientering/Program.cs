namespace Lektion03Objekorientering;

class Program
{
    static void Main(string[] args)
    {
        // Exercise 3.0: Shapes
        Console.WriteLine("--- Exercise 3.0: Shapes ---");
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Circle(10, 10, 5));
        shapes.Add(new Rectangle(20, 20, 4, 6));
        shapes.Add(new Circle(0, 0, 2.5));

        foreach (var shape in shapes)
        {
            Console.WriteLine($"Shape type: {shape.GetType().Name}, Area: {shape.Area():F2}");
        }
        Console.WriteLine();

        // Exercise 3.1 - 3.7: Medarbejdere and Firma
        Console.WriteLine("--- Exercise 3.1 - 3.7: Medarbejdere & Firma ---");

        var addr1 = new Adresse("Hovedgaden", "10", "8220", "Brabrand");
        var addr2 = new Adresse("Åboulevarden", "5", "8000", "Aarhus");
        var addr3 = new Adresse("Vibyvej", "2", "8260", "Viby");
        var addr4 = new Adresse("Strandvejen", "100", "8240", "Risskov");
        var addrFirma = new Adresse("Industrivej", "99", "9000", "Aalborg");

        var morten = new Mekaniker(new CprNr("211271", "7777"), "Morten", addr1, 1995, 150.5);
        var karina = new Mekaniker(new CprNr("141174", "8888"), "Karina", addr2, 1998, 160.0);
        var jens = new Værkfører(new CprNr("010180", "1234"), "Jens", addr3, 2000, 180.0, 2010, 500.0);
        var ole = new Synsmand(new CprNr("050585", "4321"), "Ole", addr4, 2005, 170.0, 15);
        
        var firma = new Firma("AutoMesters A/S", addrFirma);

        var list = new MedarbejderListe<string>(); // Using string key as per 3.5 end / 3.6 hint
        
        // Use Cpr.ToString() or just arbitrary keys
        list.AddElement(morten.Cpr.ToString(), morten);
        list.AddElement(karina.Cpr.ToString(), karina);
        list.AddElement(jens.Cpr.ToString(), jens);
        list.AddElement(ole.Cpr.ToString(), ole);
        list.AddElement("FIRMA_1", firma);

        Console.WriteLine($"Antal elementer i listen: {list.Size()}");

        // Test retrieval
        var retrievedMorten = list.GetElement(morten.Cpr.ToString());
        if (retrievedMorten is Medarbejder m1)
        {
            Console.WriteLine($"Fundet Medarbejder: {m1.Navn}, Ugeløn: {m1.BeregnUgeløn():C}");
        }

        var retrievedFirma = list.GetElement("FIRMA_1");
        Console.WriteLine($"Fundet Firma: {retrievedFirma}"); // Firma.ToString()

        Console.WriteLine();

        // Exercise 3.8: Time struct
        Console.WriteLine("--- Exercise 3.8: Time Struct ---");
        Time t1 = new Time("08:30:00");
        Time t2 = t1; // Struct copy
        t2.Hour = t2.Hour + 2; // Add 2 hours

        Console.WriteLine($"t1: {t1}");
        Console.WriteLine($"t2: {t2}");
        
        // Test wrap around
        Time t3 = new Time(23, 59, 59);
        Console.WriteLine($"t3 before: {t3}");
        t3.Sek = t3.Sek + 1; // Should wrap to 00:00:00 technically if logic handles minute carry over?
        // Wait, my setter logic:
        // int h = Hour; int m = Min; int total = h*3600 + m*60 + value;
        // If I set Sek = 60 (existing 59 + 1 passed as value), it will calculate based on existing H and M.
        // If I pass '60' to Sek setter?
        // The exercise example: t2.Hour = t2.Hour + 2; works because t2.Hour returns int, we add 2, pass to setter.
        // My setter logic for Sek: calculates total seconds using current H, M and NEW S.
        // If I do t3.Sek = t3.Sek + 1, I am passing 60 to Sek setter.
        // total = 23*3600 + 59*60 + 60 = 82800 + 3540 + 60 = 86400.
        // 86400 % 86400 = 0. So it becomes 00:00:00. Correct.
        
        // However, if I just wanted to add 1 second, I should probably expose an AddSeconds method or similar, 
        // but the exercise only asks for properties.
        // Using property setter with out-of-range value (like 60) works with my logic.
        
        Console.WriteLine($"t3 after setting Sek=60: {t3}");
        
    }
}