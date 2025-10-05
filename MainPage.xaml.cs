namespace RecipeApp;

public partial class MainPage : ContentPage
{
    public List<RecipeGroup> RecipeGroups = new();

    public MainPage()
    {
        InitializeComponent();

        // Group 1 - Breakfast
        RecipeGroups.Add(new RecipeGroup("Breakfast", new List<Recipe>
        {
            new Recipe {
                Name="Classic Pancakes",
                Image="classicpancakes.png",
                Category="Breakfast",
                PrepTime="25 minutes",
                Ingredients="Flour, Eggs, Milk, Sugar, Baking Powder",
                Instructions="Mix ingredients, cook on skillet until golden brown.",
                Description="Fluffy and soft pancakes perfect for breakfast."
            },
            new Recipe {
                Name="Avocado Toast",
                Image="avocadotoast.png",
                Category="Breakfast",
                PrepTime="10 minutes",
                Ingredients="Bread, Avocado, Lemon, Salt, Pepper",
                Instructions="Toast bread, smash avocado with lemon, spread on toast.",
                Description="A healthy and quick breakfast option."
            }
        }));

        // Group 2 - Lunch/Dinner
        RecipeGroups.Add(new RecipeGroup("Lunch & Dinner", new List<Recipe>
        {
            new Recipe {
                Name="Margherita Pizza",
                Image="margheritapizza.png",
                Category="Italian",
                PrepTime="30 minutes",
                Ingredients="Pizza dough, Tomato sauce, Mozzarella, Basil",
                Instructions="Spread sauce, add cheese, bake until crispy.",
                Description="Classic Italian pizza with fresh basil."
            },
            new Recipe {
                Name="Mediterranean Salad",
                Image="mediterraneansalad.png",
                Category="Salad",
                PrepTime="15 minutes",
                Ingredients="Cucumber, Tomato, Onion, Olives, Feta",
                Instructions="Chop vegetables, mix with olives and feta cheese.",
                Description="A refreshing and colorful Mediterranean dish."
            }
        }));

        // Group 3 - Dessert
        RecipeGroups.Add(new RecipeGroup("Dessert", new List<Recipe>
        {
            new Recipe {
                Name="Chocolate Brownies",
                Image="chocolatebrownies.png",
                Category="Dessert",
                PrepTime="35 minutes",
                Ingredients="Cocoa powder, Sugar, Butter, Eggs, Flour",
                Instructions="Mix ingredients, bake until set, let cool.",
                Description="Rich and fudgy chocolate brownies."
            }
        }));

        RecipesCollection.ItemsSource = RecipeGroups;
    }

    private void RecipesCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Recipe;
        if (selectedItem == null) return;
        Navigation.PushAsync(new RecipeDetailsPage(selectedItem));
        ((CollectionView)sender).SelectedItem = null;
    }
}
