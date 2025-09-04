// Design a tip calculator : enter the bill total, tip % and display grand total after adding tip.
//Use the format specifiers to display currency, % symbol.

Console.Write("Please enter the bill total: ");
decimal billTotal = Convert.ToDecimal(Console.ReadLine());

Console.Write("Please enter the tip percentage (e.g., 15 for 15%): ");
decimal tipPercentage = (Convert.ToDecimal(Console.ReadLine()) / 100);

decimal tipAmount = billTotal * tipPercentage;
decimal grandTotal = billTotal + tipAmount;

Console.WriteLine($"""
    Bill Total: {billTotal: C}
    Tip Amount({tipPercentage: P}): {tipAmount: C}
    Grand Total: {grandTotal: C}
    """);