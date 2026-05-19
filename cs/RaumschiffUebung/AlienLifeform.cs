namespace RaumschiffUebung;

public class AlienLifeform : StationEntity
{
    private string _species;
    private int _threatLevel;
    private bool _isContained;

    public AlienLifeform(string id, int energyLevel, bool isActive, string species, int threatLevel, bool isContained) : base(id, energyLevel, isActive)
    {
        _species = species;
        _threatLevel = threatLevel;
        _isContained = isContained;
    }

    public override string DisplayStatus()
    {
        return $"{base.DisplayStatus()}, Species: {_species}, Threat: {_threatLevel}, Contained {_isContained}";
    }

    public string AttemptEscape()
    {
        if (_isActive && _isContained)
        {
            Random rand = new Random();

            if (rand.Next(1, 100) <= 100)
            {
                return "Atemt sucessful";
            }
            else
            {
                return "Atemmpt unsucessful";
            }
        }
        return null;
    }
}
