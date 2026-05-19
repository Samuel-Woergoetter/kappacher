namespace Rittertunier;

public class Schwert : Waffe
{
    private string _art = "S";

    public Schwert(string bezeichnung) : base(bezeichnung)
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