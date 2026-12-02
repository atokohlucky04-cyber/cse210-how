
public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, string points) : base(name, description, points) {}

    public override void RecordEvent(ref int totalScore)
    {
        totalScore += int.Parse(GetPoints());
    }

    public override bool IsComplete() => false; // Eternal goals are never complete

    public override string GetDetailsString()
    {
        return $"[ ] {GetShortName()} ({GetDescription()})";
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{GetShortName()},{GetDescription()},{GetPoints()}";
    }
}
