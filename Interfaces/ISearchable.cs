namespace ChefBook.Interfaces
{
    public interface ISearchable
    {
        bool MatchesKeyword(string keyword);
        bool HasIngredient(string ingredient);
    }
}

