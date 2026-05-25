namespace ConsoleBankingApplication
{
    class BankAccount
    {
        public string BankName;
        public string AccountHolder;
        public int AccountNumber;
        public double balance;


        private List<string> transactions = new List<string>();

        public double Balance
        {
            get { return balance; }
        }

        public BankAccount(string bankName, string holder, int accNo, double openingBalance)
        {
            BankName = bankName;
            AccountHolder = holder;
            AccountNumber = accNo;
            balance = openingBalance;


            transactions.Add("Account Created - Opening Balance: " + openingBalance.ToString("F2"));
        }

        public void Deposit(double amount)
        {

            /*
            if (amount > 0)
            {
                balance += amount;

                Console.WriteLine("\nDeposit Successful!");
                Console.WriteLine("Updated Balance : " + balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("\nInvalid Deposit Amount!");
            }
            */


            if (amount > 0)
            {
                balance += amount;

                transactions.Add(
                    "Deposited: +" + amount.ToString("F2") +
                    " | Balance: " + balance.ToString("F2")
                );

                Console.WriteLine("\nDeposit Successful!");
                Console.WriteLine("Updated Balance : " + balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("\nInvalid Deposit Amount!");
            }
        }

        public bool Withdraw(double amount)
        {

            /*
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                return true;
            }
            else
            {
                return false;
            }
            */


            if (amount > 0 && amount <= balance)
            {
                balance -= amount;

                transactions.Add(
                    "Withdrawn: -" + amount.ToString("F2") +
                    " | Balance: " + balance.ToString("F2")
                );

                Console.WriteLine("\nWithdrawal Successful!");
                Console.WriteLine("Remaining Balance : " + balance.ToString("F2"));

                return true;
            }
            else
            {
                Console.WriteLine("\nInvalid Withdrawal Amount or Insufficient Balance!");
                return false;
            }
        }

        public void ShowAccountDetails()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("         ACCOUNT DETAILS");
            Console.WriteLine("=================================");

            Console.WriteLine("Bank Name      : " + BankName);
            Console.WriteLine("Account Holder : " + AccountHolder);
            Console.WriteLine("Account Number : " + AccountNumber);
            Console.WriteLine("Current Balance: " + balance.ToString("F2"));

            Console.WriteLine("=================================");
        }


        public void ShowTransactionHistory()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("     TRANSACTION HISTORY");
            Console.WriteLine("=================================");

            if (transactions.Count == 0)
            {
                Console.WriteLine("No Transactions Yet!");
            }
            else
            {
                foreach (string transaction in transactions)
                {
                    Console.WriteLine(transaction);
                }
            }

            Console.WriteLine("=================================");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ShowWelcome();

            Console.Write("Enter Account Holder Name : ");
            string name = Console.ReadLine();


            /*
            Console.Write("Enter Opening Balance : ");
            double openingBalance = Convert.ToDouble(Console.ReadLine());
            */


            double openingBalance;

            while (true)
            {
                Console.Write("Enter Opening Balance : ");

                if (double.TryParse(Console.ReadLine(), out openingBalance)
                    && openingBalance >= 0)
                {
                    break;
                }

                Console.WriteLine("Invalid Amount! Try Again.");
            }

            Console.WriteLine("Hello " + name + "!");

            BankAccount account =
                new BankAccount("RDB Bank", name, 1001, openingBalance);

            int option = 0;

            do
            {
                Console.Clear();

                ShowMenu();

                Console.Write("Choose an Option : ");


                /*
                option = Convert.ToInt32(Console.ReadLine());
                */


                if (!int.TryParse(Console.ReadLine(), out option))
                {
                    option = -1;
                }

                Console.Clear();

                switch (option)
                {
                    case 1:
                        account.ShowAccountDetails();
                        break;

                    case 2:
                        Console.WriteLine(
                            "Current Balance : " +
                            account.Balance.ToString("F2"));
                        break;

                    case 3:


                        /*
                        Console.Write("Enter Deposit Amount : ");
                        double depositAmount =
                            Convert.ToDouble(Console.ReadLine());

                        account.Deposit(depositAmount);
                        */


                        Console.Write("Enter Deposit Amount : ");

                        double depositAmount;

                        if (double.TryParse(Console.ReadLine(),
                            out depositAmount))
                        {
                            account.Deposit(depositAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Amount!");
                        }

                        break;

                    case 4:


                        /*
                        Console.Write("Enter Withdrawal Amount : ");
                        double withdrawAmount =
                            Convert.ToDouble(Console.ReadLine());

                        account.Withdraw(withdrawAmount);
                        */


                        Console.Write("Enter Withdrawal Amount : ");

                        double withdrawAmount;

                        if (double.TryParse(Console.ReadLine(),
                            out withdrawAmount))
                        {
                            account.Withdraw(withdrawAmount);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Amount!");
                        }

                        break;

                    case 5:

                        Console.WriteLine(
                            "===== CREATE ACCOUNT =====");

                        Console.Write("Enter Your Name : ");
                        string newName =
                            Console.ReadLine();

                        double newBalance;

                        while (true)
                        {
                            Console.Write(
                                "Enter Opening Balance : ");

                            if (double.TryParse(
                                Console.ReadLine(),
                                out newBalance)
                                && newBalance >= 0)
                            {
                                break;
                            }

                            Console.WriteLine(
                                "Invalid Amount!");
                        }

                        account = new BankAccount(
                            "RDB Bank",
                            newName,
                            1001,
                            newBalance
                        );

                        Console.WriteLine(
                            "\nAccount Created Successfully!");

                        break;


                    case 6:
                        account.ShowTransactionHistory();
                        break;


                    /*
                    case 6:
                        Console.WriteLine(
                            "Thank You for Using RDB Bank");
                        break;
                    */


                    case 7:
                        Console.WriteLine(
                            "Thank You for Using RDB Bank");
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid Menu Option!");
                        break;
                }


                /*
                if (option != 6)
                */


                if (option != 7)
                {
                    Console.WriteLine(
                        "\nPress Any Key To Return Menu...");
                    Console.ReadKey();
                }

            } while (option != 7);
        }

        static void ShowWelcome()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("=          RDB BANK             =");
            Console.WriteLine("=================================");
            Console.WriteLine("     Welcome to RDB Bank");
            Console.WriteLine("=================================");
        }

        static void ShowMenu()
        {
            Console.WriteLine("========== BANK MENU ==========");
            Console.WriteLine("1. View Account");
            Console.WriteLine("2. Check Balance");
            Console.WriteLine("3. Deposit Money");
            Console.WriteLine("4. Withdraw Money");
            Console.WriteLine("5. Create Account");


            Console.WriteLine("6. Transaction History");


            /*
            Console.WriteLine("6. Exit");
            */


            Console.WriteLine("7. Exit");

          
        }
    }
}