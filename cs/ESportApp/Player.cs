namespace ESportApp;

public class Player : Teilnehmer
{
    private int _level;
    private string _team;

    public Player(string name, int age, int level, string team) : base(name, age)
    {
        _level = level;
        _team = team;
    }

    public override string ToString()
    {
        return $"Name: {_name}, Age: {_age}, Level: {_level}, Team: {_team}";
    }

    public string GetTeamname()
    {
        return _team;
    }
}