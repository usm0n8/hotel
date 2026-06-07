namespace Application.DTOs.Category;

public class CreateCategoryResponceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
