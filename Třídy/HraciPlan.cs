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
               
                
                break;
            case 2:
                pocetPokladu = 3;
                hraciDeska = new char[25];
               
                break;
            case 3:
                pocetPokladu = 5;
                hraciDeska = new char[50];
                
                break;
               
        }

        for (int i = 0; i < hraciDeska.Length; i++)
        {
            hraciDeska[i] = '.';
        }
        for (int i = 0; i < pocetPokladu; i++)
        {
            Random rand = new Random();
           int nahodne = rand.Next(0, hraciDeska.Length);
           hraciDeska[nahodne] = 'p';
        }
    }
}