namespace Třídy;

class Program
{
    static void Main(string[] args)
    {
        HraciPlan plan = new HraciPlan(2);
        int pocetNalezenychPokladu = 0;
            while (pocetNalezenychPokladu != plan.pocetPokladu && plan.pokusy !=0)
            {
                plan.VypisPlan();
                Console.WriteLine();
                Console.WriteLine("Napiš, kde si myslíš, že je poklad");
                int index = int.Parse(Console.ReadLine());
                
                if (plan.KopatPoklad(index))
                {
                    pocetNalezenychPokladu++;
                }
                else
                {
                    plan.pokusy--; 
                    Console.WriteLine("Zbývající pokusy " + plan.pokusy);
                }
                
               
            }

            if (plan.pokusy > 0 && pocetNalezenychPokladu == plan.pocetPokladu)
            {
                Console.WriteLine("Vyhráli jste!");
            }
            else
            {
                Console.WriteLine("Prohráli jste");
            }
            
        
        
    }
    
}


