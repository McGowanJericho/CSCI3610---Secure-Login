using System.Runtime.CompilerServices;
using System.Text;

namespace CSCI_3610_Secure_Login
{
    internal class Program
    {
        //Changed into a readonly dictionary from string so the data cannot be changed through a console workaround (as far as I know)
        //If I knew how to hash in C#, I would.
        private static readonly Dictionary<string, string> DictionaryOfUsers = new Dictionary<string, string>
        {
            {"Admin", "password" }
        };
        static void Main(string[] args)
        {
            //Summary: 

            const int maxLoginAttempts = 5;
            int loginAttempts = 0;
            bool loginSuccess = false;

            Console.WriteLine("Hello! Welcome to my Secure Login Program.");

            //Do while login is not true and loginattempts is less than max.
            while (loginSuccess == false && loginAttempts < maxLoginAttempts)
            {
                Console.WriteLine("Please input your login credentials below:");
                Console.Write("Username: ");
                string userLogin = Console.ReadLine();

                Console.Write("Password: ");
                string userPassword = GetPassword(); //Calls the GetPassword method which masks the password while obtaining user input

                //if the dictionary has the userLogin and password, the user has entered the program successfully.
                if (DictionaryOfUsers.ContainsKey(userLogin) && DictionaryOfUsers[userLogin] == (userPassword))
                {
                    Console.WriteLine("Success! You have entered the program correctly.");
                    Console.WriteLine("you are successfully logged into the system - Jake Gillenwater");
                    loginSuccess = true; //Exits loop if true.
                }
                else
                {
                    loginAttempts++;
                    Console.WriteLine($"\nInvalid username or password. You have {maxLoginAttempts - loginAttempts} attempts remaining.");
                    
                }
            }


            if (loginSuccess == false)
            {
                Console.WriteLine("\nYou have no more attempts left. The program will now exit.");
            }


            Console.WriteLine("Program either failed or success. Press any key to close.");
            Console.ReadKey();
        }
        public static string GetPassword() //An attempt at password masking for security in typing the password.
        {
            System.Text.StringBuilder password = new StringBuilder(); //Create a stringbuilder class. 
            ConsoleKeyInfo pressedKey;
            //do while to read the key.
            do
            {
                pressedKey = Console.ReadKey(true);

                //If user places a baskspace, remove asterisk and password character.
                //If user backspaces when 0 characters are in the string, do not allow it.
                if (pressedKey.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b"); //This gets rid of the asterisks if deleted.
                    //Struggled to figure out the \b \b would remove the asterisk.
                }
                //Handles all keys that aren't control characters. (found from old program)
                else if (!char.IsControl(pressedKey.KeyChar))
                {
                    password.Append(pressedKey.KeyChar);
                    Console.Write("*");
                }
            }
            //Stops program when enter key is placed into console while readkey is active..
            while (pressedKey.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password.ToString(); //Return the password to call.
        }
    }
}
