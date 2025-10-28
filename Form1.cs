namespace BankAccountApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            BankAccount bankAccount = new BankAccount();
            bankAccount.Owner = "Abhishek";
            bankAccount.AccountNumber = Guid.NewGuid();
            bankAccount.Balance = 500;


            BankAccount bankAccount2 = new BankAccount();
            bankAccount2.Owner = "Jay";
            bankAccount2.AccountNumber = Guid.NewGuid();
            bankAccount2.Balance = 50000;

            BankAccount bankAccount3 = new BankAccount();
            bankAccount3.Owner = "Raj";
            bankAccount3.AccountNumber = Guid.NewGuid();
            bankAccount3.Balance = 5;
        }

        
    }
}
