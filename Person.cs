using HW_T06_16_06_2026;
using System;

public class Person
{
    private int age;

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 0 || value > 120)
            {
                throw new InvalidAgeException($"Некоректний вік: {value}.\n Вік має бути від 0 до 120.");
            }
            age = value;
        }
    }

    public Person(int age)
    {
        Age = age;
    }
}