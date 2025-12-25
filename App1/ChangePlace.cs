namespace App1;

public static class Changes
{
    public  static void ChangePlace(ref int value1, ref int value2)
    {
        value1 += value2;
        value2 = value1 - value2;
        value1 -= value2;
    }
}