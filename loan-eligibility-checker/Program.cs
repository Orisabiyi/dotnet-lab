Console.WriteLine("=== QuickLoan Eligibility Checker V1 ===");

Console.Write("Enter your full name: ");
string applicantName = Console.ReadLine()!;

Console.Write("Enter your age: ");
int age = int.Parse(Console.ReadLine()!);

Console.Write("Enter your credit score: ");
int creditScore = int.Parse(Console.ReadLine()!);

Console.Write("Enter your gross monthly income: ");
decimal monthlyIncome = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter your total existing debt: ");
decimal existingDebt = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter your monthly debt payment: ");
decimal monthlyDebtPayment = decimal.Parse(Console.ReadLine()!);

decimal dti = (monthlyDebtPayment / monthlyIncome) * 100;

Console.Write($"Debt-to-Income Ratio: {dti:F2}% \n");

if (creditScore > 750)
{
  if (dti < 20)
  {
    Console.WriteLine(" - Eligible for QuickLoan Premium");
  }
  else if (dti >= 20 && dti <= 35)
  {
    Console.WriteLine(" - Eligible for QuickLoan Premium with conditions");
  }
  else
  {
    Console.WriteLine(" - Not Eligible for QuickLoan Premium");
  }
}
else if (creditScore >= 650 && creditScore <= 750)
{
  if ((dti >= 20 && dti <= 35) || dti < 20)
  {
    Console.WriteLine(" - Eligible for QuickLoan Standard");
  }
  else
  {
    Console.WriteLine(" - Not Eligible for QuickLoan Standard");
  }
}
else
{
  Console.WriteLine(" - Not eligible for QuickLoan");
}