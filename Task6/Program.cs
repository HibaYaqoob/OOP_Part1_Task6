namespace Task6
{
    //----------------------------------------------
    // BankAccount class:
    //----------------------------------------------

    public class BankAccount
    {
        public int AccountNumber { get; set; }
        public string HolderName { get; set; }
        public double Balance { get; set; }

        // Default constructor (used for the two starting accounts)
        public BankAccount() { }
    }

    //----------------------------------------------
    // Student class:
    //----------------------------------------------
    public class Student
    {
        public int Grade { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        private string email { get; set; }   
        int age { get; set; }                

    }

    //-----------------------------------------
    // Product class:
    public class Product
    {
        public string ProductName { get; set; }
        public double Price { get; set; }
        public int StockQuantity { get; set; }
    }
        //-----------------------------------------
        public class Program
    {
        // Individual Objects:
        static BankAccount account1 = new BankAccount { AccountNumber = 1163, HolderName = "Hiba", Balance = 250 };
        static BankAccount account2 = new BankAccount { AccountNumber = 15203, HolderName = "Sara", Balance = 200 };

        static Student student1 = new Student { Name = "Hiba", Address = "Muscat", Grade = 65 };
        static Student student2 = new Student { Name = "Muna", Address = "Muscat", Grade = 70 };

        static Product product1 = new Product { ProductName = "Wireless Mouse", Price = 5.500, StockQuantity = 50 };
        static Product product2 = new Product { ProductName = "Mechanical Keyboard", Price = 15.750, StockQuantity = 20 };
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
