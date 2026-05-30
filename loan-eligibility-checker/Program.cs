Console.WriteLine("=== QuickLoan Eligibility Checker V1 ===");

Console.Write("Enter your name: ");
string applicantName = Console.ReadLine()!;

Console.Write("Enter your credit score: ");
int creditScore = int.Parse(Console.ReadLine()!);

Console.Write("Enter your gross monthly income: ");
decimal monthlyIncome = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter your total existing debt: ");
decimal existingDebt = decimal.Parse(Console.ReadLine()!);

Console.Write("Enter your monthly debt payment: ");
decimal monthlyDebtPayment = decimal.Parse(Console.ReadLine()!);

decimal dti = (monthlyDebtPayment / monthlyIncome) * 100;

Console.Write($"Debt-to-Income Ratio: {dti:F2}%");