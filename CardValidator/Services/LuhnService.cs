namespace CardValidator.Services;

public static class LuhnService
{
    public static bool IsValid(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
        {
            return false;
        }

        int sum = 0;
        bool alternate = false;

        for (int i = cardNumber.Length - 1; i >= 0; i--)
        {
            char digitChar = cardNumber[i];
            if (!char.IsDigit(digitChar))
            {
                return false;
            }

            int digit = int.Parse(digitChar.ToString());

            if (alternate)
            {
                digit *= 2;
                if (digit > 9)
                {
                    digit = (digit % 10) + 1;
                }
            }
            sum += digit;
            alternate = !alternate;
        }

        return (sum % 10 == 0);
    }
}
