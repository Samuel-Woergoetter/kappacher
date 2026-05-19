namespace Rittertunier;

public class Knappe : Person
{
    private int _ausbildungsgrad;
    public Knappe(int ausbildungsgrad, string name, string tel):  base(name, tel)
    {
        _ausbildungsgrad = ausbildungsgrad;
    }

    public override string ToString()
    {
        return $"\t\tKnappe: {_name}\t Grad: {_ausbildungsgrad}";
    }
}