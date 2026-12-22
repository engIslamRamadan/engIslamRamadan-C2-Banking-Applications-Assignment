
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


decimal annualRate = annualInterestRate / 100m;
decimal monthlyRate = annualRate / 12m;



//// falt interest

decimal flatTotalInterest = Math.Round(
    requestedAmount * annualRate * durationInMonths / 12m, 2
    , MidpointRounding.AwayFromZero
    );

decimal flatTotalRepayment = requestedAmount + flatTotalInterest;
decimal flatMonthlyinstallment = Math.Round(
    (flatTotalRepayment / durationInMonths), 2
    , MidpointRounding.AwayFromZero
    );


// Reducing balance

decimal reducingMonthlyInstallment = 0m;
if (monthlyRate == 0)
{

    reducingMonthlyInstallment = Math.Round(
       requestedAmount / durationInMonths, 2
       , MidpointRounding.AwayFromZero

        );

}
else
{

    decimal factor = (decimal)Math.Pow((double)(1m + monthlyRate), durationInMonths);
    decimal exactInstallment = requestedAmount * monthlyRate * factor / (factor - 1m);
    reducingMonthlyInstallment = Math.Round(exactInstallment, 2, MidpointRounding.AwayFromZero);

}


decimal balance = requestedAmount;
decimal reducingTotalInterest = 0m;

for (int month = 1; month <= durationInMonths; month++)
{
    decimal interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
    reducingTotalInterest += interest;

    decimal principal = (month == durationInMonths)
        ? balance
        : reducingMonthlyInstallment - interest;

    balance -= principal;
}

decimal reducingTotalRepayment = requestedAmount + reducingTotalInterest;


decimal installmentdiff = Math.Abs(flatMonthlyinstallment - reducingMonthlyInstallment);
decimal interestdiff = Math.Abs(flatTotalInterest - reducingTotalInterest);
decimal repaymentdiff = Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string lowerCostPlan;
if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerCostPlan = "Reducing Balance";
}
else if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerCostPlan = "Flat Interest";
}
else
{
    lowerCostPlan = "Both plans cost the same";
}

// ----------  Financial Assessment ----------
decimal disposableIncomeBefore = monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebtPayments;
decimal currentDti = (existingMonthlyDebtPayments / monthlyNetIncome) * 100m;
decimal totalMonthlyDebtAfter = existingMonthlyDebtPayments + reducingMonthlyInstallment;
decimal updatedDti = (totalMonthlyDebtAfter / monthlyNetIncome) * 100m;
decimal remainingMonthlyIncome = monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebtAfter;


// ----------  Eligibility and Risk ----------
string rejectionReasons = "";

if (age < 21 || age > 60)
{
    rejectionReasons += "- Customer age must be between 21 and 60 years.\n";
}
if (monthlyNetIncome < 5000m)
{
    rejectionReasons += "- Monthly net income must be at least 5,000.00 EGP.\n";
}
if (employmentMonths < 6)
{
    rejectionReasons += "- Employment duration must be at least 6 completed months.\n";
}
if (durationInMonths < 6 || durationInMonths > 60)
{
    rejectionReasons += "- Financing duration must be between 6 and 60 months.\n";
}
if (requestedAmount > 500000m)
{
    rejectionReasons += "- Requested financing amount must not exceed 500,000.00 EGP.\n";
}
if (updatedDti > 40m)
{
    rejectionReasons += "- Updated debt-to-income ratio must not exceed 40.00%.\n";
}
if (remainingMonthlyIncome < 2000m)
{
    rejectionReasons += "- Remaining monthly income must be at least 2,000.00 EGP.\n";
}

bool isApproved = rejectionReasons == "";
string decision = isApproved ? "APPROVED" : "REJECTED";

string riskLevel;
if (updatedDti <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDti <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDti <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}


