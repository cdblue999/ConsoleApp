// napisac program ktor policzy ile razy wystepuje dana cyfra w podanej liczbie

int myNumber = 241487010;

string myNumberString = myNumber.ToString();
char[] myArray = myNumberString.ToCharArray();
Console.WriteLine(myArray);

int counter0 = 0;
int counter1 = 0;
int counter2 = 0;
int counter3 = 0;
int counter4 = 0;
int counter5 = 0;
int counter6 = 0;
int counter7 = 0;
int counter8 = 0;
int counter9 = 0;

foreach (char myDigit in myArray)
{

    if (myDigit == '0')
    {
        counter0++;
        Console.WriteLine(myDigit + "==> " + counter0);
    }
    else if (myDigit == '1')
    {
        counter1++;
        Console.WriteLine(myDigit + "==> " + counter1);
    }
    else if (myDigit == '2')
    {
        counter2++;
        Console.WriteLine(myDigit + "==> " + counter2);
    }
    else if (myDigit == '3')
    {
        counter3++;
        Console.WriteLine(myDigit + "==> " + counter3);
    }
    else if (myDigit == '4')
    {
        counter4++;
        Console.WriteLine(myDigit + "==> " + counter4);
    }
    else if (myDigit == '5')
    {
        counter5++;
        Console.WriteLine(myDigit + "==> " + counter5);
    }
    else if (myDigit == '6')
    {
        counter6++;
        Console.WriteLine(myDigit + "==> " + counter6);
    }
    else if (myDigit == '7')
    {
        counter7++;
        Console.WriteLine(myDigit + "==> " + counter7);
    }
    else if (myDigit == '8')
    {
        counter8++;
        Console.WriteLine(myDigit + "==> " + counter8);
    }
    else if (myDigit == '9')
    {
        counter9++;
        Console.WriteLine(myDigit + "==> " + counter9);
    }

}

// Reverse the order of digits in a number
Console.WriteLine("\n--- Reversing number ---");
int numberToReverse = 241487010;
Console.WriteLine($"Original number: {numberToReverse}");

// Method 1: Using string manipulation
string numberString = numberToReverse.ToString();
char[] digits = numberString.ToCharArray();
Array.Reverse(digits);
string reversedString = new string(digits);
int reversedNumber = int.Parse(reversedString);
Console.WriteLine($"Reversed (string method): {reversedNumber}");

// Method 2: Using mathematical operations
int reversedNumberMath = 0;
int tempNumber = numberToReverse;
while (tempNumber > 0)
{
    int lastDigit = tempNumber % 10;
    reversedNumberMath = reversedNumberMath * 10 + lastDigit;
    tempNumber = tempNumber / 10;
}
Console.WriteLine($"Reversed (math method): {reversedNumberMath}");
