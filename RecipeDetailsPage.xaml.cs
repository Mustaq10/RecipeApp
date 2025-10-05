namespace RecipeApp;

public partial class RecipeDetailsPage : ContentPage
{
    public RecipeDetailsPage(Recipe item)
    {
        InitializeComponent();
        RecipeImage.Source = item.Image;
        RecipeName.Text = item.Name;
        RecipeCategory.Text = item.Category;
        RecipePrepTime.Text = "Prep Time: " + item.PrepTime;
        RecipeIngredients.Text = item.Ingredients;
        RecipeInstructions.Text = item.Instructions;
        RecipeDescription.Text = item.Description;
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
