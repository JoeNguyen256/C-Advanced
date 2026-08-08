// async/await "Trong lúc chờ một công việc hoàn thành, chương trình có thể đi làm việc khác thay vì đứng đợi."
// chạy các task song song
// Lớp để biểu diễn nhiều tác vụ là Task, Task<>
// Task
/*
static async Task Task2()
{
    Task t2 = new Task( 
    () =>
    {
        // ... biểu thức
        DoSomeThing(10, "T2", ConsoleColor.Green);
    }
);
t2.Start();
await t2; // về hình thức nó tương đương với Wait(), khác ở chỗ tại thời điểm await nó thi
// hành retrun lun nên bỏ return
// t2.Wait(); 
Console.WriteLine("T2 đã hoàn thành");
// return t2;
} // khác biệt khi dùng await là nó ko khóa task chính vẫn chạy song song

static async Task Task3()
{
    Task t3 = new Task(
    (object ob) =>
    {
        string tentacvu = (string) ob;
        DoSomeThing(4, tentacvu, ConsoleColor.Yellow);
    }, "T3"
);
t3.Start();
await t3;
Console.WriteLine("T3 đã hoàn thành");
}
*/

static void DoSomeThing(int seconds, string mgs, ConsoleColor color) 
{
     lock(Console.Out)
     {
        Console.ForegroundColor = color;
        Console.WriteLine($"{mgs, 10} ... Start");
        Console.ResetColor();
     }

    // string a = "abc";

    // biến a có thể sử dụng bởi nhiều nguồn nhưng chúng ta ko mún v, chúng ta mún lock nó lại
    // đợi khi nguồn hiện tại thi hàng xong thì mới mở khóa biến a ra
    // lock(a)
    // {
    //     // chỉ thị
    // } // khi thực hiện hết khẩu lệnh trong {} sẽ đc unlock


    for (int i = 1; i <= seconds; i++)
    {
        lock(Console.Out) // Console.Out là 1 kiểu dữ liệu thể hiện sự xuất dữ liệu của lệnh Console
        {
        Console.ForegroundColor = color;
        Console.WriteLine($"{mgs, 10} {i, 2}");
        Console.ResetColor();
        Thread.Sleep(1000); // Thread.Sleep(5000); // khi chạy DoSomeTHing sẽ dừng 5s rùi mới chạy
        }

    }

    lock(Console.Out)
    {
        Console.ForegroundColor = color;
        Console.WriteLine($"{mgs, 10} ... End");
        Console.ResetColor();
    }
}


// synchronous - lập trình đơn luồn cách chúng ta vẫn làm từ trc đến nay
// các tác vụ đc thi hành theo thứ tự câu lệnh


// Asynchromous (multi thread)
// Lớp để biểu diễn nhiều tác vụ là Task, Task<>
// 2 cách khởi tạo Task
// Task t2 = new Task(Action); // () => {} là 1 delegate, ko tham số ko kiểu trả về
/*
Task t2 = new Task( // thay vì khai báo như v ta hoàn có thể khai báo t2 như 1 PT ở trên
    () =>
    {
        // ... biểu thức
        DoSomeThing(10, "T2", ConsoleColor.Green);
    }
); */

// Task t2 = Task2();
// Task t3 = Task3();
/*
// Task t3 = new Task(Action<Object>, Object) // (Object ob) => {}, Object đc dùng để truyền vào action
Task t3 = new Task(
    (object ob) =>
    {
        string tentacvu = (string) ob;
        DoSomeThing(4, tentacvu, ConsoleColor.Yellow);
    }, "T3"
); */


// để khởi chạy các task dù Start()
// t2.Start(); // khi dùng task t2 và t3 sẽ đc chạy trên 2 luồng khách nhau
// t3.Start(); // vì đã có ở trên ta ko cần task ở đây nữa
// DoSomeThing(6, "T1", ConsoleColor.Magenta); // cái này cũng chạy trên 1 luồng khác
// Console.WriteLine("T1 đã hoàn thành");
/*
t2.Wait(); // phương thức này đảm bảo T2 phải hoàn thành thì mới đc thức hiện các câu lệnh sau nó
t3.Wait();
*/ // thay vì phải viết Wait() cho từng tác vụ ta có thể dùng WaitAll(tên tác vụ)
// Task.WaitAll(t2, t3);
// Console.WriteLine("Press Any Key");
// Console.ReadKey(); // để ngường bấm nút rùi mới end




// Task<>
// Task<string> t4 = new Task<string(Func<string>); // cách khai báo 1 ko tham số delegate trả về kiểu giống Task
Task<string> t4 = new Task<string>( 
    () =>
    {
        DoSomeThing(10, "T4", ConsoleColor.Green);
        return "Return from T4";
    }
);
// Task<string> t5 = new Task<string>(Func<object, string>, object); // cách khai báo 2 có thêm tham số obj
Task<string> t5 = new Task<string>(
    (object ob) =>
    {
        string t = (string) ob;
        DoSomeThing(4, t, ConsoleColor.Yellow);
        return $"Return from {t}";
    }, "T5"
);
t4.Start();
t5.Start();
DoSomeThing(6, "T1", ConsoleColor.Magenta);
Task.WaitAll(t4,t5);
var kq4 = t4.Result;
var kq5 = t5.Result;
Console.WriteLine(kq4);
Console.WriteLine(kq5);
// tương hoàn toàn có thể khai báo như 1 phương thức như Task
// Static Task<string> Task4() {}


// TỔng kết
/*
static async Task<object> Abc() 
{
    Task<object> task = new Task<object>(
        () =>
        {
            // các táp vụ
            return new object();
        }
    );
    task.Start();
    var kq = await task;
    return kq;
} // cấu trúc
*/



static async Task<string> GetWeb(string url) 
{
    HttpClient httpClient = new HttpClient(); // tác vụ dùng tải 1 trang web
    Console.WriteLine("Bắt đầu tải");
    HttpResponseMessage kq = await httpClient.GetAsync(url); // GetAsync lấy trang web
    // trang web lấy về có kiểu HttpResponseMessage
    Console.WriteLine("Bắt đầu đọc nội dung");
    string content = await kq.Content.ReadAsStringAsync(); // tác vụ này giúp truy cập nội dung và đọc nội dung trả về dạng string
    Console.WriteLine("Hoàn thành");
    return content;
} 
var task = GetWeb("https://xuanthulab.net");
var content = await task;
Console.WriteLine(content);
Console.ReadKey();