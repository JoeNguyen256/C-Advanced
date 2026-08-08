using System;
using System.Runtime.CompilerServices;

namespace MyException
{
    public class NameEmptyException : Exception
    {
        public NameEmptyException() : base("Tên không hợp lệ")
        {
            
        }
    }

    public class AgeInvalid : Exception
    {
        public int age {set;get;}
        public AgeInvalid(int _age) : base("Tuổi không hợp lệ")
        {
            age = _age;
        }
        public void Detail()
        {
            Console.WriteLine($"Tuổi {age} không nằm trong khoảng 18 - 100");
        }
    }
}