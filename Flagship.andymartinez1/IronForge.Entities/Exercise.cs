namespace IronForge.Entities;

public class Exercise
{
    public int ExerciseId { get; set; }

    public string? ExerciseName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int MuscleGroupId { get; set; }

    public MuscleGroup? MuscleGroup { get; set; }

    public string? Equipment { get; set; } = string.Empty;

    public bool IsFromApi { get; set; }

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } =
        new List<WorkoutExercise>();
}
