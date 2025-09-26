using System.Linq.Expressions;
using App;
bool running = true;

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

    List<Users> users = new List<Users>();
    Users? active_user = null;


    {
        switch (input)
        {
            case "1":

                Console.Clear();
                Console.WriteLine("---- Glad to see you here, welcome! ----");
                Console.WriteLine("========================================");
                Console.Write("username: ");
                string username = Console.ReadLine();
                Console.Write("Password: ");
                string password = Console.ReadLine();
                users.Add(new Users(username, password));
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
                    string username1 = Console.ReadLine();
                    Console.Write("Type your password: ");
                    string password1 = Console.ReadLine();
                    foreach (Users u in users)
                    {
                        if (u.TryLogin(username1, password1))
                        {
                            active_user = u;
                            break;
                        }
                    }
                }
                break;
        }
    }

}