using System;
using System.IO;
using App1;

class Program
{
    static void Main()
    {
        //поменять местами значения двух переменных
        int value1 = 3;  
        int value2 = 22; 
        Changes.ChangePlace(ref value1, ref value2);
        Console.WriteLine(value1);
        Console.WriteLine(value2);

        
        
        // Развернуть трёхзначное число
        WriteBack.Write(123);
        WriteBack.Write(105);
        WriteBack.Write(497);
        
        
        
        // Стрелки на часах, вычислить в градусах
        ClockAngle.CalculateAngle(24);
        ClockAngle.CalculateAngle(5);
        ClockAngle.CalculateAngle(20);
    }
}