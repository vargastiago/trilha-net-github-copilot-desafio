using CardValidator.Services;

Console.WriteLine("Credit Card Brand Validator");
Console.WriteLine("---------------------------");

while (true)
{
    Console.Write("Enter credit card number (or 'exit' to quit): ");
    string? cardNumber = Console.ReadLine();

    if (string.IsNullOrEmpty(cardNumber) || cardNumber.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    string brand = CardValidatorService.IdentifyCardBrand(cardNumber);
    Console.WriteLine($"Output: {brand}");
    Console.WriteLine();
}
