// List: biểu diễn tập hợp các phần tử cùng kiểu
// List<int> ds1 = new List<int>() {7, 8, 9, 5, 6, 9, 0, 1, 2}; // khởi tạo list, nếu mún add phần tử lun thì {}
/*
ds1.Add(1); // thêm số nguyên 1
ds1.Add(2);
ds1.AddRange(new int[] {3,4,5}); // thêm 1 mảng số
ds1.Insert(0, 10); // chèn vào vị trí 0
ds1.InsertRange(); // như AddRange
ds1.RemoveAt(2); // xóa đi phần tử ở vị trí 2
ds1.Remove(9); // xóa đi phần tử giá trị 9 ko phải vị trí
// lưu ý chỉ xóa phần tử đầu tiên nó gặp, những số 9 sau ko bị xóa
ds1.RemoveAll(); // xóa sạch các phần tử or ds1.Clear();
Console.WriteLine(ds1.Count); // đếm số phần tử trong list
Console.WriteLine(ds1[1]); // in ra phần tử có chỉ sô 1 (vị trí 2)
Console.WriteLine(ds1[ds1.Count - 1]); // vị trí cuối

foreach (var n in ds1 )
{
    Console.WriteLine(n);
}
List<string> ds2; 
*/


/*
var n = ds1.Find( // hàm tìm phân từ chẵn đầu tiên, mún tìm tất cả dùng FindAll
    (e) =>
    {
        return e % 2 == 0;
    }
);
Console.WriteLine(n);

var rs = ds1.FindAll( // tìm tất cả
    (e) =>
    {
        return e % 2 == 0;
    }
);

foreach (var a in rs) // rà rùi in ra
{
    Console.WriteLine(a);
}
*/


/*
List<Product> products = new List<Product>()
{
    new Product(){Name = "IphonX", Price = 1000, Origin = "China", ID = 1},
    new Product(){Name = "Samsung", Price = 900, Origin = "China", ID = 2},
    new Product(){Name = "Sony", Price = 1100, Origin = "Japan", ID = 3},
    new Product(){Name = "Nokia", Price = 800, Origin = "China", ID = 4},
};

foreach ( var sanpham in products)
{
Console.WriteLine($"{sanpham.Name} - {sanpham.Price} - {sanpham.Origin}");
};


// sắp xếp các phần tử
products.Sort( 
    (p1, p2) =>
    {
        // 0 p1 = p2
        // 1 p1 > p2
        // -1 pq < p2
        if (p1.Price == p2.Price) return 0;
        if (p1.Price < p2.Price) return 1;
        return -1;
    }
); // sắp xếp theo thứ thự giảm dầm
Console.WriteLine("--------------------");
foreach ( var sanpham in products)
{
Console.WriteLine($"{sanpham.Name} - {sanpham.Price} - {sanpham.Origin}");
};
*/

/*
var j = products.Find(  // tìm phần tử 1st xuất phát từ nhất bản
    (e) =>
    {
        return e.Origin == "Japan";
    }
);

if (j != null)
{
Console.WriteLine($"{j.Name} - {j.Price} - {j.ID}");
};

var n = products.FindAll( 
    (e) =>
    {
        return e.Price <= 900;
    }
);

foreach ( var sanpham in n)
{
Console.WriteLine($"{sanpham.Name} - {sanpham.Price} - {sanpham.ID} - {sanpham.Origin}");
};

var n = products.FindAll(
    (n) =>
    {
        return n.Name.StartsWith("S"); // tìm các sản phẩm bắt đầu từ s
    }
);

foreach ( var sanpham in n)
{
Console.WriteLine($"{sanpham.Name} - {sanpham.Price} - {sanpham.ID} - {sanpham.Origin}");
};
*/



// SortedList: khác list mỗi phần tử có key, mỗi key có giá trị
SortedList<string, Product> products = new SortedList<string, Product>(); // khởi tạo 
products["sanpham1"] = new Product() {Name = "Iphone", Price = 1000, Origin = "China"};
products["sanpham2"] = new Product() {Name = "Samsung", Price = 900, Origin = "China"};
// tạo phần tử [key]

products.Add("sanpham3", new Product() {Name = "Nokia", Price = 900, Origin = "China"});
// cách 2 dùng Add(key, sản phẩm)
var p = products["sanpham2"];
Console.WriteLine(p.Name); // cách đọc ra 1 sản phẩm

// var keys = products.Keys;
// var value = products.Values;

// foreach (var k in keys) // lấy sản phẩm bằng cách duyệt key
// {
//     var product = products[k];
//     Console.WriteLine($"Key {k} là {product.Name}"); 
// }

foreach (KeyValuePair<string, Product> item in products)
{
    var key = item.Key;
    var val = item.Value;
    Console.WriteLine($"Key {key} là sản phẩm {val.Name}");
} // cách 2 rà KeyValuePair<key,value>

products.Remove("sanpham1"); // xóa theo key
products.RemoveAt(0); // xóa theo vị trị chỉ số
products.Clear(); // xóa hết
class Product
{
    public string Name {set;get;}
    public double Price {set;get;}
    public int ID {set;get;}
    public string Origin {set;get;}
}


