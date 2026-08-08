// Type là lớp chứa thông tin về 1 kiểu dữ liệu nào đó
// Type -> class, struct, int, bool,...
// Attribute là 1 phần của dữ liệu, cung thêm tt cho lớp hoặc các thành viên của lớp
// Cách khởi tạo [AttributeName(thamso)]class ~ thuộc tính
// Reflection: lấy thông tin kiểu dữ liệu ở thời điểm thực thi


// GetType() = typeof(kiểu dữ liệu): lấy kiểu dữ liệu (line 24 -31)
// a.FullName = lấy tên kiểu dữ liệu (line 29)
//t.GetProperties(): lấy các thuộc tính (line 33 - 39)
// t.GetFields(): đọc thông tin trường dữ liệu (line 41 - 47)
// t.GetMethods(): đọc thông tin các PT (line 49 - 55)
// Ví dụ cụ thể (line 59 - 119)
// ví dụ Attribute (Line 59 - 180)

//Obsolete - đánh dấu phương thức lỗi thời và sẽ đưa ra cảnh báo


// using System.Reflection;

// int a = 1;
// int[] b = {1,2,3};
// // cách lấy kiểu dữ liệu 1
// Type t1 = typeof(int); // lấy tt kiểu dữ liệu int
// var t2 = typeof(string);
// var t3 = typeof(Array);
// // cách lấy kiểu dữ liệu 2
// var t = a.GetType();
// Console.WriteLine(t.FullName); // lất tên dữ liệu
// var tb = b.GetType();
// Console.WriteLine(tb.FullName);

// Console.WriteLine("---------- Các thuộc tính");
// tb.GetProperties().ToList().ForEach(
//     (PropertyInfo o) =>
//     {
//         Console.WriteLine(o.Name);
//     }
// );

// Console.WriteLine("---------- Các trường dữ liệu");
// tb.GetFields().ToList().ForEach(
//     (FieldInfo o) =>
//     {
//         Console.WriteLine(o.Name);
//     }
// );

// Console.WriteLine("---------- Các phương thức");
// tb.GetMethods().ToList().ForEach(
//     (MethodInfo o) =>
//     {
//         Console.WriteLine(o.Name);
//     }
// );



using System.ComponentModel.DataAnnotations;
using System.Reflection;

// User user = new User()
// {
//     Name = "XuanThuLab",
//     Age = 20,
//     PhoneNumber = "091866453",
//     Email = "minhkhoa250699@gmail.com"
// };

// var properties = user.GetType().GetProperties();
// foreach (PropertyInfo property in properties)
// {
//     foreach (var attr in property.GetCustomAttributes(false))
//     {
//         MotaAttribute mota = attr as MotaAttribute;
//         if (mota != null)
//         {
//             Console.WriteLine(mota.Thongtinchitiet);
//              var value = property.GetValue(user);
//              var name = property.Name;
//              Console.WriteLine($"{name} - {mota.Thongtinchitiet} : {value}");

//         }
//     }
// }

// user.PrintInfo();

// [Mota("Lớp chứa thông tin về User trên hệ thống")]
// class User
// {
//     [Mota("Tên người dùng")]
//     public string Name {get;set;}
//     [Mota("Dữ liệu tuổi")]
//     public int Age {get;set;}
//     [Mota("Số điện thoại cá nhân")]
//     public string PhoneNumber {get;set;}
//     [Mota("Địa chỉ email")]
//     public string Email {get;set;}
//     [Obsolete("Phương thức này ko nên sử dụng nữa, cần thay bởi ShowInfo")]
//     public void PrintInfo() => Console.WriteLine(Name);
// }



// /* Tạo 1 Attribute
//     Mota
//         - Thongtinchitiet

// */
// [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property)] // () thuộc tính Mota đc sử dụng ở đâu: lớp, propert, method,...
// class MotaAttribute : Attribute // đây cách khai tên khi lớp là 1 thuộc tính
// {
//     public string Thongtinchitiet {set;get;}
//     public MotaAttribute(string _Thongtinchitiet)
//     {
//         Thongtinchitiet = _Thongtinchitiet;
//     }
// }






User user = new User()
{
    Name = null,
    Age = 20,
    PhoneNumber = "091866453",
    Email = "minhkhoa250699@gmail.com"
};


ValidationContext context = new ValidationContext(user);
var result = new List<ValidationResult>();
bool kq = Validator.TryValidateObject(user, context, result, true);
if (kq = false)
{
    result.ToList().ForEach(
        (er) =>
        {
            Console.WriteLine(er.MemberNames.First());
            Console.WriteLine(er.ErrorMessage);
        }
    );
}


class User
{
    [Required(ErrorMessage = "Name phải thiết lập")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên phải dài từ 3 đến 50 ký tự")]
    public string Name {get;set;}
    [Range(18,80, ErrorMessage = "Tên phải từ 18 - 80")]
    public int Age {get;set;}
    [Phone]
    public string PhoneNumber {get;set;}
    [EmailAddress(ErrorMessage = "Địa chỉ email sai cấu trúc")]
    public string Email {get;set;}
   
    public void PrintInfo() => Console.WriteLine(Name);
}



/* Tạo 1 Attribute
    Mota
        - Thongtinchitiet

*/
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property)] // () thuộc tính Mota đc sử dụng ở đâu: lớp, propert, method,...
class MotaAttribute : Attribute // đây cách khai tên khi lớp là 1 thuộc tính
{
    public string Thongtinchitiet {set;get;}
    public MotaAttribute(string _Thongtinchitiet)
    {
        Thongtinchitiet = _Thongtinchitiet;
    }
}