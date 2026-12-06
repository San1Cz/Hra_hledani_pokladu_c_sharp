namespace Třídy;

public class HraciPlan
{
    public int pocetPokladu;
    private char[] hraciDeska;
    private int obtiznost;
    private bool[] jeZdePoklad;
    public int pokusy;

    public HraciPlan( int obtiznost)
    { 
        this.obtiznost = obtiznost;
        switch (obtiznost)
        {
            
            
            case 1:
                pocetPokladu = 1;
                hraciDeska = new char[10];
                jeZdePoklad = new bool[hraciDeska.Length];
                pokusy = 3;
               
                
                break;
            case 2:
                pocetPokladu = 3;
                hraciDeska = new char[15];
                jeZdePoklad = new bool[hraciDeska.Length];
                pokusy = 5;
                break;
            case 3:
                pocetPokladu = 5;
                hraciDeska = new char[50];
                jeZdePoklad = new bool[hraciDeska.Length];
                pokusy = 10;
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

    public void VypisPlan()
    {
        for (int i = 0; i < hraciDeska.Length; i++)
        {
            Console.Write(hraciDeska[i]);
            
        }

        Console.WriteLine();
    }
    public void VypisPlanDebug()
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

        Console.WriteLine();
    }

    public bool KopatPoklad(int index)
    {
        if (hraciDeska[index - 1] != '.')
        {
            Console.WriteLine("Na tomto místě už jsi kopal!");
            return false;
        }
        if (jeZdePoklad[index-1])
        {
            Console.WriteLine("správně, je zde poklad");
            hraciDeska[index-1] = 'X';
            jeZdePoklad[index-1] = false;
            return true;
        }
        else
        {
            Console.WriteLine("Poklad zde není");
            hraciDeska[index - 1] = '*';
            return false;
        }
        
    }
    
}