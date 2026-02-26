namespace Domain.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public decimal Price { get; set; }
    public int DurationWeeks { get; set; }

}
