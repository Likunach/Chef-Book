namespace ChefBook.Interfaces
{
    public interface IFileSerializable
    {
        string Serialize();
        void Deserialize(string data);
    }
}

