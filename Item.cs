using System.ComponentModel.Design;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace App;

public class Items
{
    public string Type;
    public string Description;


    public Items(string type, string description)
    {
        Type = type;
        Description = description;
    }
    public void ShowInfo()
    {
                Console.WriteLine($"Type: {Type} \nDescription: {Description} ");
                Console.WriteLine("-----------------------");
    }
    
 
}