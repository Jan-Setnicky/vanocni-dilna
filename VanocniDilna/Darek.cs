namespace VanocniDilna;

public class Darek
{
    private string _nazev;
    private double _cena;

    public string Nazev
    {
        get => _nazev;
        set => _nazev = value ?? throw new ArgumentNullException(nameof(value));
    }

    public double Cena
    {
        get => _cena;
        set => _cena = value;
    }

    public Darek(string nazev, double cena)
    {
        _nazev = nazev;
        _cena = cena;
    }
    
    
}