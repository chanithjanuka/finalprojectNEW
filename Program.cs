namespace finalprojectNEW
{
    internal class Program
    {
        //List for UserLog in
        static List<UserLogin> users = new List<UserLogin>();
        static void Main(string[] args)
        {
            Console.WriteLine("======================================");
            Console.WriteLine("   WELCOME TO WELLINGTON CENTRAL LIBRARY   ");
            Console.WriteLine("======================================");

            Console.WriteLine("Welcome to the Library Management System!");
            Console.WriteLine();

            Console.WriteLine("Select Login Type:");
            Console.WriteLine("1. User Login");
            Console.WriteLine("2. Admin Login");
            Console.WriteLine("3. Register a Member");
            Console.Write("Enter your choice: ");

            int mainChoice = Convert.ToInt32(Console.ReadLine());

            switch (mainChoice)
            {
                // USER LOGIN
                case 1:
                    UserLoginMenu();
                    break;
                // ADMIN LOGIN
                case 2:
                    AdminLoginMenu();
                    break;

                    case 3:
                    RegisterMember();
                    break;
               
                default:
                    Console.WriteLine("\nPlease select a valid choice!");
                    break;

            }//end of Main Switch

            Console.WriteLine("\nThank You for Using the Library Management System!");

        }//end of Main 



        // Different methods


        static void UserLoginMenu()
        {

                Console.WriteLine("\n===== USER LOGIN =====");


            //Create a class Application for User

            Console.WriteLine("\n--- Enter User Details ---");
            Console.WriteLine("Enter the First Name: ");
            string fstname = Console.ReadLine();
            Console.WriteLine("Enter the Last Name: ");
            string lstname = Console.ReadLine();
            Console.WriteLine("Enter the Member ID: ");
            string memberid = Console.ReadLine();

            //Create a constructor and call the objects 
            UserLogin Newuserlogin = new UserLogin(fstname, lstname, memberid);

            //Adding the object to the list
            users.Add(Newuserlogin);

            Console.WriteLine("------- User Added Successfully --------");
            foreach (UserLogin x in users)
            {
                x.DisplayUser();
            }

            Console.WriteLine("1. Search a book");
            Console.WriteLine("2. Borrow the book");
            Console.WriteLine("3. Return the Book");
            Console.WriteLine("4. View your history");
            Console.WriteLine("Please make a selection: ");
            int selection = Convert.ToInt32(Console.ReadLine());


            switch (selection)
            {
                case 1:
                    Console.WriteLine("Searching the book......");
                    //Search a book
                    break;

                    case 2:
                    Console.WriteLine("Borrowing the book....");
                    //Borrow that book
                    break;

                    case 3:
                    Console.WriteLine("Returning the book..... ");
                    //Return that book
                    break;

                    case 4:
                    Console.WriteLine("View your history...... ");
                    //View your history
                    break;
            }

        }// End of UserLoginMenu() METHOD



        static void AdminLoginMenu()
        {
            Console.WriteLine("\n===== ADMIN LOGIN =====");

            Console.WriteLine("1. Admin Details");
            Console.WriteLine("2. Add Book");
            Console.WriteLine("3. Remove Book");
            Console.WriteLine("4. Display Book Details");

            Console.Write("\nEnter your option: ");
            int adminChoice = Convert.ToInt32(Console.ReadLine());

            switch (adminChoice)
            {

                case 1:
                    //Create a class Application for Admin
                    Console.WriteLine("\n--- Enter Admin Details ---");
                    Console.WriteLine("First Name:");
                    Console.WriteLine("Last Name:");
                    Console.WriteLine("Staff ID:");
                    break;

                case 2:
                    //Adding a new book to array
                    Console.WriteLine("\nAdd Book Selected");
                    break;

                case 3:
                    //Removing a existing book from the array
                    Console.WriteLine("\nRemove Book Selected");
                    break;

                case 4:
                    //Displaying using foreach
                    Console.WriteLine("\nDisplaying All Books...");
                    break;

                default:
                    Console.WriteLine("\nInvalid Admin Option!");
                    break;
            }//End of Admin Switch

           

        }//End of AdminLoginMenu() METHOD

        static void RegisterMember()
        { 
        
        }
    }
    
}
