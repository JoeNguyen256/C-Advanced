// dotnet add package packageName --version xxx 
// dotnet remove package packageName 
// dotnet restore - fix lỗi các package khi sử dụng hoặc tải về
// dotnet add tenduan.csproj reference thuvien.csproj
// dotnet add C:\Users\minhk\OneDrive\Desktop\usepackage\usepackage.csproj reference C:\Users\minhk\OneDrive\Desktop\Utils\Utils.csproj

using Newtonsoft.Json;
using XTLAB.Utils;
// string json = @"
// {
//     ""Name"" : ""Điện thoại Iphone"",
//     ""Expiry"" : "" 2021-1-30T00:00:00"",
//     ""Sizes"" :[""Large"", ""Small""]
// }"; // chuổi định dạng json

// var product = JsonConvert.DeserializeObject<Product>(json); // convert json thành đối tượng lớp product
// Console.WriteLine(product.Name);
// Console.WriteLine(product.Expiry.ToLongDateString()); // convert ngày tháng ra chuỗi để in



double a = 251654651654;
var kq = ConvertMoneyToText.NumberToText(a);
Console.WriteLine(kq);
ConvertMoneyToText.Hello();


// Product product = new Product();
// product.Name = "Apple";
// product.Expiry = new DateTime(2008, 12, 28);
// product.Sizes = new string[] { "Small" };

// string json = JsonConvert.SerializeObject(product);
// Console.WriteLine(json);
// // {
// //   "Name": "Apple",
// //   "Expiry": "2008-12-28T00:00:00",
// //   "Sizes": [
// //     "Small"
// //   ]
// // }

// class Product
// {
//     public string Name {set;get;}
//     public DateTime Expiry {set;get;}
//     public string[] Sizes {set;get;}
// }