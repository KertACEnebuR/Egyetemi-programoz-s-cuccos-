using RecipeLab.Server.Models;

namespace RecipeLab.Server.Repository
{
    public interface IRecipeRepository
    {
        IQueryable<Recipe> ReadAll();
        Recipe? Read(int id); // null, ha nincs ilyen
        void Create(Recipe recipe);
        void Update(Recipe recipe);
        void Delete(int id);
    }
}