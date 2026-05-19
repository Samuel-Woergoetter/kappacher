namespace Rittertunier;

public class Lanze : Waffe
{
    private string _art = "L";
    public Lanze(string bezeichnung) : base(bezeichnung){}
    
    public override string ToString()
    {
        return $"Waffe: {_bezeichnung}, Art: {_art}";
    }
    
    public string GetWaffenart()
    {
        return _art;
    }
}