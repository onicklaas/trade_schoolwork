using System.Data.Common;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using App;
bool running = true; // Skapar en bool för att styra loopen

List<Users> users = new List<Users>(); // Lista med alla konton
Users? active_user = null; // Skapar en variabel som kan innehålla en användare, börjar på null

while (running) // sålänge loopen är sann, gör detta 
{
    
    Console.WriteLine("----- Welcome to all the traders! -----"); // design
    Console.WriteLine("======================================="); // - || -
    Console.WriteLine("Short about our service.\n- Trade your items.\n- Store your items.\n- This is a platform where all trades are secure, transparent, and built on trust "); // -||-
    Console.WriteLine("======================================="); // -||-
    Console.WriteLine(); // Tom rad för en mer clean look
    Console.WriteLine("[1] Sign up "); // -||- val
    Console.WriteLine("[2] Log in to an already existing account "); // -||- val
    string input = Console.ReadLine(); // Skapar en variabel och läser in användarens svar
    
    {
        switch (input) 
        {
            case "1":

                try{Console.Clear();}catch{} // Clear, trycatch för att kunna debugga
                Console.WriteLine("---- Glad to see you here, welcome! ----"); // Design
                Console.WriteLine("========================================"); // -||-
                Console.Write("username: "); // val 
                string username1 = Console.ReadLine(); // skapar en variabel vid namn username1 och läser in input
                Console.Write("Password: "); // Val
                string password1 = Console.ReadLine(); //  -||- Läser in password
                users.Add(new Users(username1, password1)); // Lägger till vår användare i vår lista
                Console.WriteLine(""); // Design
                Console.WriteLine("Registration succesful. Let's get started!"); // -||-
                Console.WriteLine("=========================================="); // -||-
                Console.WriteLine("Press ENTER to get back to the menu, to continue to log in. "); // -||-
                Console.ReadLine(); // Väntar på att användaren trycker ENTER
                try{Console.Clear();}catch{} // Clear, trycatch för att kunna debugga
                break; // Avslutar case 1 

            case "2":
                if (active_user == null) // om ingen användare är inloggad just nu
                
                {
                    Console.Write("Type your username: "); // username
                    string username = Console.ReadLine(); // läser in username
                    Console.Write("Type your password: "); // lösenord
                    string password = Console.ReadLine(); // läser in lösenord

                    bool loginSucces = false; // Skapar en bool som sätts till falsk, om användare hittas i listan görs denna till true
                    foreach (Users u in users) // Går igenom varje användare i listan, tilldelar de till variabeln u
                    {
                        if (u.TryLogin(username, password)) // kollar om u matchar användarnamn och lösenord,
                        {
                            try{Console.Clear();}catch{}
                            active_user = u; // Sätter active_user till den användare som loggas in
                            loginSucces = true; // sätter min bool till true för att visa att inloggningen lyckades
                            break;
                        }
                    }
                    if (!loginSucces) // Om loginSucces är falsk och ingen användare hittas vid username eller password går vi in i nästa scope
                        {
                            Console.WriteLine("There is no account by that name, please try again."); // Felmeddelande till användare
                            Console.WriteLine("Press ENTER to get back to the menu"); // Återgå till huvudmenyn
                            Console.ReadLine(); // Läser in knapptryck(enter)
                            try{Console.Clear();}catch{} 
                        }
                    while (active_user != null) // Startar en loop som körs sålänge en användare lyckas logga in
                    {
                        try{Console.Clear();}catch{}
                        Console.WriteLine($"------ Welcome back {active_user.Name} ------"); // Användare active_user.Namn för att välkomna användaren
                        Console.WriteLine("============================");
                        Console.WriteLine("[1] Add an item or see your inventory "); // Lägg till eller se inventory
                        Console.WriteLine("[2] Browse a list of others items ");
                        Console.WriteLine("[3] See your trade requests ");
                        Console.WriteLine("[4] Log out ");
                        string val = Console.ReadLine(); // Läser in användarens val

                        switch (val) // Switch med val
                        {
                            case "1":
                                try{Console.Clear();}catch{}
                                Console.WriteLine("============================");
                                Console.WriteLine("What do you want to do?");
                                Console.WriteLine("1. Add a new item"); // Lägga till ett item
                                Console.WriteLine("2. See your current inventory"); // Kunna se vad man har lagt till
                                string input1 = Console.ReadLine();
                                try { Console.Clear(); } catch { }
                                if(int.TryParse(input1, out int choose)) 
                                {
                                    if (choose == 1) // Om svaret är 1 gå till detta scope
                                    {
                                        Console.WriteLine("What item do you wanna add?");
                                        Console.WriteLine("---------------------------");
                                        Console.Write("Type: ");
                                        string type = Console.ReadLine(); // Läser in typen och namnger den type för att göra det enklare för mig
                                        Console.Write("Description: ");
                                        string description = Console.ReadLine(); // läser in description, döper den till description för att göra det enklare för mig
                                        active_user.addItems(type, description); // Lägger till ett nytt item till den inloggande användarens persnoliga lista
                                        Console.WriteLine($"Your item {description} {type} has been added to your list! "); // Visar användaren vad den har lagt in 
                                        Console.ReadLine(); // För att komma vidare 
                                    }
                                    else if (choose == 2) // Om valet är 2 
                                    {
                                    if (active_user.items.Count == 0) // OM active_users items är 0 gå till detta scope
                                    {
                                        Console.WriteLine("Your inventory is empty. Add your item first!"); // Felmeddelande till användare
                                        Console.ReadLine(); // För att komma vidare
                                    }
                                    else // om användarens inventory inte är tomt, alltså om användaren har lagt till något item, gå till detta scope
                                    {
                                        Console.WriteLine("------ INVENTORY ------");
                                        foreach (Items i in active_user.items) // Går igenom användarens items lista 
                                        {
                                            i.ShowInfo(); // Hämtar ShowInfo från klassen "Item"
                                        }
                                        Console.ReadLine(); // Komma vidare 
                                    }
                                    }
                                    else // Skrivs något annat in än 1-2, kommer användaren hit
                                    {
                                        Console.WriteLine("Wrong input, try again."); // Felmeddelande
                                        Console.ReadLine();
                                    }
                                }    
                                    break; // Avslutar case 1
                            case "2": // Case 2 
                                    try{Console.Clear();}catch{} // -||-
                                    Console.WriteLine($"--------- Hello {active_user.Name} ---------"); // Hälsar användaren välkommen
                                    Console.WriteLine("===========================");
                                    Console.WriteLine();
                                    Console.WriteLine("Take a look at all the items \ncurrently up for trade!");
                                    Console.WriteLine("===========================");
                                    foreach (Users u in users) // Loopar igenom användarlistan, hämtar alla users och gör en variabel som heter u
                                    {
                                        u.AllShowInfo(); // Hämtar AllShowInfo från users klassen, för att visa vad alla användare har lagt till för items
                                    }
                                    Console.WriteLine("---- Would you like to trade anything from the list?----");
                                    Console.WriteLine();
                                    Console.WriteLine("[1] Yes");
                                    Console.WriteLine("[2] No");
                                    string tradeInput = Console.ReadLine();
                                    Console.Clear();
                                if (tradeInput == "1")
                                {
                                    foreach (Users u in users)
                                    {
                                        u.AllShowInfo();
                                    }
                                    Console.WriteLine("Type the name of the owner of the item");
                                    Console.ReadLine();

                                }
                                    

















                                    Console.WriteLine("Press ENTER to continue"); // För att forsätta
                                    Console.ReadLine(); // Inväntar knapptryck
                                break; // Avslutar case 2 
                            case "3":
                                break;
                            case "4": // Case 4
                                
                                {
                                    Console.WriteLine($"Goodbye {active_user.Name}"); // Skriver ut ett personligt goodbye meddelande
                                    Console.ReadLine();
                                    active_user = null; // Sätter vår användare till null, för att logga ut 
                                    break; // Hoppar ut ur loopen
                                }
                        }

                    }
                }
                break;
        }
    }

}