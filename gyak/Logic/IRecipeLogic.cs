using RecipeLab.Server.Dtos;

namespace RecipeLab.Server.Logic
{
    public interface IRecipeLogic
    {
        List<RecipeDto> GetAll(); // név szerint rendezve
        RecipeDto? Get(int id); // null, ha nincs ilyen
        RecipeDto Create(RecipeInputDto input); // a CreatedAt-et itt kell kitölteni
        bool Update(int id, RecipeInputDto input); // false, ha nincs ilyen
        bool Delete(int id); // false, ha nincs ilyen
        List<RecipeDto> GetByCategory(string category);
        List<CategoryStatDto> GetStatistics();
    }
}
