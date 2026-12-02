namespace list;

public class BorsaHisse
{
    public string company;
    public double price;
    public int lot;
    public double sumPrice;

    public void BilgiYaz()
    {
        sumPrice = lot * price;
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Company:{company} Price:{price} Piece:{lot} Total Price:{sumPrice}");
        Console.ResetColor();
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<BorsaHisse> portfoy = new List<BorsaHisse>();
        portfoy.Add(new BorsaHisse {company="ASELS",price=398.35,lot=21 });
        portfoy.Add(new BorsaHisse {company="TUKAS",price=2.43,lot=145 });
        portfoy.Add(new BorsaHisse {company="TUPRS",price=239.78,lot=23 });
        portfoy.Add(new BorsaHisse {company="EREGL",price=40.23,lot=19 });
        portfoy.Add(new BorsaHisse {company="BIMAS",price=851,lot=0 });
        foreach (BorsaHisse h in portfoy)
        {
            h.BilgiYaz();
        }

        List<BorsaHisse> pahalihisse = portfoy.FindAll(h => h.price > 200);
        Console.Write("Pahali hisseler=>");
        foreach (BorsaHisse h in pahalihisse)
        {
            Console.Write(" "+h.company);
        }

        BorsaHisse aranan = portfoy.Find(h => h.lot == 0);
        Console.Write("\nAranan hisse bulundu-->");
        aranan.BilgiYaz();
        portfoy.RemoveAll(h=>h.lot==0);
        foreach (BorsaHisse h in portfoy)
        {
            h.BilgiYaz();
        }
    }
    
}