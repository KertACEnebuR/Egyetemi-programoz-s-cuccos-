using RecipeLab.Server.Dtos;
using RecipeLab.Server.Models;
using RecipeLab.Server.Repository;

namespace RecipeLab.Server.Logic;

// TODO 3. feladat: IRecipeLogic interfész és RecipeLogic osztály
//  - a RecipeLogic a konstruktorban IRecipeRepository-t kap (az interfészt, nem az osztályt!),
//  - CRUD: GetAll, Get, Create, Update, Delete, DTO-kkal,
//  - lekérdezések: GetByCategory, GetStatistics.

public class RecipeLogic : IRecipeLogic
{

    public IRecipeRepository repository;

    public RecipeLogic(IRecipeRepository repository)
    {
        this.repository = repository;
    }

    public List<RecipeDto> GetAll()
    {
        return repository.ReadAll()
            .OrderBy(x => x.Id)
            .Select(x => DtoConverter.ToDto(x))
            .ToList();
    }

    public RecipeDto? Get(int id)
    {
        return DtoConverter.ToDto(repository.Read(id));
    }

    public RecipeDto Create(RecipeInputDto input)
    {
        var recipe = new Recipe
        { CreatedAt = DateTime.Now };
        DtoConverter.ToEntity(input);
        repository.Create(recipe);
        return DtoConverter.ToDto(recipe);
    }
    public bool Update(int id, RecipeInputDto input)
    {
        var recipe = repository.Read(id);
        if (recipe == null)
        {
            return false;
        }
        var q = DtoConverter.ToEntity(input);

        recipe.Name = q.Name;
        recipe.Category = q.Category;
        recipe.Difficulty = q.Difficulty;
        recipe.Calories = q.Calories;
        recipe.IsVegetarian = q.IsVegetarian;
        recipe.PrepTimeMinutes = q.PrepTimeMinutes;
        repository.Update(recipe);

        return true;
    }

    public bool Delete(int id)
    {
        var recipe = repository.Read(id);
        if (recipe == null)
        {
            return false;
        }

        repository.Delete(id);
        return true;
    }



    public List<RecipeDto> GetByCategory(string category)
    {
        return repository.ReadAll()
            .Where(x => x.Category.ToLower() == category.ToLower())
            .OrderBy(e => e.PrepTimeMinutes)
            .ThenBy(e => e.Name)
            .Select(x => DtoConverter.ToDto(x))
            .ToList(); 
    }

    public List<CategoryStatDto> GetStatistics()
    {
        return repository.ReadAll()
            .AsEnumerable()
            .GroupBy(x => x.Category)
            .OrderBy(x => x.Key)
            .Select(e => new CategoryStatDto(          
                e.Key,
                e.Count(),
                Math.Round(e.Average(a => a.Calories), 1),
                e.Count(a => a.IsVegetarian)
            ))
            .ToList();

    }

}
