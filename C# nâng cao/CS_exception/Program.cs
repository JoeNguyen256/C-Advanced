/*
int a = 5; 
int b = 4;

try
{
   // các lệnh đc giám sát về lỗi
   var c = a/b; // lỗi xảy ra sẽ phát sinh đốt tg lớp Exception or kế thừa từ Ex
   Console.WriteLine(c); 
   int[] i = {1,2};
   var x = i[10]; // lỗi 2 truy cập vào phần tử ko có trong mảng
}
catch  (DivideByZeroException e) // (Exception e) nếu bik lỗi gì thì ghi trực típ như trc
{
    Console.WriteLine(e.Message); // ghi lỗi gì ra
    Console.WriteLine(e.StackTrace); // dẫn ra đường truyền lỗi chỗ nào (dấu vết)
    Console.WriteLine(e.GetType().Name); // lấy kiểu Exception và lấy tên
    // nếu có lỗi sẽ đọc tới catch
    Console.WriteLine("Ko đc chia cho 0");
}
catch (IndexOutOfRangeException e1) // có thể có nhiều catch
{
    Console.WriteLine(e1.Message); // ghi lỗi gì ra
    Console.WriteLine(e1.StackTrace); // dẫn ra đường truyền lỗi chỗ nào (dấu vết)
    Console.WriteLine(e1.GetType().Name); // lấy kiểu Exception và lấy tên
    // nếu có lỗi sẽ đọc tới catch
    Console.WriteLine("Chỉ số mảng ko phù hợp");
}
catch (Exception e2)
{
    Console.WriteLine(e2.Message); // ghi lỗi gì ra
    Console.WriteLine("Lỗi chưa xác định");
}
Console.WriteLine("Kết thúc chương trình");
*/

/*
string path = "1.txt";
try
{
    string s = File.ReadAllText(path);
    Console.WriteLine(s);
}
catch (FileNotFoundException e1)
{
    Console.WriteLine(e1.Message);
    Console.WriteLine(e1.GetType().Name);
    Console.WriteLine("Không tìm thấy thư mục");
}
catch (ArgumentNullException e2)
{
    Console.WriteLine(e2.Message);
    Console.WriteLine(e2.GetType().Name);
    Console.WriteLine("Giá trị null");
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
    Console.WriteLine(e.GetType().Name);
    Console.WriteLine("Lỗi");
}
Console.WriteLine("Kết thúc chương trình");
*/

using MyException;
try
{
Register("Khoa", 18);
Register("", 15);
}
catch (NameEmptyException e)
{
    Console.WriteLine(e.Message);
}
catch (AgeInvalid e1)
{
    e1.Detail();
}

 
static void Register(string name, int age)
{
    if(string.IsNullOrEmpty(name)) // kiểm tra xem có null hoặc rỗng ko
    {
        // Exception exception = new Exception("Tên không hợp lệ");
        // nếu viết như dưới dòng trên có thể bỏ
        throw new NameEmptyException(); // phát ra cái ngoại lệ này 
    }
    if(age < 18 || age > 100)
    {
        throw new AgeInvalid(age); // phát ra cái ngoại lệ này
    }
    Console.WriteLine($"Xinh chào {name} {age} tuổi");
}