using System.Globalization;

namespace OnlineStore.App.Input;

public static class InputParser
{
    public static bool TryParseQuantity(string? text, out int quantity, out string error)
    {
        if (!int.TryParse(text, out quantity))
        {
            error = $"'{text}' is not a valid quantity. Enter an integer.";
            return false;
        }

        if (quantity <= 0)
        {
            error = "Quantity must be greater than zero.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    public static bool TryParseProductNumber(string? text, int productsCount, out int index, out string error)
    {
        index = -1;

        if (!int.TryParse(text, out var number))
        {
            error = $"'{text}' is not a valid product number. Enter an integer.";
            return false;
        }

        if (number < 1 || number > productsCount)
        {
            error = $"Product number must be between 1 and {productsCount}.";
            return false;
        }

        index = number - 1;
        error = string.Empty;
        return true;
    }

    public static bool TryParsePrice(string? text, out decimal price, out string error)
    {
        var normalized = text?.Trim().Replace(',', '.');

        if (!decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out price))
        {
            error = $"'{text}' is not a valid price. Enter a number such as 199.90.";
            return false;
        }

        if (price <= 0)
        {
            error = "Price must be greater than zero.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
