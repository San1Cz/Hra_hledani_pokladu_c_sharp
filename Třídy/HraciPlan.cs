namespace Třídy;

public class HraciPlan
{
    private int pocetPokladu;
    private char[] hraciDeska;
    private int obtiznost;
    private bool[] jeZdePoklad;

    public HraciPlan( int obtiznost)
    { 
        this.obtiznost = obtiznost;
        switch (obtiznost)
        {
            
            
            case 1:
                pocetPokladu = 1;
                hraciDeska = new char[10];
                jeZdePoklad = new bool[hraciDeska.Length];
               
                
                break;
            case 2:
                pocetPokladu = 3;
                hraciDeska = new char[15];
                jeZdePoklad = new bool[hraciDeska.Length];
                break;
            case 3:
                pocetPokladu = 5;
                hraciDeska = new char[50];
                jeZdePoklad = new bool[hraciDeska.Length];
                break;
               
        }

        for (int i = 0; i < hraciDeska.Length; i++)
        {
            hraciDeska[i] = '.';
            jeZdePoklad[i] = false;
        }
        Random rand = new Random();
        for (int i = 0; i < pocetPokladu; i++)
        {
            
           int nahodne = rand.Next(0, jeZdePoklad.Length);
           jeZdePoklad[nahodne] = true;
        }

       
    }

    public void vypisPlan()
    {
        for (int i = 0; i < hraciDeska.Length; i++)
        {
            Console.Write(hraciDeska[i]);
            
        }

        Console.WriteLine();
        for (int i = 0; i < jeZdePoklad.Length; i++)
        {
            Console.Write(jeZdePoklad[i]);
        }
    }

    public void kopat(int index)
    {
        if (jeZdePoklad[index])
        {
            Console.WriteLine("správně, je zde poklad");
            hraciDeska[index] = 'p';
        }
    }
}