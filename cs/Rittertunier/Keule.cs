namespace Rittertunier;

public class Keule : Waffe
{
    private string _art = "K";

    public Keule(string bezeichnung) : base(bezeichnung)
    {
    }

    public override string ToString()
    {
        return $"Waffe: {_bezeichnung}, Art: {_art}";
    }
        
    public string GetWaffenart()
    {
        return _art;
    }
}