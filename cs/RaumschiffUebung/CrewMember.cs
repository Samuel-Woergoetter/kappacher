namespace RaumschiffUebung;

public class CrewMember : StationEntity
{
    private string _name;
    private string _role;
    private int _oxygenLevel;

    public CrewMember(string id, int energyLevel, bool isActive, string name, string role, int oxygenLevel) : base(id, energyLevel, isActive)
    {
        _name = name;
        _role = role;
        _oxygenLevel = oxygenLevel;
    }

    public override string DisplayStatus()
    {
        return $"{base.DisplayStatus()} Name: {_name}, Role: {_role}, Oxygenlevel {_oxygenLevel}";
    }

    public string PerformDuty()
    {
        if (_isActive)
        {
            ConsumeEnergy(5);
            _oxygenLevel -= 0;

            return "Performing Task!";
        }
        return "Unable to perform Task. ";
    }
}
