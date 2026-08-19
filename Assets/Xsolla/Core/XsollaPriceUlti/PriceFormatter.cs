using System;
using Xsolla.Core;

public static class PriceFormatter
{
    private static string _lastCurrency;
    private const string DEFAULT_CURRENCY = "USD";

    private static string LastCurrency
    {
        get { return _lastCurrency ?? DEFAULT_CURRENCY; }
        set { _lastCurrency = value; }
    }

    public static string FormatPrice(float price)
    {
        return FormatPrice(LastCurrency, price);
    }

    public static string FormatPrice(string currency, float price)
    {
        var currencyFormat = CurrencyFormatUtil.GetCurrencyFormat(currency);
        if (currencyFormat == null)
            return string.Empty;

        var roundDownPrice = Math.Round((decimal)price, currencyFormat.fractionSize, MidpointRounding.AwayFromZero);
        var priceTemplate = currencyFormat.symbol.template;
        var currencySymbol = currencyFormat.symbol.grapheme;
        var priceString = MoneyToString(roundDownPrice);
        var formattedPrice = priceTemplate
            .Replace("$", currencySymbol)
            .Replace("1", string.Format("{0:F" + currencyFormat.fractionSize + "}", priceString));

        LastCurrency = currency;

        return formattedPrice;
    }
    public static string MoneyToString(decimal money, string separate = ",")
    {
        //Debug.Log($"aaa b={money}");
        var re = money.ToString();

        if (re.Length > 3)
        {
            var n = (re.Length - 1) / 3;
            var len = re.Length - 3;
            for (var i = 0; i < n; i++)
            {
                re = re.Insert(len - 3 * i, separate);
            }
        }

        return re;
    }
}

