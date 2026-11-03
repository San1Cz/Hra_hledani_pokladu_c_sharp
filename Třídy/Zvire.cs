namespace Třídy;

public class Zvire
{
    private string barva;
    private string zvuk;
    private int pocetNohou;
    private bool jeSamec;

    public Zvire(string barva, string zvuk, int pocetNohou, bool jeSamec)
    {
        this.barva = barva;
        this.zvuk = zvuk;
        this.pocetNohou = pocetNohou;
        this.jeSamec = jeSamec;
    }

    public static void VypisZvire(Zvire zvire)
    {
        string vystup = zvire.jeSamec ? "Samice" : "Samec";
        Console.WriteLine($"Barva zvířete: {zvire.barva}\n Zvuk který zvíře vydává: {zvire.zvuk} \nPočet nohou: {zvire.pocetNohou},\nPohlaví:{vystup}");
    }

    public bool MaViceJakDveNohy()
    {
        if (this.pocetNohou <= 2)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public void setBarva(string barva)
    {
        this.barva = barva;
    }
}