/*
publisher  - > class phát sự kiện
subcriber  - > class nhận sự kiện
*/
//publiser

using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

UserInput userInput = new UserInput();

Console.CancelKeyPress += (sender, e) => // hàm nhận diện thoát ứng dụng clt C
{
    Console.WriteLine();
    Console.WriteLine("Thoát ứng dụng");
};

userInput.sukiennhapso += (object sender, EventArgs e) =>
{
    Dulieunhap dulieunhap = (Dulieunhap)e;
        int i = dulieunhap.data;
  Console.WriteLine($"Bạn vừa nhập số: {i}");  
}; // lambda

TinhCan tinhcan = new TinhCan();
tinhcan.Sub(userInput); // nhận sự kiện từ userInput

BinhPhuong binhphuong = new BinhPhuong();
binhphuong.Sub(userInput);


userInput.Input();

public delegate void SuKienNhapSo(int x); // tạo delegate, nhưng ko cần vì đã có
// EventHandler

class Dulieunhap : EventArgs //  bắt buộc phải có class này để chứa dữ liệu của EventArgs
{
    public int data {set;get;}
    public Dulieunhap(int x) => data = x;
}
class UserInput
{
    // public event SuKienNhapSo sukiennhapso;  tạo thuộc tính, thêm event đễ tạo sự kiện
    // lúc này nó trở thành trường dữ liệu
    public event EventHandler sukiennhapso; // như trên
    // ~ delegate void KIEU(object? sender, EventArgs args)

    public void Input()
    {
        do
        {
        Console.Write("Nhập vào số nguyen");
        string s = Console.ReadLine(); // ng dùng nhập từ bàn phí,
        int i = Int32.Parse(s); // chuyển string sang int
        sukiennhapso?.Invoke(this, new Dulieunhap(i)); // nếu sukiennhapso ko null thì truyền vào i
        } // this xác định sender là chính Input()
        while (true); // vòng lặp vô tận
    }
}

// Subcriber
class  TinhCan
{
    public void Sub(UserInput input) // đăng ký sự kiện Sub(class tên biến  )
    {
        input.sukiennhapso += Can; // trong event ko đc gán chỉ có += và -=
    }

     // ~ delegate void KIEU(object? sender, EventArgs args)
    public void Can(object sender,EventArgs e)
    {
        Dulieunhap dulieunhap = (Dulieunhap)e;
        int i = dulieunhap.data;
        Console.WriteLine($"Căn bậc 2 của số {i}: {Math.Sqrt(i)}");
    }
}

class BinhPhuong
{
    public void Sub(UserInput input1)
    {
        input1.sukiennhapso += binhphuong;
    }
    public void binhphuong(object? sender,EventArgs e)
    {
        Dulieunhap dulieunhap = (Dulieunhap)e;
        int i = dulieunhap.data;
        Console.WriteLine($"Bình phương {i}: {i * i}");
    }
}

