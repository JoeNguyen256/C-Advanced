/*
Lambda - Biểu thức vô danh (Anonymous Function)
Cách 1: (int a, int b) => bieu_thuc;
Cách 2: (int a, int b) => 
{
các biểu thức;
return cách thức trả về;
}
*/
using System.Dynamic;
/*
Action<string> thongbao;
thongbao = (string s) => Console.WriteLine(s); // delegate void KIEU(string) = Action<string> 
for (int i = 0; i <= 10; i++)
{
thongbao?.Invoke("Xin chào");
}


Action thongbao; // có thể viết ngắn gọn lại như v 
thongbao = () => Console.WriteLine("Xin chào các bạn");
thongbao?.Invoke(); */


/* (int a, int b) =>
{
    int  kq = a + b;
    return kq;
} */


/*
Action<string> welcome;
welcome = (s) => Console.WriteLine(s); // vì lambda đc gái cho delegate có kiểu string
// nên hoàn toàn có thể ko cần khai báo kiểu lambda nó tự hiểu là string, có thể bỏ cả () nếu mún
welcome?.Invoke("Xin chào");

Action<string, string> welcome1; // cách khai báo 2
welcome1 = (mgs, name) => 
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(mgs + " " + name); 
    Console.ResetColor();
};
welcome1?.Invoke("Xin chào", "Minh Khoa");

Func<int, int, int> TinhToan;
TinhToan = ( a,  b) =>
{
  int kq = a + b;
  return kq;
};
Console.WriteLine($"Tổng: {TinhToan.Invoke(5, 6)}");
*/


int[] mang = {2,4,5,6,7,8,9,10,11};
var kq4 = mang.Where // cấu trúc Where
(
    (x) =>
    {
        return  x % 4 == 0;
    }
);
foreach (var kqtrave4 in kq4)
{
    Console.WriteLine($"Chia hết cho 4: {kqtrave4}");
}


mang.ToList().ForEach( // Cấu trúc ToList
    (int x) =>
    {
        if (x % 2 != 0)
            Console.WriteLine(x);
    }
);

var kq = mang.Select((int x) => { // cấu trúc Select
    return Math.Sqrt(x);
});
foreach ( var kqtrave in kq)
{
    Console.WriteLine($"Bình Phương: {kqtrave}");
}