namespace Třídy;

class Program
{
    static void Main(string[] args)
    {
        Zvire tygr = new Zvire("oranžová", "mňau", 4, false);
        Zvire.VypisZvire(tygr);
        Zvire sliz = new Zvire("zelená", "čvacht", 0, true);
        Console.WriteLine(sliz.MaViceJakDveNohy());
        Console.WriteLine(tygr.MaViceJakDveNohy());
    }
    
}


