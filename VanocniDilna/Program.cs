namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<Darek> darky = new List<Darek>();
        string nazev = "";
        double cena = 0;
        
        do
        {
            nazev = Console.ReadLine();
            if (nazev != "")
            {
                cena = Double.Parse(Console.ReadLine());
                darky.Add(new Darek(nazev, cena));
            }
        } while (nazev != "");

        double CelkovaCena = 0;
        foreach (var d in darky)
        {
            Console.WriteLine("- " + d.Nazev);
            CelkovaCena += d.Cena;
        }
        
        
        Console.WriteLine("Počet dárků: " + darky.Count);
        Console.WriteLine("Cena dárků: " + CelkovaCena);

        Console.WriteLine("Jak vysoký bude stromeček?");
        VykresliVrtanyStromecek(Int32.Parse(Console.ReadLine()));
        static void VykresliVrtanyStromecek(int vyska)
        {
            for (int i = 0; i < vyska; i++)
            {
                for (int j = 0; j < vyska - i - 1; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 0; k < (2 * i + 1); k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            int sirkaKmene = vyska > 2 ? 3 : 1;
            int vyskaKmene = 2;

            for (int i = 0; i < vyskaKmene; i++)
            {
                for (int j = 0; j < vyska - (sirkaKmene / 2) - 1; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 0; k < sirkaKmene; k++)
                {
                    Console.Write("|");
                }
                Console.WriteLine();
            }
        }
        Console.ReadLine();
    }
}