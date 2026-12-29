



int pin = 1234;
int attempts = 3;
bool isAuthenticated = false;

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
int originalWithdrawAmont = 0;
int withdrwalLimit = 0;
int remainingLimit = 0;
//-----------------
// Deposit variables
int depositNotes = 0;
int denomination = 0;
int totalDepositAmount = 0;
int totalRejectedAmount = 0;


while (attempts > 0)
{

    Console.WriteLine("Please enter your pin : ");
    
    if(int.TryParse(Console.ReadLine(),out int pinUserInput) && pinUserInput == pin)
    {

        isAuthenticated = true;
        break;

    }

    attempts--;

    Console.WriteLine($"Icorrect PIN . Attempts left {attempts}");

}

if (!isAuthenticated)
{
    Console.WriteLine("Your ATM access has been blocked.");
    return;
}



while (isAuthenticated)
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
            while (!(int.TryParse(Console.ReadLine(), out withdrawAmount) &&
                (withdrawAmount >= 100 && withdrawAmount <= 5_000)
                          && withdrawAmount % 100 == 0))


            {
                Console.WriteLine("Invalid amount. Please enter a valid amount between 100 and 5,000, in multiple of 100 :");


            }

            remainingLimit = 10_000 - withdrwalLimit;

            if (remainingLimit <= 0)
            {
                Console.WriteLine($"You can only withdraw {remainingLimit} EGP today.");
            }

            // Check if the user has enough balance

            else if (withdrawAmount > balance)
            {
                Console.WriteLine("Insufficient balance.\n");
            }
            else
            {
                originalWithdrawAmont = withdrawAmount;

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
                        withdrwalLimit += originalWithdrawAmont;
                        Console.WriteLine($"Please collect your cash: {notesToDispense200} x 200 EGP and {notesToDispense100} x 100 EGP.");

                        Console.WriteLine($"Your new balance is: {balance}\n");
                    }
                }




            }



        }
    }
    // Deposit

    else if (userChoice == 3)
    {
        int currentDepositAmount = 0;
        int acceptedNotes = 0;
        int rejectedNotes = 0;

        Console.WriteLine("How many Banknotes do you want to deposit?");

        while (!int.TryParse(Console.ReadLine(), out depositNotes) || depositNotes < 0)
        {
            Console.WriteLine("Invalid input. Please enter a valid number of banknotes:");
        }

        for (int i = 0; i < depositNotes; i++)
        {
            Console.WriteLine($"Enter the denomination of banknote {i + 1} (100 or 200):");

            if (!int.TryParse(Console.ReadLine(), out denomination))
            {
                rejectedNotes++;
                continue;
            }

            if (denomination == 100 || denomination == 200)
            {
                if (currentDepositAmount + denomination > 20_000)
                {
                    rejectedNotes++;
                    totalRejectedAmount += denomination;
                    continue;
                }

                currentDepositAmount += denomination;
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
            Console.WriteLine($"Deposit successful. Total accepted amount: {currentDepositAmount}");
            Console.WriteLine($"Your new balance is: {balance}");

            Console.WriteLine($"Total rejected banknotes: {rejectedNotes}.");
            Console.WriteLine($"Total rejected amount: {totalRejectedAmount}.");
        }
    }





    else if (userChoice == 4)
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