using System.Text;
using RecipeLab.Client;      // a proxy (Proxy.cs) generálása után vedd ki a megjegyzésből

Console.OutputEncoding = Encoding.UTF8;

// A szerver címe: RecipeLab.Server/Properties/launchSettings.json, "http" profil
const string BaseUrl = "http://localhost:5190";



// TODO 7. feladat: a generált proxy (Proxy.cs) létrehozása:
var client = new RecipeClient(BaseUrl, new HttpClient());

// ===================================================================
// TODO 7.1 Az összes recept kiírása
// ===================================================================

Console.WriteLine("1.f\n");

var recipes = await client.GetAllAsync();
foreach (var recipe in recipes)
{
    Console.WriteLine($"{recipe.Id}, {recipe.Calories}, {recipe.Category}, {recipe.Difficulty}, {recipe.IsVegetarian}, {recipe.Name}, {recipe.PrepTimeMinutes} perc");
}


// ===================================================================
// TODO 7.2 Lekérdezések párhuzamosan, Taskokkal
//  - a négy kategória (Leves, Főétel, Desszert, Saláta) receptjei és a statisztika,
//  - minden kérést indíts el, és csak utána várj rájuk (Task.WhenAll),
//  - a kategóriákat a fenti sorrendben írd ki.
// ===================================================================

Console.WriteLine("\n2.f\n");

string[] categories = { "Leves", "Főétel", "Desszert", "Saláta" };

var recipeByCategory = categories.Select(s => client.GetByCategoryAsync(s)).ToArray();
var recipeStats = client.GetStatisticsAsync();

await Task.WhenAll(recipeByCategory);
var statistics = await recipeStats;

for (int i = 0; i < categories.Length; i++)
{
    var names = recipeByCategory[i].Result.Select(s => $"{s.Name} ({s.PrepTimeMinutes} p)");
    Console.WriteLine($"{categories[i]}: {string.Join(", ", names)}");
}

Console.WriteLine();
foreach (var s in statistics)
    Console.WriteLine($"   {s.Category,-9} {s.RecipeCount} recept, átlag {s.AverageCalories} kcal, {s.VegetarianCount} vegetáriánus");



// ===================================================================
// TODO 8. CRUD műveletek kipróbálása: Create, Get, Update, Get, Delete,
//         Get a törölt azonosítóra (ApiException), végül GetAll.
// ===================================================================

Console.WriteLine("\n3.f");

var created = await client.CreateAsync(new RecipeInputDto
{
    Name = "Teszt rantotta",
    Category = "Főétel",
    PrepTimeMinutes = 10,
    Difficulty = 1,
    Calories = 300,
    IsVegetarian = true
});
Console.WriteLine($"Letrehozva: {created.Id}. {created.Name}");

var read = await client.GetAsync(created.Id);
Console.WriteLine($"Visszaolvasva: {created.Id}. {created.Name}");

await client.UpdateAsync(created.Id, new RecipeInputDto
{
    Name = "Teszt rantotta sajtal",
    Category = "Főétel",
    PrepTimeMinutes = 10,
    Difficulty = 1,
    Calories = 420,
    IsVegetarian = true
});

Console.WriteLine($"Modositva: {created.Id}. {created.Name}");

await client.DeleteAsync(created.Id);

Console.WriteLine($"Torolve: {created.Id}");

try
{
    await client.GetAsync(created.Id);
}
catch (ApiException ex)
{
    Console.WriteLine($"Lekeres torles utan: {ex.StatusCode}");
}

var ReadAll = await client.GetAllAsync();

Console.WriteLine($"Receptek száma: {recipes.Count} az elején, {ReadAll.Count} a végén");

;