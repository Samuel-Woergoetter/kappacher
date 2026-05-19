using System.Security.Cryptography;

namespace RaumschiffUebung;

public class StationManager
{
    private List<StationEntity> _entity = new List<StationEntity>();

    public void AddEntity(StationEntity entity)
    {
        _entity.Add(entity);
    }

    public string FindEntityById(string id)
    {
        foreach (var entity in _entity)
        {
            if (entity.GetId().ToLower() == id.ToLower())
            {
                return entity.DisplayStatus();
            }
        }
        
        return null;
    }

    public void ActivateEntity(string id)
    {
        foreach (var entity in _entity)
        {
            if (entity.GetId().ToLower() == id.ToLower())
            {
                entity.Activate();
            }
        }
    }

    public void DrainEnergyFromAll()
    {
        foreach (var entity in _entity)
        {
            entity.ConsumeEnergy(5);
            entity.DisplayStatus();
        }
    }
}