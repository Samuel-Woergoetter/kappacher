namespace ESportApp;

public class Teilnehmer
{
    protected string _name;
    protected int _age;

    public Teilnehmer(string name, int age)
    {
        _name = name;
        _age = age;
    }
    
    public string GetName()
    {
        return _name;
    }
}