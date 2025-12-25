namespace App1;

public static class WriteBack
{
    public static void Write(int num)
    {
        Console.WriteLine((num%10)*100 + (num%100)/10*10 + num/100);
    }
}