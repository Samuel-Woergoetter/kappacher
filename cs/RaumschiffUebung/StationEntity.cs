namespace RaumschiffUebung;

public class StationEntity
{
    protected string _id;
    protected int _energyLevel;
    protected bool _isActive;

    public StationEntity(string id, int energyLevel, bool isActive)
    {
        _id = id;
        _energyLevel = energyLevel;
        _isActive = isActive;
    }

    public virtual string DisplayStatus()
    {
        return $"Id: {_id}, Energy: {_energyLevel}, Active: {_isActive}";
    }
    
    public void Activate()
    {
        _isActive = true;
    }

    public string GetId()
    {
        return _id;
    }

    public void ConsumeEnergy(int energyAmount)
    {
        if (_energyLevel <= energyAmount)
        {
            _energyLevel = 0;
            _isActive = false;
            // return "No energy left. Entity is now inactive!";
        }
        else
        {
            _energyLevel -= energyAmount;
        }
    }
}