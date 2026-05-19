namespace Rittertunier;

public class Person
{
    private Person _next;
    
    protected string _name;
    protected string _tel;
    public Person(string name, string tel)
    {
        _name = name;
        _tel = tel;
    } 
    
    public Person Next // Set und Get als eines
    {
        get { return _next; }
        set { _next = value; }
    }

    public string getName()
    {
        return _name;
    }
}