// extension method - mở rộng chức năng của lớp mà ko cần tạo lớp mới
// pt mở rộng chỉ đc khai báo trong lớp tĩnh
using System.Globalization;
using MyLib;

static class ABC
{
    public static void Print(this string s, ConsoleColor color) // pt mún mở rộng cho đối tượng của 
    // lớp nào thì tham số đầu tiên phải là đối tượng của lớp đó và thêm this
    {
        Console.ForegroundColor = color;
        Console.WriteLine(s);
    }
}
class Program
{
    /* public static void Print(string s, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(s);
    } */ // ko cần nữa

    static void Main(string [] args)
    {
        string s = "Xin chào các bạn";
        s.Print(ConsoleColor.Yellow);
        "Khoa".Print(ConsoleColor.Blue); // print đã trở thành 1 PT cho các chuỗi
        Console.ResetColor();

        double a = 2.5;
        Console.WriteLine(a.BinhPhuong());
        Console.WriteLine(a.CanBacHai());
        Console.WriteLine(a.Cos());
        Console.WriteLine(a.Sin());
    }
}

