// A "bad habit" goal: recording a slip costs the user points.
public class NegativeGoal : Goal
{
    private int _slips;

    public NegativeGoal(string name, string description, int penalty, int slips = 0)
        : base(name, description, penalty)
    {
        _slips = slips;
    }

    public override int RecordEvent()
    {
        _slips++;
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- Slips: {_slips}, -{GetPoints()} each";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{BaseFields()}|{_slips}";
    }
}
