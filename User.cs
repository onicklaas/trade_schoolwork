using System.ComponentModel;

namespace App;

public class Users
{
    public string Name;
    string _password;
    public List<Items> items = new List<Items>(); // Lista över användarnas Items

    public Users(string name, string password)
    {
        Name = name;
        _password = password;
    }
    public bool TryLogin(string username, string password)
    {
        return username == Name && password == _password;
    }
    public void addItems(string type, string description)
    {
        Items newItem = new Items(type, description);
        items.Add(newItem);
    }
       public void AllShowInfo()
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"Items from user {Name}");
        Console.ResetColor();
        Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=");
        
        foreach (Items i in items)
        {
            Console.WriteLine($"Type: {i.Type} \nDescription: {i.Description} ");
            Console.WriteLine("-----------------------");
        }
    }
    
    

}