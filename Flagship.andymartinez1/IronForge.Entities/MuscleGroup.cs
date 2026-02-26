namespace IronForge.Entities;

public class MuscleGroup
{
    public int MuscleGroupId { get; set; }

    public string? GroupName { get; set; } = string.Empty;

    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
}
