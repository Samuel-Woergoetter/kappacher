namespace ESportApp;

public class Moderatoren : Teilnehmer
{
    private int _experience;
    private string _accountability;
    
    public Moderatoren(string name, int age, int experience, string accountability) : base(name, age)
    {
        _experience = experience;
        _accountability = accountability;
    }

    public override string ToString()
    {
        return $"Name: {_name}, Age: {_age},  Experience: {_experience}, Accountability: {_accountability}";
    }
}