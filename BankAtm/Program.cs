int pin = 1234;
int attempts = 3;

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