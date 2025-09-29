using System.Drawing;
using System.Runtime.CompilerServices;

namespace App;

public class Inventory
{
    public string Type;
    public string Color;

    //List<Inventory> items = new List<Inventory>();

    public Inventory(string type, string color)
    {
        Type = type;
        Color = color;
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Your current inventory \nType: {Type} \nColor: {Color}");
    }
}