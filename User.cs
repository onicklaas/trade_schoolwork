using System.ComponentModel;

namespace App;

class Users
{
    public string Name;
    string _password;
    public List<Inventory> Items = new List<Inventory>();

    public Users(string name, string password)
    {
        Name = name;
        _password = password;
    }
    public bool TryLogin(string username, string password)
    {
        return username == Name && password == _password;
    }
    public void addItems(string type, string color)
    {
        Inventory newItem = new Inventory(type, color);
        Items.Add(newItem);
    }

}