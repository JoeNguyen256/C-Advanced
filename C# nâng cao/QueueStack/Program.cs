// using System.Runtime.CompilerServices;
// Queue thêm cuối bớt đầu
/*
Queue<string> cachoso = new Queue<string>(); // khai báo Queue<kiểu>

cachoso.Enqueue("Ho so 1"); // đưa item vào Queu
cachoso.Enqueue("Ho so 2");
cachoso.Enqueue("Ho so 3");

foreach(var hs in cachoso)
{
    Console.WriteLine(hs);
}

var hoso = cachoso.Dequeue(); // loại bỏ đi phần tử đầu tiên của danh sách
Console.WriteLine($"Loại bỏ hồ sơ: {hoso} - Còn lại {cachoso.Count} hồ sơ");
*/



// Stack vào sau ra trc
/*
Stack<string> hanghoa = new Stack<string>(); // khai báo stack 
hanghoa.Push("mặt hàng 1"); // thêm phần tử vào stack
hanghoa.Push("mặt hàng 2");
hanghoa.Push("mặt hàng 3");

var mathang = hanghoa.Pop(); // loại phần tử đỉnh stack ~ phần tử cuối cùng đc đưa vào
Console.WriteLine($"Bóc dở: {mathang} - còn lại {hanghoa.Count} mặt hàng");
*/



//LinkedList - mỗi phần từ có Node có kiểu LinkedListNode
/*
LinkedList<string> cacbaihoc = new LinkedList<string>();
var bh1 = cacbaihoc.AddFirst("bài học 1"); // add vào đầu
var bh3 = cacbaihoc.AddLast("bài học 3"); // add vào cuối
LinkedListNode<string> bh2 = cacbaihoc.AddAfter(bh1,"bài học 2"); // add vào sau 1 node (bh1)
// khai báo tường minh khi ko mún dùng var
LinkedListNode<string> bh4 = cacbaihoc.AddLast("bài học 4");
LinkedListNode<string> bh5 = cacbaihoc.AddLast("bài học 5");

foreach (var data in cacbaihoc)
{
    Console.WriteLine(data);
}

Console.WriteLine("-------------------");

var node = bh2;
Console.WriteLine(node.Value);
node = node.Next; // in ra node phía sau bh2 là bh3
Console.WriteLine(node.Value);
node = node.Next; // in ra node phía sau bh3 là bh4
Console.WriteLine(node.Value);

Console.WriteLine("-------------------");

var node1 = bh3;
Console.WriteLine(node1.Value);
node1 = node1.Previous; // in ra node phía trc 
Console.WriteLine(node1.Value);
node1 = node1.Previous; // in ra node phía trc 
Console.WriteLine(node1.Value);

Console.WriteLine("-------------------");

var node2 = cacbaihoc.Last; // nút cúi cùng
while (node2 != null)
{
    Console.WriteLine(node2.Value);
    node2 = node2.Previous; // ko có câu này lặp vô tận
} // vòng lặp miễn là node khác null thì sẽ típ tục ghi ra giá trị node
*/



// Dictionary<key,value> ~ SortedList
// áp dụng cho tệp dữ liệu lớn
/*
class Sodem
{
public static void testDic()
{
    // Khởi tạo với 2 phần tử
    Dictionary<string, int> sodem = new Dictionary<string, int>()
    {
      ["one"] = 1,
      ["tow"] = 2,
    };
    // Thêm hoặc cập nhật
    sodem["three"] = 3;
    sodem.Add("four", 4); // như trên


    var keys = sodem.Keys;
    foreach (var k in keys)
    {
        var value = sodem[k];
        Console.WriteLine($"{k} = {value}");
    }

    foreach(KeyValuePair<string, int> item in sodem) // như trên
        {
            Console.WriteLine($"{item.Key} : {item.Value}");
        }

}
}
// one = 1
// two = 2
// three = 3
*/




// HashSet - chứa tập hợp các phần tư ko đc trùng nhau về giá trị
HashSet<int> set1 =  new HashSet<int>() {1, 2, 3, 5, 6, 7};
HashSet<int> set2 =  new HashSet<int>() {8, 9, 1, 2, 7, 10};
// set1.Add(11); // thêm phần tử
// set1.Remove(7); // xóa phần tử
// set1.UnionWith(set2); // set1 sẽ chứa cả phần tử set 2, đương nhiên các phần tử phải khác nhau
// foreach (var item in set1)
// {
//     Console.WriteLine(item);
// }

// Console.WriteLine("--------------------");

set1.IntersectWith(set2); // giữ lại các phần tử giống nhau của cả 2 tập hợp
foreach (var item1 in set1)
{
    Console.WriteLine(item1);
}

