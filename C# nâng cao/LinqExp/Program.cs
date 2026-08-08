// LINQ (Language Integarted Query) khá tương tự SQL
// Ngôn ngữ truy vấn tích hợp dùng câu lệnh lấy dữ liệu từ các nguồn khác nhau
// Nguồn dữ liệu: IEnumerable và IEnumerable<T> (Array, List, Stack, Queue,...)
//                XML, SQL

using System.Runtime.CompilerServices;

var brands = new List<Brand>() {
    new Brand{ID = 1, Name = "Công ty AAA"},
    new Brand{ID = 2, Name = "Công ty BBB"},
    new Brand{ID = 4, Name = "Công ty CCC"},
};

var products = new List<Product>()
{
    new Product(1, "Bàn trà",    400, new string[] {"Xám", "Xanh"},         2),
    new Product(2, "Tranh treo", 400, new string[] {"Vàng", "Xanh"},        1),
    new Product(3, "Đèn trùm",   500, new string[] {"Trắng"},               3),
    new Product(4, "Bàn học",    200, new string[] {"Trắng", "Xanh"},       1),
    new Product(5, "Túi da",     300, new string[] {"Đỏ", "Đen", "Vàng"},   2),
    new Product(6, "Giường ngủ", 500, new string[] {"Trắng"},               2),
    new Product(7, "Tủ áo",      600, new string[] {"Trắng"},               3),
};
/*
cấu trúc :LINQ
1/ Xác định nguồn dữ liệu: from tenphantu in IEnumerables
(có thể sẽ có thêm biểu thức lọc dữ liệu: join, Where, orderby,... let tenbien = 1 bieu thuc)
2/ Lấy dữ liệu: select, groupby,...  */

var qr = from product in products // kết hợp 2 chuỗi pro and brand dựa trên Brand của pro và ID của brands
         join brand in brands on product.Brand equals brand.ID into t
         from b in t.DefaultIfEmpty() // có thì ghi ra ko thì null
         select new {
            Ten = product.Name,
            Gia = product.Price,
            Thuonghieu = (b != null)? b.Name : "Không có thương hiệu" // điều kiện b khác null thì lấy ko thì ghi ra
         };
qr.ToList().ForEach(o =>
{
    Console.WriteLine($"{o.Ten, 10} {o.Thuonghieu, 15} {o.Gia, 5}");
});






// truy vấn trả về các đối tượng
// GIA = giá sản phẩm 
// có thuộc tính CACSANPHAM có 1 nhóm gồm các sản phẩm có giá = GIA
// SoLuong cho bik cac SP có giá có bnhiu SP
/*
var qr = from p in products     
         group p by p.Price into gr
         orderby gr.Key
         let sl = "Số lượng là" + " " + gr.Count()
         select new
         {
             Gia = gr.Key,
             Cacsanpham = gr.ToList(),
             SoLuong = sl
         }; // sau khi group lưu vào 1 biến tạm là gr sắp xếp tăng dần sau khi sắp lấy gr ra
         
qr.ToList().ForEach(i =>
{
    Console.WriteLine(i.Gia);
    Console.WriteLine(i.SoLuong);
    i.Cacsanpham.ForEach(p => Console.WriteLine(p));
});
*/





// NHÓM SP THEO GIÁ
/*
var qr = from p in products     
         group p by p.Price into gr
         orderby gr.Key
         select gr; // sau khi group lưu vào 1 biến tạm là gr sắp xếp tăng dần sau khi sắp lấy gr ra
         
qr.ToList().ForEach(group =>
{
    Console.WriteLine(group.Key);
    group.ToList().ForEach(p => Console.WriteLine(p));
});
*/





/* VÍ DỤ LINQ 2
var qr = from product in products
         from color in product.Colors

         where product.Price <= 500 && color == "Xanh" // điều kiện
         orderby product.Price descending // sắp xếp

         select new
         {
             Ten = product.Name,
             Gia = product.Price,
             Mau = product.Colors
         };
qr.ToList().ForEach(item => {
    Console.WriteLine($"{item.Ten} {item.Gia} {string.Join(",", item.Mau)}");
    });
*/



    
/* Ví dụ LINQ 1
var qr = from a in products 
         select $"{a.Name} : {a.Price}"; // trả về các đối tượng đc tính toán dựa trên các đối tượng mà nó duyệt qua

var qr = from a in products // 1 ca1h khai báo khác
         select new
         {
             Ten = a.Name,
             Gia = a.Price,
             ABC = "sdasfadfad"
         };
qr.ToList().ForEach(name => Console.WriteLine(name));
/* như trên
foreach(var name in qr)
{
    Console.WriteLine(name);
}
*/


// Select
/*
var kq = products.Select(
    (p) =>
    {
        return p.Name + " (" + p.Price + ")"; // lấy ra thông số sản phẩm
    }
);

foreach(var item in kq)
{
    Console.WriteLine(item);
}
*/




// Where
/*
var kq = products.Where(
     (p) =>
     {
        return p.Name.Contains("tr"); // lấy ra các sản phẩm có tr
         
     }
);

foreach(var item in kq)
{
    Console.WriteLine(item);
}
*/




// SelectMany ~ giống Select nhưng dùng để rà soát chuỗi
/*
var kq = products.SelectMany(
    (p) =>
    {
        return p.Colors; // lấy ra thông số sản phẩm
    }
);

foreach(var item in kq)
{
    Console.WriteLine(item);
}
*/




// Min, Max, Sum, Average
/*
int [] number = {1, 2, 4, 6, 7, 8, 9, 10};
Console.WriteLine(number.Max());
Console.WriteLine(number.Where(n => n % 2 == 0).Max()); // lấy ra số chẳn lớn nhất
Console.WriteLine(number.Min());
Console.WriteLine(number.Sum());
Console.WriteLine(number.Where( i => i % 2 != 0).Sum()); // tổng các số lè
Console.WriteLine(number.Average());
Console.WriteLine(products.Min(p => p.Price)); // lấy giá nhỏ nhất
*/




// Join - kết hợp các nguồn dữ liệu để lấy ra sản phẩm phù hợp
// Join(nguồn muốn kết hợ, lấy tt từ gì trong nguồn gốc, kết hợp với thông tin gì trong nguồn phụ, trả về tt như nào delegate)
// hàm Join đơn giản string.Join(" - ", name);
/*
var kq = products.Join(brands, p => p.Brand, b => b.ID, (p, b) => {
    return new
    {
        Ten = p.Name,// hàm vô danh
        Thuonghieu = b.Name
    };
});

foreach(var item in kq)
{
    Console.WriteLine(item);
}
*/




// GroupJoin trả về nhóm từ các nguồn join
/*
var kq = brands.GroupJoin(products, b => b.ID, p => p.Brand, (b, p) =>
{
    return new
    {
        Thuonghieu = b.Name,
        Cacsanpham = p // này là 1 group nên ko làm đc như trên
    };
} );

foreach(var item in kq) // duyệt lần 1 qua các brands
{
    Console.WriteLine(item.Thuonghieu);
    foreach (var sp in item.Cacsanpham) // duyệt lần 2 qua group sp
    {
        Console.WriteLine(sp);
    }

};
*/



/*
// Take ~ lấy ra 1 số các sản phẩm đầu tiên
products.Take(3).ToList().ForEach( p => Console.WriteLine(p)); 
// lấy 3 sp đầu tiên, chuyển đổi thành list rùi duyệt từng phần từ và in ra
*/




// Skip ~ bỏ các n phần tử đầu và lấy các phần tử còn lại
//products.Skip(2).ToList().ForEach( p => Console.WriteLine(p)); 




// OrderBy - OrderByDescending
// products.OrderBy(p => p.Price).ToList().ForEach(p => Console.WriteLine(p)); // tăng dần giá



/*
// Reverse - đảo ngc thứ tự các phần tử
int [] numbers = {1, 2, 3, 4, 5, 6, 7, 8};
numbers.Reverse().ToList().ForEach(p => Console.WriteLine(p)); // đảo ngc
*/



/*
// GroupBy trả về 1 tập hợp mỗi phần tử là 1 nhóm theo 1 dữ liệu nào đó
var kq = products.GroupBy(p => p.Price);
foreach (var item in kq)
{
    Console.WriteLine(item.Key); // key là price theo định nghĩa của hàm groupby
    foreach (var sp in item)
    {
        Console.WriteLine(sp); // khá giống GroupJoin
    }
}
*/




/*
// Distinct - những phần tử có cùng giá trị thì chỉ giữ lại 1
// products.SelectMany(p => p.Colors).ToList().ForEach(p => Console.WriteLine(p));
products.SelectMany(p => p.Colors).Distinct().ToList().ForEach(p => Console.WriteLine(p));
*/




/*
// Single và SingleOrDefault nếu trong mảng có 1 phần tử thõa mãn điều kiện logic thì trả về phần tử đó
// nếu ko có hoặc có nhiều hơn 1 thì lỗi
// S và SD khác nhau ở chỗ SD khi ko tìm thấy ko phát sinh lỗi và trả về Null
var kq = products.SingleOrDefault(p => p.Price == 1000);
Console.WriteLine (kq);
*/



/*
// Any -  trả về true khi thỏa mãn 1 điều kiện logic nào đó
var p = products.Any(p => p.Price == 600); // kiễm tra xem có sp = 600 ko nếu có trả về True
// ko có False
Console.WriteLine(p);
*/



/*
// All như Any nhưng tất cả phải thỏa mãn 1 điều kiện
var p = products.All(p => p.Price >= 200); // kiễm tra xem tất cả sp >= 200 ko nếu có trả về True
// ko có False
Console.WriteLine(p);
*/



/*
// Count - đếm các sp
// var p = products.Count(); // đếm coi có bnhieu sp
var p = products.Count(p => p.Price >= 300 );
Console.WriteLine(p);
*/



/*
// In ra tên sp, tên thương hiệu, giá (300 - 400), sắp xếp giảm dần
products.Where(p => p.Price >= 300 && p.Price <= 400).OrderByDescending(p => p.Price)
        .Join(brands, p => p.Brand, b => b.ID, (sp, th) => // (nguồn mún kết nối, kết từ đâu trong nguồn chính, kết nối với gì ở nguồn phụ, delegate)
        {
            return new
            {
                TenSP = sp.Name,
                TenTH = th.Name,
                Gia = sp.Price
            };
        }).ToList()
        .ForEach(info =>
        {
            Console.WriteLine($"{info.TenSP, 15} {info.TenSP, 15}, {info.Gia, 5}");
        }); 
*/




/*
// Lấy ra sản phẩm có giá 400
var query = from p in products where p.Price == 400 select p;
//          từ p trong products tìm các p có giá 400 lấy ra sản phẩm p; 
foreach (var q in query)
{
    Console.WriteLine(q);
}
*/


// Product p = new Product(1, "Abc", 1000, new string[] {"Xanh","Đỏ"}, 2); 
// Console.WriteLine(p.ToString()); // gọi PT ToString để convert thành chuỗi
// // nhưng ToString đc gọi tự động nên hoàn toàn có thể bỏ 


public class  Brand {
    public string Name {set; get;}
    public int ID {set; get;}
}



public class Product
{
    public int ID {set; get;}
    public string Name {set; get;}         // tên
    public double Price {set; get;}        // giá
    public string[] Colors {set; get;}     // các màu sắc
    public int Brand {set; get;}           // ID Nhãn hiệu, hãng
    public Product(int id, string name, double price, string[] colors, int brand)
    {
        ID = id; Name = name; Price = price; Colors = colors; Brand = brand;
    }
    // Lấy chuỗi thông tin sản phẳm gồm ID, Name, Price
    override public string ToString()
       => $"{ID,3} {Name, 12} {Price, 5} {Brand, 2} {string.Join(",", Colors)}"; 
       // {ID,3} chèn vào 3 khoảng trống trc ID - Mỗi màu cách nhau = ,

}