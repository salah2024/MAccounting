namespace Accounting.Common.Generate.RandomNumber;

public class GenerateRandomNumber
{
    public static int NewRandomNumber()
    {
        Random random = new Random();
        return random.Next(102543, 999999);
    }
}