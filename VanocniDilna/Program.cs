namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> darky = new List<string>();
        string darek = "";
        
        do
        {
            darek = Console.ReadLine();
            darky.Add(darek);
        } while (darek != "");

        foreach (var d in darky)
        {
            Console.WriteLine(d);
        }

        Console.WriteLine("Počet dárků: " + darky.Count);
        Console.ReadLine();
    }
}