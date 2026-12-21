int pin = 1234;
int attempts = 3;

//-----------------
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

            if(withdrawAmount > balance)
            {
                Console.WriteLine("Insufficient balance.\n");
            }
            else
            {

                withdrwalLimit += withdrawAmount;
                if(withdrawAmount > (notes_200 * 200) + (notes_100 * 100))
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



}