namespace ChefBook.Interfaces
{
    public interface ICookable
    {
        List<string> GetIngredients();
        List<string> GetSteps();
        void DisplayCookingInstructions();
    }
}

