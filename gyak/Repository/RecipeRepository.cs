using RecipeLab.Server.Data;
using RecipeLab.Server.Models;

namespace RecipeLab.Server.Repository;

// TODO 2. feladat: IRecipeRepository interfész és RecipeRepository osztály
//  - a RecipeRepository a konstruktorban kapja meg a RecipeDbContext-et (a DI konténer adja),
//  - metódusok: ReadAll, Read, Create, Update, Delete (a feladatleírás szerinti fejlécekkel),
//  - üzleti logika (szűrés, rendezés, DTO) NE legyen benne.


public class RecipeRepository : IRecipeRepository
{
    public readonly RecipeDbContext context;

    public RecipeRepository(RecipeDbContext context)
    {
        this.context = context;
    }

    public IQueryable<Recipe> ReadAll()
    {
        return context.Recipes;
    }

    public Recipe? Read(int id)
    {
        return context.Recipes.FirstOrDefault(x => x.Id == id);
    }

    public void Create(Recipe recipe)
    {
        context.Recipes.Add(recipe);
        context.SaveChanges();
    }

    public void Update(Recipe recipe)
    {
        context.Recipes.Update(recipe);
        context.SaveChanges();
    }
    public void Delete(int id)
    {
        var q = context.Recipes.First(x => x.Id == id);
        context.Recipes.Remove(q);
        context.SaveChanges();
    }

}
