// delegate - kiểu ủy quyền
// biến này có thể gán phương thức và có thể thi hành các pt đang đc lưu trong biến
// ShowLog log = null;
/*
log = Info; // Info và delegate ShowLog có cùng kiểu string nên gọi đc ở đây
log ("Xin chào"); // cách 1 để thi hàng pt đang lưu trong delegate
log?.Invoke("Xin chào ABC"); // cách 2, ? kiểm tr biến khác null

log = Warning;
log?.Invoke("Học về delegate");
*/

/*
log += Info;
log += Info; // có thể gọi nhiều lần
log += Warning; // delegate tham chiếu nhiều phương thức dùng +=

log?.Invoke("Xin chào các bạn"); // khi chạy sẽ chạy Info rùi chạy tới Warning Green -> Red
*/

// Action, Func: delegate - generic
// Action khai báo khi ko có kiểu trả về
/*
Action action; // delgate void action();
Action<string,int> action1; // delegate void action(string x, int y);
*/
// Func phải có kiểu trả về liệt kê ở cuối
using System.Reflection.Metadata.Ecma335;


// Func<int> f1; // delegate int f1()
// Func<string, double, string> f2; // delegate string  f2(string x, double y); kiểu cuối là kiểu trả về

/*
Func<int, int,int> TinhToan; // delegate int TinhToan(int a,int b);
int a = 5;
int b = 10;
TinhToan = Tong;
Console.WriteLine($"Tổng là: {TinhToan(a,b)}");

TinhToan = Hieu;
Console.WriteLine($"Hiệu là: {TinhToan(a,b)}");


Action<string> action2;
action2 = Warning;
action2 += Info;
action2?.Invoke("Thông báo từ action");
*/

Tong(4, 5, Info);

static void Tong(int a, int b, ShowLog log) // có thể khai báo delegate như 1 biến 
{
    int kq = a + b;
    log?.Invoke($"Tổng là{kq}");
}
static int Hieu(int a, int b) => a - b;


static void Info(string s)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(s);
    Console.ResetColor();
}

static void Warning(string s)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(s);
    Console.ResetColor();
}
public delegate void ShowLog(string message); // khai báo delegate





