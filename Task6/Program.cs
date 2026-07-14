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
        private string email { get; set; }   // private - only accessible within the class
        int age { get; set; }                // default (private) - only accessible within the class

    }
        internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
