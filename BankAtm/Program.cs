int pin = 1234;
int attempts = 3;

//-----------------
decimal balance = 15_000m;

byte userChoice = 0;



//-----------------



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




    }



}