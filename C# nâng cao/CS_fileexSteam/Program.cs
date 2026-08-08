// Lớp DriveInfo lấy thông tin ổ đĩa

/*
var drives = DriveInfo.GetDrives(); // lấy tất cả ổ đĩa ra
// DriveInfo drive = new DriveInfo("C"); // khai báo biến để sử dụng lớp DriveInfo

foreach (var drive in drives)
{
    Console.WriteLine($"Drive: {drive.Name}"); // Ghi tên ổ đĩa ra
    Console.WriteLine($"Drive Type: {drive.DriveType}"); // kiểu ổ đĩa
    Console.WriteLine($"Label: {drive.VolumeLabel}"); // nhãn ổ đĩa
    Console.WriteLine($"Format: {drive.DriveFormat}"); // định dạng ổ đĩa
    Console.WriteLine($"Size: {drive.TotalSize}"); // kích thước
    Console.WriteLine($"SizeFree: {drive.TotalFreeSpace}"); // dung lượng trống
    Console.WriteLine("---------------------"); // mỗi ổ đĩa cách nhau bằng dòng này
}
*/





// Directory - chứa các phương thức tĩnh làm việc với thư mục
/*
string path = "Abc";
Directory.CreateDirectory("Abc"); // tạo thư mục Abc
Directory.Delete("Abc", true); // xóa Abc, chỉ xóa đc thư mục rỗng, true nghĩa là 
// đồng ý xóa các thư mục con
if (Directory.Exists(path)) // kiểm tra thư mục có tồn tại ko
{
    Console.WriteLine($"{path} - có tồn tại");
}
else
{
    Console.WriteLine("Không tồn tại");
}
*/
/*
string path = "obj"; // gắn vào file obj
ListFileDirectory(path);
*/
/*
var files = Directory.GetFiles(path); // lấy tất cả file trong 1 thư mục nào đó
var directories = Directory.GetDirectories(path); // lấy tất thư mục con trong obj
foreach ( var directory in directories) // in ra các file trong obj
{
    Console.WriteLine(directory); 
}

Console.WriteLine("----------------------");

foreach ( var file in files) // in ra các file trong obj
{
    Console.WriteLine(file); 
}
*/
/*
static void ListFileDirectory(string path) // rút gọn vừa liệt kê file và cả directory
{
    String[] directories = Directory.GetDirectories(path);
    String[] files = Directory.GetFiles(path);
    foreach (var file in files)
    {
        Console.WriteLine(file);
    }

    foreach (var directory in directories)
    {
        Console.WriteLine(directory);
        Console.WriteLine("----------------------");
        ListFileDirectory(directory); // Đệ quy, hàm tự gọi lại chính nó
    }
}
*/



// Path - đường dẫn
/*
Console.WriteLine(Path.DirectorySeparatorChar); // in kí tự đường dẫn ra 
var path = Path.Combine("Dir1", "Dir2", "Tenfile.txt"); // ghép cấu trúc trong () thành 1 đg dẫn file
Console.WriteLine(path);

var path2 = "Dir1/Dir2/Tenfile.txt";
path2 = Path.ChangeExtension(path2, "md"); // đổi phần mở rộng từ txt thành md
Console.WriteLine(path2);
Console.WriteLine(Path.GetDirectoryName(path2)); // in ra thư mục chứa file
Console.WriteLine(Path.GetExtension(path2)); // trả về phần mở rộng
Console.WriteLine(Path.GetFileName(path2)); // trả về tên file
Console.WriteLine(Path.GetFullPath(path2)); // trả về đường dẫn đầy đủ

var path3 = Path.GetRandomFileName(); // sinh ra 1 cái file mà trên ko trùng với bất kì
// file nào trong đĩa
Console.WriteLine(path3);

var path4 = Path.GetTempFileName(); // tạo 1 file rỗng tạm thời
Console.WriteLine(path4);
*/

// File
/*
using System.IO.Enumeration;
File.WriteAllText(tên file, nội dung);
string filename = "abc.txt";
string content = "Xin chào các bạn"; // nếu đc vào 1 nội dung mới, nội dung cũ bị xóa
string content2 = "\nXin chào các bàn 2026";
File.WriteAllText(filename,content); // nếu file ko tồn tại, nó tự tạo file mới
File.AppendAllText(filename, content2); // dùng này nếu ko mún nội dung cũ bị xóa
string content3 = File.ReadAllText(filename); // đọc toàn bộ nội dung file
Console.WriteLine(content3);
File.Move("abc.txt","123.txt"); // đổi tên file
File.Copy("123.txt","456.txt"); // copy file
File.Delete("456.txt"); // xóa file
*/



// stream and filestream
using System.Text;

string path = "data.dat";
using var stream = new FileStream(path: path, FileMode.OpenOrCreate); // mở nếu tồn tại ko thì tạo

Product product = new Product()
{
    ID = 10, Price = 12345, Name = "Abc"
};

product.Save(stream); // thêm dữ liệu sản phẩm

product.Restore(stream); // phục hồi để in ra
Console.WriteLine($"{product.Name} - {product.Price} - {product.ID}");
class Product
{
    public int ID {set;get;}
    public double Price {set;get;}
    public string Name {set;get;}

    public void Save(Stream stream)
    {
        var byte_id = BitConverter.GetBytes(ID);// int = 4 bytes
        stream.Write(byte_id, 0, 4);

        var byte_price = BitConverter.GetBytes(Price); // double = 8 bytes
        stream.Write(byte_price, 0, 8);

        var byte_Name = Encoding.UTF8.GetBytes(Name);
        var byte_lenght = BitConverter.GetBytes(byte_Name.Length); // đếm số byte chuỗi
        stream.Write(byte_lenght, 0, 4); // viết ra thì mới thu hồi đc
        stream.Write(byte_Name, 0, byte_Name.Length);
    }

    public void Restore(Stream stream)
    {
        
    } // đây là lệnh phục hồi nhưng có vẻ như trong
    // // version mới thì ko cần
    // {
    //     var byte_id = new byte[4];// int = 4 bytes
    //     stream.Read(byte_id, 0, 4);
    //     ID = BitConverter.ToInt32(byte_id, 0);       

    //     var byte_price = new byte[8]; // double = 8 bytes
    //     stream.Read(byte_price, 0, 8);
    //     Price =  BitConverter.ToDouble(byte_price, 0); 

        
    //     var byte_lenght = new byte[4];
    //     stream.Read(byte_lenght, 0, 4);
    //     int leng = BitConverter.ToInt32(byte_lenght, 0);

    //     var byte_Name = new byte[leng];
    //     stream.Read(byte_Name, 0, leng);
    //     Name = Encoding.UTF8.GetString(byte_Name, 0, leng); 
    // }
}


/*
// Lưu dữ liệu
byte [] buffer = {1, 2, 3}; // tạo mảng byte để lưu
int offset = 0;
int count = 3;
stream.Write(buffer, offset, count); // buffer thông tin cần luu, lưu từ vị trí 0, từ 0 lấy 3 dữ liệu

// Đọc dữ liệu
int sobytedocdc = stream.Read(buffer, offset, count);

// chuyển dữ liệu sang byte
int abc = 1;
var byte_abc = BitConverter.GetBytes(abc);

// ngc lại
var nguoc_lai= BitConverter.ToInt32(byte_abc, 0); // byte_abc cần chuyển đổi, chuyển đổi từ bị trí 0

string s = "ABC";
var byte_s = Encoding.UTF8.GetBytes(s); // chuỗi thành bytes

var nguoc_lai2 = Encoding.UTF8.GetString(byte_s, 0, 10); // 10 số lg cần chuyển đổi
*/


