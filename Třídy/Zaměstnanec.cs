namespace Třídy;

public class Zaměstnanec
{
    private string jmeno;
    private int zakladniPlat = 25000;
    private string pozice;

    public Zaměstnanec(string jmeno, string pozice)
    {
        this.jmeno = jmeno;
        this.pozice = pozice;
    }

    public void bonusZaPozici()
    {
        string pozice = this.pozice.ToLower();
        switch (this.pozice)
        {
            case "programator" or   "programátor":
                this.zakladniPlat += 10000;
                break;
            case "sitar" or "síťař":
                this.zakladniPlat += 5000;
                break;
            case "it operátor" or "it operator" :
                this.zakladniPlat += 2000;
                break;
            case "elektrikář" or "elektrikar" :
                this.zakladniPlat += 1000;
                break;
            case "údržbář" or "udrzbar" or "udržbář":
                this.zakladniPlat += 500;
                break;
            
        }
    }
}