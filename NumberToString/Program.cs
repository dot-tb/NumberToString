Console.WriteLine("Enter an integer.");

var inputString = Console.ReadLine();
ulong inputNumber;

while (inputString == null || !ulong.TryParse(inputString, out inputNumber))
{
    Console.WriteLine("Please enter a correct integer.");
    inputString = Console.ReadLine();
}

if (inputNumber == 0)
{
    Console.WriteLine("Zero");
    return;
}

var numberOfDigits = 1;
var reminder = inputNumber / 10;
while (reminder != 0)
{
    reminder /= 10;
    numberOfDigits++;
}

//123Console.WriteLine($"There is {numberOfDigits} digits in this number.");

var iterations = numberOfDigits / 3;
if (numberOfDigits % 3 != 0) iterations++;

//Console.WriteLine($"We need {iterations} iterations");

Dictionary<int, string> ThousandsAndHigher = new()
{
    [0] = "",
    [1] = "Thousands",
    [2] = "Millions",
    [3] = "Billions",
    [4] = "Trillions",
    [5] = "Quadrillions",
    [6] = "Quintillions",
    [7] = "Sextillions",
};

var previousThousands = 0UL;
var convertedString = string.Empty;
for (var i = iterations - 1; i >= 0 ; i--)
{
    var thousands = (ulong)Math.Pow(1000, i);
    var valueToTranslate = (ushort)((inputNumber - previousThousands) / thousands);
    previousThousands += valueToTranslate * thousands;

    if (valueToTranslate == 0) continue;

    convertedString += $"{Converter.HundredToString(valueToTranslate)} {ThousandsAndHigher[i]} ";
}

Console.WriteLine(convertedString);

internal static class Converter
{
    private static readonly Dictionary<int, string> OnesToString = new()
    {
        [1] = "One",
        [2] = "Two",
        [3] = "Three",
        [4] = "Four",
        [5] = "Five",
        [6] = "Six",
        [7] = "Seven",
        [8] = "Eight",
        [9] = "Nine",
    };
    
    private static readonly Dictionary<int, string> TenToNineteen = new()
    {
        [10] = "Ten",
        [11] = "Eleven",
        [12] = "Twelve",
        [13] = "Thirteen",
        [14] = "Fourteen",
        [15] = "Fifteen",
        [16] = "Sixteen",
        [17] = "Seventeen",
        [18] = "Eighteen",
        [19] = "Nineteen",
    };
    
    private static readonly Dictionary<int, string> TensToString = new()
    {
        [20] = "Twenty",
        [30] = "Thirty",
        [40] = "Forty",
        [50] = "Fifty",
        [60] = "Sixty",
        [70] = "Seventy",
        [80] = "Eighty",
        [90] = "Ninety",
    };
    
    public static string HundredToString(ushort number)
    {
        var hundreds = number / 100;
        var tensAndOnes = number - hundreds * 100;

        var tensString = string.Empty;
        switch (tensAndOnes)
        {
            case 0:
                break;
            case < 10:
                tensString = OnesToString[tensAndOnes];
                break;
            case >= 20:
                var tens = tensAndOnes / 10 * 10;
                var ones = tensAndOnes - tens;
                tensString = $"{TensToString[tens]} {OnesToString[ones]}" ;
                break;
            default:
                tensString = $"{TenToNineteen[tensAndOnes]}";
                break;
        }

        if (hundreds != 0)
        {
            tensString = $"{OnesToString[hundreds]} Hundred {tensString}";
        }
        return tensString;
    }
}



