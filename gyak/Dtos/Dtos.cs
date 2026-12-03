using RecipeLab.Server.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipeLab.Server.Dtos;

// TODO 1. feladat: a DTO-k (RecipeDto, RecipeInputDto, CategoryStatDto) és az átalakítás
// (Recipe -> RecipeDto, RecipeInputDto -> Recipe). Fájlonként vagy itt egyben, ahogy kényelmes.

public class RecipeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int PrepTimeMinutes { get; set; }
    public int Difficulty { get; set; }
    public int Calories { get; set; }
    public bool IsVegetarian { get; set; }
}

public class RecipeInputDto
{
    [Required]
    public string Name { get; set; } = "";
    [Required]
    public string Category { get; set; } = "";
    [Range(1, 600)]
    public int PrepTimeMinutes { get; set; }
    [Range(1, 3)]
    public int Difficulty { get; set; }
    [Range(0, 5000)]
    public int Calories { get; set; }
    public bool IsVegetarian { get; set; }
}

public record CategoryStatDto
(
     string Category,
     int RecipeCount,
     double AverageCalories,
     int VegetarianCount
);

public static class DtoConverter { 
  public static RecipeDto ToDto(Recipe recipe)
    {
        RecipeDto dto = new RecipeDto();
        dto.Id = recipe.Id;
        dto.Name = recipe.Name;
        dto.Category = recipe.Category;
        dto.Difficulty = recipe.Difficulty;
        dto.Calories = recipe.Calories;
        dto.IsVegetarian = recipe.IsVegetarian;
        dto.PrepTimeMinutes = recipe.PrepTimeMinutes;
        return dto;
    }
    public static Recipe ToEntity(RecipeInputDto dto)
    {
        Recipe entity = new Recipe();
        entity.Name = dto.Name;
        entity.Category = dto.Category;
        entity.Difficulty = dto.Difficulty;
        entity.Calories = dto.Calories;
        entity.IsVegetarian= dto.IsVegetarian;
        entity.PrepTimeMinutes= dto.PrepTimeMinutes;
        return entity;
    }
}