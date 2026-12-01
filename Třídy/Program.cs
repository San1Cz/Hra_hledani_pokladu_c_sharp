namespace Třídy;

class Program
{
    static void Main(string[] args)
    {
        HraciPlan plan = new HraciPlan(2);
        int pocetNalezenychPokladu = 0;
        int score = 0;
            while (pocetNalezenychPokladu != plan.pocetPokladu && plan.pokusy !=0)
            {
                plan.VypisPlanDebug();
                Console.WriteLine();
                Console.WriteLine("Napiš, kde si myslíš, že je poklad");
                int index = int.Parse(Console.ReadLine());
                
                if (plan.KopatPoklad(index))
                {
                    pocetNalezenychPokladu++;
                    score+=10;
                }
               
                plan.pokusy--;
                Console.WriteLine("Zbývající pokusy " + plan.pokusy);
                
               
            }

            if (plan.pokusy > 0 && pocetNalezenychPokladu == plan.pocetPokladu)
            {
                score += plan.pokusy;
                Console.WriteLine("Vyhráli jste!" + "\nSkóre: " + score);
            }
            else
            {
                Console.WriteLine("Prohráli jste" + "\nSkóre: " +score);
            }
            
        
        
    }
    
}


