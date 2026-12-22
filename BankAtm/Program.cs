

int pin = 1234;
int attempts = 3;

//-----------------

decimal OpeningBalance = 15_000m;
decimal balance = 15_000m;

byte userChoice = 0;

//-----------------
// Atm variblels 
// Banknots 

int notes_200 = 20;
int notes_100 = 30;
//-----------------

int withdrawAmount = 0;
int withdrwalLimit = 0;
//-----------------
// Deposit variables
int depositNotes = 0;
int acceptedNotes = 0;
int rejectedNotes = 0;
int denomination = 0;
int totalDepositAmount = 0;
int totalRejectedAmount = 0;





Console.WriteLine("Please enter your PIN:");


if (int.TryParse(Console.ReadLine(), out int pinUserInput))
{
   
}
while (pinUserInput !=pin && attempts >1)
{

    attempts--;
    Console.WriteLine($"Incorrect PIN. Please try again. You have {attempts} attempts left.");

    int.TryParse(Console.ReadLine(), out pinUserInput);

}


while(true)
{
    Console.WriteLine(" 1. Check Balance   2. Withdraw   3. Deposit    4. Exit");
   

    while (!byte.TryParse(Console.ReadLine(), out userChoice) ||
          (userChoice < 1 || userChoice > 4))
    {
        Console.WriteLine("Invalid choice. Please try again :");
    }

    if (userChoice == 1)
    {
        Console.WriteLine($"Your balance is: {balance} \n");
    }

    // Withdraw
    else if (userChoice == 2)
    {

        if (withdrwalLimit >= 10_000)
        {
            Console.WriteLine("You have reached your withdrawal limit for today.");

        }
        else
        {


            Console.WriteLine("Enter the amount you want to withdraw :");

            // Validate the withdraw amount
            while (!(int.TryParse(Console.ReadLine(), out withdrawAmount) && (withdrawAmount >= 100 && withdrawAmount <= 5_000)))
            {
                Console.WriteLine("Invalid amount. Please enter a valid amount between 100 and 5,000:");


            }

            // Check if the user has enough balance

            if (withdrawAmount > balance)
            {
                Console.WriteLine("Insufficient balance.\n");
            }
            else
            {

                withdrwalLimit += withdrawAmount;
                if (withdrawAmount > (notes_200 * 200) + (notes_100 * 100))
                {
                    Console.WriteLine("ATM does not have enough cash to dispense this amount.\n");
                }
                else
                {
                    // Calculate the number of notes to dispense
                    int notesToDispense200 = Math.Min(withdrawAmount / 200, notes_200);
                    withdrawAmount -= notesToDispense200 * 200;
                    int notesToDispense100 = Math.Min(withdrawAmount / 100, notes_100);
                    withdrawAmount -= notesToDispense100 * 100;
                    if (withdrawAmount > 0)
                    {
                        Console.WriteLine("ATM cannot dispense the requested amount with available denominations.\n");
                    }
                    else
                    {
                        // Update the ATM's note counts and user's balance
                        notes_200 -= notesToDispense200;
                        notes_100 -= notesToDispense100;
                        balance -= (notesToDispense200 * 200 + notesToDispense100 * 100);
                        Console.WriteLine($"Please collect your cash: {notesToDispense200} x $200 and {notesToDispense100} x $100.");
                        Console.WriteLine($"Your new balance is: {balance}\n");
                    }
                }




            }



        }
    }
    // Deposit
    else if (userChoice == 3)
    {
        


        Console.WriteLine("How many Banknotes do you want to deposit?");

        while (!(int.TryParse(Console.ReadLine(), out depositNotes)))
        {

            Console.WriteLine("Invalid input. Please enter a valid number of banknotes to deposit:");


        }

        if (totalDepositAmount >= 20_000)
        {
            Console.WriteLine("Deposit limit exceeded. You can only deposit up to 20,000 at a time.");
        }
        else
        {

            for (int i = 0; i < depositNotes; i++)
            {
                Console.WriteLine($"Enter the denomination of banknote {i + 1} (100 or 200):");
                while (!int.TryParse(Console.ReadLine(), out denomination))
                {
                    Console.WriteLine($"Invalid input. Please enter a valid denomination {i + 1} (100 or 200):");
                }

                if (denomination == 100 || denomination == 200)
                {
                    totalDepositAmount += denomination;
                    acceptedNotes++;
                    if (denomination == 100)
                    {
                        notes_100++;
                        balance += 100;
                    }
                    else
                    {
                        notes_200++;
                        balance += 200;
                    }


                }
                else
                {
                    rejectedNotes++;
                    totalRejectedAmount += denomination;
                }


            }

            if (acceptedNotes == 0)
            {
                Console.WriteLine("No valid banknotes were deposited.");

            }
            else
            {
                Console.WriteLine($"Deposit successful. Total accepted amount: {totalDepositAmount}" +
                    $". Your new balance is: {balance}.\n");

                Console.WriteLine($"Total rejected banknotes: {rejectedNotes}. " +
                    $"Total rejected amount: {totalRejectedAmount}.\n");


            }

        }


    }




    else if(userChoice == 4)
    {

        


        Console.WriteLine("========= Summary session =========\n");
        Console.WriteLine($"Opeaning balance          : {OpeningBalance} EGP");
        Console.WriteLine($"Total withdrawan amount   : {withdrwalLimit} EGP");
        Console.WriteLine($"Total deposited amount    : {totalDepositAmount} EGP");
        Console.WriteLine($"Final balance             : {balance} EGP");
        if(balance < OpeningBalance)
        {
            Console.WriteLine($"Balance status           :Decreased ");
        }
        else if (balance > OpeningBalance)
        {
            Console.WriteLine($"Balance status           : Increased");
        }
        else

            Console.WriteLine("Balance status            : Unchanged");

        break;
    }
}