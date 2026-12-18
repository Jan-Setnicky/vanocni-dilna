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

        foreach (var d in darky)
        {
            Console.WriteLine(d);
            Console.WriteLine("- " + d.Nazev);
        }

        Console.WriteLine("Počet dárků: " + darky.Count);
        Console.ReadLine();
    }
}