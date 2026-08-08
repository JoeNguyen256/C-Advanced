// Dependency injection - cách triển khai trực tiếp của Inverse of Control
// nghĩa là các deependecy sẽ ko để trong lớp mà có thể bơm từ bên ngoài vào
// tránh trường hợp dependency thay đổi thì phải thay đổi lun lớp


// Dependency - phụ thuộc
// như ta thấy ở dưới ClassB thực hiện thêm 1 chức năng của ClassA thì có thể nói Class B
// phụ thuộc ClassA hay có thể nói ClassA là Dependency của ClassB vì phải có ClassA
// thì ClassB mới hoạt động

// Inverse of Control - thay vì depency vào class thì có thể thay bày interface or obstruct
// Tuy khác nhau nhìn kết quả giống nhau
// interface là 1 kiểu giao diện mà có thể dùng để định nghĩa là = nhiều class khác nhau


// IClassC objectC = new ClassC();
// IClassB objectB = new ClassB(objectC);
// ClassA objectA = new ClassA(objectB);

// objectA.ActionA();

// IClassC objectC1 = new ClassC1();
// IClassB objectB1 = new ClassB1(objectC1);
// ClassA objectA1 = new ClassA(objectB1);

// objectA1.ActionA();
// interface IClassB
// {
//     public void ActionB();
// }

// interface IClassC
// {
//     public void ActionC();
// }
// class ClassC : IClassC {
//     public void ActionC() => Console.WriteLine("Action in ClassC");
// }

// class ClassB : IClassB {
//     // Phụ thuộc của ClassB là ClassC
//     IClassC c_dependency;

//     public ClassB(IClassC classc) => c_dependency = classc;
//     public void ActionB()
//     {
//         Console.WriteLine("Action in ClassB");
//         c_dependency.ActionC();
//     }
// }

// class ClassA {
//     // Phụ thuộc của ClassA là ClassB
//     IClassB b_dependency;

//     public ClassA(IClassB classb) => b_dependency = classb;
//     public void ActionA()
//     {
//         Console.WriteLine("Action in ClassA");
//         b_dependency.ActionB();
//     }
// }



// class ClassC1 : IClassC
// {
//     public ClassC1() => Console.WriteLine ("ClassC1 is created");
//     public void ActionC()
//     {
//         Console.WriteLine("Action in C1");
//     }
// }

// class ClassB1 : IClassB
// {
//     IClassC c_dependency;
//     public ClassB1(IClassC classc)
//     {
//         c_dependency = classc;
//         Console.WriteLine("ClassB1 is created");
//     }
//     public void ActionB()
//     {
//         Console.WriteLine("Action in B1");
//         c_dependency.ActionC();
//     }
// }



// ví dụ việc Interface đc dùng bởi các class khác
// Inject bằng PT khởi tạo
//Thư viện Dependency Injection

// Horn horn = new Horn(8); // chỉ cần khai báo ở đây là xog
// Car car = new Car(horn);
// car.Beep();
// class Horn
// {
//     int level = 0;
//     public Horn(int level) => this.level = level;
//     public void Beep() => Console.WriteLine("Beep - Beep - Beep ...");
// }
// class Car
// {
//     public Horn horn {set;get;} // thay vì làm như dưới Cat tự tạo ra horn
//     public Car(Horn _horn) => horn = _horn; // Inject = PT khởi tạo
//     public void Beep()
//     {
//         // Horn horn = new Horn(); thì ko cần như v nữa
//         horn.Beep();
//     }
// }




// DI Container - đối tượng này có khả năng đăng ký các dịch vụ vào trong nó (các kiểu lớp)
// và hỗ trợ lấy ra các dịch vụ (ServiceProvide -> Get Service)
// 3 kiểu vòng đời dịch vụ:
// Singleton: 1 phiên bản duy nhất 
// Transient: mỗi khi đc yêu cầu tạo ra 1 phiên bản
// Scoped: đc tạo ra cho mỗi phạm vi


using System.Runtime.CompilerServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

// var services = new ServiceCollection(); // tạo dịch vụ
// Đăng ký các dịch vụ
// IClassC, ClassC, ClassC1

// Singleton Service
// <tên dịch vụ, kiểu mà dịch vụ đc tạo ra (dịch vụ triển khai)>
// services.AddSingleton<IClassC, ClassC>();

// var provider = services.BuildServiceProvider(); // gọi Build
// // var a = provider.GetService<TenService>(); // gọi dịch vụ
// // var classc = provider.GetService<IClassC>(); // gọi dịch vụ IClassC, vì là kiểu Singleton nên khi gọi lần thứ 2 sẽ lấy ra chính nó chứ ko tạo mới
// for( int i = 0; i < 5; i++)
// {
//     IClassC c = provider.GetService<IClassC>(); 
//     Console.WriteLine(c.GetHashCode()); // nếu 2 đối tượng khác nhau HashCode sẽ khác
// }


// // Transient Service
// // <tên dịch vụ, kiểu mà dịch vụ đc tạo ra
// // mỗi lần truy cấp lấy ra dịch vũ thì 1 đối tượng mới đc tạo ra
// services.AddTransient<IClassC, ClassC>();

// var provider = services.BuildServiceProvider(); // gọi Build
// // var a = provider.GetService<TenService>(); // gọi dịch vụ
// // var classc = provider.GetService<IClassC>(); // gọi dịch vụ IClassC, vì là kiểu Singleton nên khi gọi lần thứ 2 sẽ lấy ra chính nó chứ ko tạo mới
// for( int i = 0; i < 5; i++)
// {
//     IClassC c = provider.GetService<IClassC>(); 
//     Console.WriteLine(c.GetHashCode()); // nếu 2 đối tượng khác nhau HashCode sẽ khác
// }



// // Scoped Service
// // <tên dịch vụ, kiểu mà dịch vụ đc tạo ra
// // trong mỗi phạm vi chỉ có 1 dịch vụ đc tạo
// services.AddScoped<IClassC, ClassC>();

// var provider = services.BuildServiceProvider(); // gọi Build
// // var a = provider.GetService<TenService>(); // gọi dịch vụ
// // var classc = provider.GetService<IClassC>(); // gọi dịch vụ IClassC, vì là kiểu Singleton nên khi gọi lần thứ 2 sẽ lấy ra chính nó chứ ko tạo mới
// for( int i = 0; i < 5; i++)
// {
//     IClassC c = provider.GetService<IClassC>(); 
//     Console.WriteLine(c.GetHashCode()); // nếu 2 đối tượng khác nhau HashCode sẽ khác
// }

// using (var scope = provider.CreateScope()) // lệnh tạo scope dùng using để cho bik cái biến scope này chỉ tồn tại trong khối lệnh này th
// {
//     var provider1 = scope.ServiceProvider;
//     for( int i = 0; i < 5; i++)
// {
//     IClassC c = provider1.GetService<IClassC>(); 
//     Console.WriteLine(c.GetHashCode()); // nếu 2 đối tượng khác nhau HashCode sẽ khác
// }
// }


// nạp file cấu hình
IConfigurationRoot configurationRoot; //Khai báo một biến dùng để chứa toàn bộ dữ liệu cấu hình sau khi đọc được từ file.
// IConfigurationRoot là interface đại diện cho cấu hình của ứng dụng.
ConfigurationBuilder configbuilder = new ConfigurationBuilder(); // Tạo ra một đối tượng dùng để xây dựng cấu hình.
configbuilder.SetBasePath(Directory.GetCurrentDirectory()); // chỉ định thư mục gốc
configbuilder.AddJsonFile("cauhinh.json"); // thêm file cấu hình
configurationRoot = configbuilder.Build(); // build những gì vừa làm
// var key1 = configurationRoot.GetSection("section1").GetSection("key1").Value; // lấy nội dung
// var data1 = configurationRoot.GetSection("MyServiceOptions").GetSection("data1").Value;
// Console.WriteLine(key1);
// Console.WriteLine(data1);
var sectionMyServiceOptions = configurationRoot.GetSection("MyServiceOptions");





var services = new ServiceCollection();
services.AddSingleton<MyService>();
services.Configure<MyServiceOptions>(sectionMyServiceOptions);
var provider = services.BuildServiceProvider();
var myservice = provider.GetService<MyService>();
myservice.PrintData();
// ClassA
// IClassC, ClassC, ClassC1
// IClassB, ClassB, ClassB1, ClassB2

services.AddSingleton<ClassA, ClassA>(); // đăng kí dịch vụ ClassA và khi triển khai thì triển khai ClassA
services.AddSingleton<IClassB>(CreateB2); // dùng factory thay vì delegate bằng cách tạo phương thức ở dưới
//     (provider) =>
//     {
//         var b2 = new ClassB2(provider.GetService<IClassC>(), "Thực hiện trong ClassB2" );
//         return b2;
//     }
    
// );
services.AddSingleton<IClassC, ClassC>();
services.AddSingleton<string, string>();


// var provider = services.BuildServiceProvider();

ClassA a = provider.GetService<ClassA>();
a.ActionA();

static IClassB  CreateB2(IServiceProvider provider) 
{
    {
        var b2 = new ClassB2(provider.GetService<IClassC>(), "Thực hiện trong ClassB2" );
        return b2;
    }
    
}; // đây là tạo factory thay vì tạo delegate
class ClassB2 : IClassB
{
    IClassC c_dependency;
    string message;
    public ClassB2(IClassC classc, string mgs)
    {
        c_dependency = classc;
        message = mgs;
        Console.WriteLine("ClassB2 is created");
    }
    public void ActionB()
    {
        Console.WriteLine(message);
        c_dependency.ActionC();
    }
}
interface IClassB
{
    public void ActionB();
}

interface IClassC
{
    public void ActionC();
}
class ClassC : IClassC {
    public void ActionC() => Console.WriteLine("Action in ClassC");
}

class ClassB : IClassB {
    // Phụ thuộc của ClassB là ClassC
    IClassC c_dependency;

    public ClassB(IClassC classc) => c_dependency = classc;
    public void ActionB()
    {
        Console.WriteLine("Action in ClassB");
        c_dependency.ActionC();
    }
}

class ClassA {
    // Phụ thuộc của ClassA là ClassB
    IClassB b_dependency;

    public ClassA(IClassB classb) => b_dependency = classb;
    public void ActionA()
    {
        Console.WriteLine("Action in ClassA");
        b_dependency.ActionB();
    }
}



class ClassC1 : IClassC
{
    public ClassC1() => Console.WriteLine ("ClassC1 is created");
    public void ActionC()
    {
        Console.WriteLine("Action in C1");
    }
}

class ClassB1 : IClassB
{
    IClassC c_dependency;
    public ClassB1(IClassC classc)
    {
        c_dependency = classc;
        Console.WriteLine("ClassB1 is created");
    }
    public void ActionB()
    {
        Console.WriteLine("Action in B1");
        c_dependency.ActionC();
    }
}

public class MyService
{
    public string data1 {set;get;}
    public int data2 {set;get;}
    public MyService(IOptions<MyServiceOptions> options) // cách khai báo chèn dữ liệu MyServicOptions và MyService
    {
        var _options = options.Value;
        data1 = _options.data1;
        data2 = _options.data2;
    }
    public void PrintData() => Console.WriteLine($"{data1} / {data2}");
}

public class MyServiceOptions
{
     public string data1 {set;get;}
    public int data2 {set;get;}
}