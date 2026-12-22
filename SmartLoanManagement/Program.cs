
using System.Globalization;

//Customer

Console.Write("Enter the application date (DD/MM/YYYY): ");
DateOnly applicationDate = DateOnly.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Enter full name :");
string fullName = Console.ReadLine()!;

Console.Write("Enter your national ID :");
string nationalId = Console.ReadLine()!;

Console.Write("Enter your Email : ");
string email = Console.ReadLine()!;

Console.Write("Enter your Date of birth :");
DateOnly dateOfBirth = DateOnly.ParseExact(Console.ReadLine()!, "dd/MM/yyyy",CultureInfo.InvariantCulture   );

//Employment and income 

Console.Write("Enter your Employment start date : ");
DateOnly employmentStartDate = DateOnly.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Enter your Monthly net income : ");
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal monthlyNetIncome);

Console.Write("Enter your monthly living expenses :");
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal monthlyLivingExpenses);

Console.Write("Enter your existing monthly debt payments :");
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal existingMonthlyDebtPayments);

// Financing request 

Console.Write("Enter requested amount : ");
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal requestedAmount);

Console.Write("Enter duration in months : ");
int.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out int durationInMonths);

Console.Write("Enter Annual interest rate (%) : ");
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal annualInterestRate);

bool isValidNationalId = nationalId.Length == 14;
for (int i = 0; isValidNationalId && i < nationalId.Length; i++)
{
   if (!char.IsDigit(nationalId[i]))
   {
     isValidNationalId = false;
   }

}

if (!isValidNationalId)
{

    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;

}
else if (dateOfBirth > applicationDate)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}
else if (employmentStartDate > applicationDate) 
{

    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}
else if (employmentStartDate < dateOfBirth)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}
else if (monthlyNetIncome <= 0)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;

}
else if (monthlyLivingExpenses < 0)
{

    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}
else if(existingMonthlyDebtPayments < 0)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}
else if (requestedAmount <= 0)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}
else if (durationInMonths <= 0 )
{

    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}
else if (annualInterestRate < 0)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

//  formatting

fullName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(fullName.Trim().ToLowerInvariant());


email = email.Trim().ToLower();

int atIndex = email.IndexOf('@');
string provider = email.Substring(atIndex+1);


string lastFourDigits = nationalId[^4..];
string maskedNationalId = new string('*', 10) + lastFourDigits;
string customerReference = $"LN-{applicationDate:yyyyMMdd}-{lastFourDigits}";


int age = applicationDate.Year - dateOfBirth.Year;

if(applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
{
    age--;
}


int employmentMonths = (applicationDate.Year - employmentStartDate.Year) * 12

    + (applicationDate.Month - employmentStartDate.Month);

if(applicationDate.Day < employmentStartDate.Day)
{

    employmentMonths--;

}



