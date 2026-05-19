namespace Rittertunier;

public class Ritter : Person
{
    private static int _ritterId = 1;
    private int _id;
    private string _rufname;
    private Knappe? _knappe;
    private Waffe? _waffe;
    public Ritter(string name, string tel, string rufname) : base(name, tel)
    {
        _id = _ritterId++;
        _rufname = rufname;
    }

    public void AddKnappe(Knappe knappe)
    {
        _knappe = knappe;
    }
    
    public void AddWaffe(Waffe waffe)
    {
        _waffe = waffe;
    }
    
    public override string ToString()
    {
        string? output = "";
        // output = _name + " " + _tel;
        output += $"Ritter {_id}\t Name: {_name}\t Rufname: {_rufname}\t" + Environment.NewLine;
        if (_waffe != null)
        {
            output += $"\t\t{_waffe.ToString()}\t" + Environment.NewLine;
        }

        if (_knappe != null)
        {
            output += _knappe.ToString() + "\t" + Environment.NewLine;
        }
        
        return output;
    }

    public string GetWaffenArt()
    {
        if (_waffe != null)
        {
            if(_waffe is Lanze lanze)
            {
                return lanze.GetWaffenart();
            }
            if(_waffe is Schwert schwert)
            {
                return schwert.GetWaffenart();  
            }
            if (_waffe is Keule keule)
            {
                return keule.GetWaffenart();      
            }
        }
        return null;
    }
}