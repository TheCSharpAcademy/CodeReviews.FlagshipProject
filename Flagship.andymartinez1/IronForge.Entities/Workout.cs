namespace IronForge.Entities;

public class Workout
{
    public int WorkoutId { get; set; }

    public string WorkoutName { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public DateOnly? ScheduleDate { get; set; }

    public bool IsCompleted { get; set; }

    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } =
        new List<WorkoutExercise>();
}
