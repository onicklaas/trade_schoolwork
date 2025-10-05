using System.ComponentModel;

namespace App;

public class Users
{
    public string Name; // Användarens namn
    string _password; // Användarens lösenord (privat)
    public List<Items> items = new List<Items>(); // Lista över användarnas Items

    public Users(string name, string password) // Konstruktor
    {
        Name = name; // Sätter användarens namn
        _password = password; // Sätter användaerns lösenord
    }
    public bool TryLogin(string username, string password) // Metod för att kontrollera inloggning
    {
        return username == Name && password == _password; // Retunerar true om både nman och lösenord matchar
    }
    public void addItems(string type, string description) // Metod för att lägga till ett item
    {
        Items newItem = new Items(type, description); // Skapar ett nytt item med typ och beskrivning
        items.Add(newItem); // Lägger till item i användarens lista 
    }
       public void AllShowInfo() // Metod för att visa alla items som tillhör användaren
    {
        Console.ForegroundColor = ConsoleColor.DarkRed; // Ändrar färg
        Console.WriteLine($"Items from user {Name}"); // Visar items från .... 
        Console.ResetColor();
        Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=");
        
        foreach (Items i in items) // Loopar igenom alla items i listan items
        {
            Console.WriteLine($"Type: {i.Type} \nDescription: {i.Description} "); // Visar typ och beskrivning
            Console.WriteLine("-----------------------");
        }
    }
    
    

}