using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecipeLab.Server.Dtos;
using RecipeLab.Server.Logic;

namespace RecipeLab.Server.Controllers
// TODO 5. feladat: RecipeController
//  - [ApiController], [Route("api/[controller]")]
//  - a konstruktorban IRecipeLogic-ot kap (a DI konténer adja), DbContextet és repositoryt NEM,
//  - végpontok: GetAll, Get, Create, Update, Delete, GetByCategory, GetStatistics,
//  - a metódusnevek pontosan ezek legyenek, mert ezekből lesznek a kliens metódusai.
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeController : ControllerBase
    {
        public readonly IRecipeLogic logic;
        public RecipeController(IRecipeLogic logicin)
        {
            logic = logicin;
        }

        [HttpGet]
        public List<RecipeDto> GetAll()
        {
            return logic.GetAll();
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(RecipeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RecipeDto> Get(int id)
        {
            var recipe = logic.Get(id);
            if (recipe == null)
            {
                return NotFound();
            }
            return recipe;
        }

        [HttpPost]
        [ProducesResponseType(typeof(RecipeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RecipeDto> Create(RecipeInputDto dto)
        {
            var recipe = logic.Create(dto);
            return CreatedAtAction(nameof(Get), new {id = recipe.Id}, recipe);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, RecipeInputDto input)
        {
            return logic.Update(id, input) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            return logic.Delete(id) ? NoContent() : NotFound();
        }

        [HttpGet("category/{category}")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public List<RecipeDto> GetByCategory(string category)
        {
            return logic.GetByCategory(category);
        }

        [HttpGet("statistics")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public List<CategoryStatDto> GetStatistics()
        {
            return logic.GetStatistics();
        }
    }
}
