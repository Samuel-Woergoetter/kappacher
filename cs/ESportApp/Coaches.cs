namespace ESportApp;

public class Coaches : Teilnehmer
{
    private string _specialty;
    private string _teamname;
    public Coaches(string name, int age, string specialty, string teamname) : base(name, age)
    {
        _specialty = specialty;
        _teamname = teamname;
    }

    public override string ToString()
    {
        return $"Name: {_name}, Age: {_age}, Speciality: {_specialty}, Tean: {_teamname}";
    }

    public string GetTeamname()
    {
        return _teamname;
    }
}