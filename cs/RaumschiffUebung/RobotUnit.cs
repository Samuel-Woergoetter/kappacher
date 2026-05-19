namespace RaumschiffUebung;

public class RobotUnit : StationEntity
{
    private string _model;
    private int _taskAmountSize;

    public RobotUnit(string id, int energyLevel, bool isActive, string model , int taskAmountSize) : base(id, energyLevel, isActive)
    {
        _model = model;
        _taskAmountSize = taskAmountSize;
    }

    public override string DisplayStatus()
    {
        return $"{base.DisplayStatus()}, Model: {_model}, Taskamount: {_taskAmountSize}";
    }

    public string ExecuteTask()
    {
        if (_isActive)
        {
            ConsumeEnergy(5);
            return $"{_id} is performing a task!";
        }

        return "Unable to perform Task!";
    }
}