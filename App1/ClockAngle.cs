namespace App1;

public static class ClockAngle
{
    public static void CalculateAngle(int hour)
    {
        if (hour > 0 && hour <= 24)
        {
            if (hour > 12) hour -= 12;
            if (hour is > 6 and < 12)
                hour -= 2 * (hour - 6);
            Console.WriteLine(hour*30);
        }
        else Console.WriteLine("Error! Input correct number!");
       
    }
}