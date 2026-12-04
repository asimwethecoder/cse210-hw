public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    protected Goal(string name, string description, int points)
    {
        // '|' is the save-file separator, so keep it out of user text.
        _name = name.Replace("|", "/");
        _description = description.Replace("|", "/");
        _points = points;
    }

    public string GetName() { return _name; }
    public string GetDescription() { return _description; }
    protected int GetPoints() { return _points; }

    // Records one event and returns the points earned (may be negative).
    public abstract int RecordEvent();
    public abstract bool IsComplete();
    // Serialized form used by the save file.
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string box = IsComplete() ? "[X]" : "[ ]";
        return $"{box} {_name} ({_description})";
    }

    protected string BaseFields()
    {
        return $"{_name}|{_description}|{_points}";
    }
}
