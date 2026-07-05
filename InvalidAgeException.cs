using HW_T06_16_06_2026;
using System;

public class InvalidAgeException : ArgumentException
{
    public InvalidAgeException(string message) : base(message)
    {

    }
}