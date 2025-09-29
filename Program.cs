using System.Data.Common;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using App;
bool running = true;

List<Users> users = new List<Users>(); // Lista med alla konton
Users? active_user = null;

while (running)
{
    
    Console.WriteLine("----- Welcome to all the traders! -----");
    Console.WriteLine("=======================================");
    Console.WriteLine("Short about our service.\n- Trade your items.\n- Store your items.\n- This is a platform where all trades are secure, transparent, and built on trust ");
    Console.WriteLine("=======================================");
    Console.WriteLine();
    Console.WriteLine("[1] Sign up ");
    Console.WriteLine("[2] Log in to an already existing account ");
    string input = Console.ReadLine();


    {
        switch (input)
        {
            case "1":

                Console.Clear();
                Console.WriteLine("---- Glad to see you here, welcome! ----");
                Console.WriteLine("========================================");
                Console.Write("username: ");
                string username1 = Console.ReadLine(); // Läser in username 
                Console.Write("Password: ");
                string password1 = Console.ReadLine(); // Läser in password
                users.Add(new Users(username1, password1)); // Lägger till vår användare i vår lista
                Console.WriteLine("");
                Console.WriteLine("Registration succesful. Let's get started!");
                Console.WriteLine("==========================================");
                Console.WriteLine("Press ENTER to get back to the menu, to continue to log in. ");
                Console.ReadLine();
                Console.Clear();
                break;

            case "2":
                if (active_user == null)
                
                {
                    Console.Write("Type your username: ");
                    string username = Console.ReadLine();
                    Console.Write("Type your password: ");
                    string password = Console.ReadLine();

                    bool loginSucces = false;
                    foreach (Users u in users)
                    {
                        if (u.TryLogin(username, password))
                        {
                            Console.Clear();
                            active_user = u;
                            loginSucces = true;
                            break;
                        }
                    }
                    if (!loginSucces)
                        {
                            Console.WriteLine("There is no account by that name, please try again.");
                            Console.WriteLine("Press ENTER to get back to the menu");
                            Console.ReadLine();
                            Console.Clear();
                        }
                    while (active_user != null)
                    {
                        Console.Clear();
                        Console.WriteLine($"------ Welcome back {active_user.Name} ------");
                        Console.WriteLine("============================");
                        Console.WriteLine("[1] Add your item ");
                        Console.WriteLine("[2] See your current items ");
                        Console.WriteLine("[3] See your trade requests ");
                        Console.WriteLine("[4] Log out ");
                        string val = Console.ReadLine();

                        switch (val)
                        {
                            case "1":
                                Console.WriteLine("What item do you wanna add?");
                                Console.WriteLine("----------------------------");
                                Console.Write("Type: ");
                                string type = Console.ReadLine();
                                Console.Write("Color: ");
                                string color = Console.ReadLine();
                                active_user.addItems(type, color);
                                //items.Add(new Users(type, color));
                                Console.WriteLine($"Your item {color} {type} has been added to your list. ");
                                Console.ReadLine();

                                break;
                            case "2":

                                {
                                    if (active_user.Items.Count == 0)
                                    {
                                        Console.WriteLine("Your inventory is empty. Add your item!");
                                        Console.ReadKey();
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("----- INVENTORY -----");
                                        foreach (Inventory i in active_user.Items)
                                        {
                                            i.ShowInfo();
                                        }
                                        Console.ReadKey();
                                    }
                                }
                                break;
                            case "3":
                                break;
                            case "4":
                                if (running == true)
                                {
                                    running = false;
                                    Console.WriteLine($"Goodbye {active_user.Name}");
                                    Console.ReadLine();
                                  
                                }
                                break;
                        }

                    }
                }
                break;
        }
    }

}