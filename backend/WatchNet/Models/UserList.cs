namespace WatchNet.Models;

public class UserList
{
    // userListId? - identyfikacja listy
    // ownerId - relacja z uzytkownikiem
    public string Name { get; set; } = string.Empty; //domyślnie nazwa "Nowa Lista" lub "New List" + licznik per użytkownik - gdy mamy 2 nowe to druga to np. "New List #2"
    public string? Description { get; set; }
    public string ColorHex { get; set; } = string.Empty; //domyślnie ustalony kolor fioletowy z motywu przewodniego

    // public Dictionary<string, string> Movies { get; set;} = [];
    // public Dictionary<string, string> Shows { get; set;} = [];

    public DateTime CreationTime { get; init; } = DateTime.UtcNow;



}
