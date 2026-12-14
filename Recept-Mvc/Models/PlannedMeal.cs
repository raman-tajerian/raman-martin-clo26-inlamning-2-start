namespace Recept.Models;

/// <summary>
/// Ett recept som är inplanerat en viss dag i veckoplanen.
/// </summary>
public class PlannedMeal
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int RecipeId { get; set; }

    // Receptets namn och kategori slås upp via RecipeId 
    // så de bara finns på ett ställe och inte blir fel om receptet ändras
}
