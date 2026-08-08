CountNumber c1 = new CountNumber();
CountNumber c2 = new CountNumber();
CountNumber c3 = new CountNumber();
c1.Count(); // lệnh này biến number thành giá trị của lớp CountNubmer
c2.Count(); // +1 vào số lần truy cập
c3.Count();
CountNumber.Info();
Console.WriteLine(CountNumber.number);

Student s = new Student("Hoàng Thị Kiều Nhân Điên");
// s.name() = "Nguyễn Minh Khoa"; // lỗi vì nó chỉ đọc chứ ko đc gán
Console.WriteLine(s.name);

Vector v1 = new Vector(3, 5);
// phép cộng 2 vector: (x1 , y1) + (x2, y2) = (x1 + x2, y1 + y2)
Vector v2 = new Vector(1,1);
var v3 = v1 + v2;
v1.InFo();
v2.InFo();
v3.InFo();

var v4 = v1 + 10;
v1.InFo();
v4.InFo();

Vector v = new Vector(2, 3);
// cta mong mún v[0] ~ x, v[1] ~ y truy cập bằng số
// v [toadox] ~ x, v [toadoy] ~ y truy cập bằng string
v[0] = 5;
v[1] = 6;
v.InFo();

v["toadox"] = 8;
v["toadoy"] = 6;
v.InFo();

class CountNumber
{
    public static int number = 0; // static mặc định ko thuộc class 
    public static void Info()
    {
        Console.WriteLine($"Số lần truy cập:" + number);
    }
    public void Count()
    {
        number++;
        // CountNumber.number++; // như trên, nếu dùng this sẽ lỗi vì ko thuộc class
    }
}

class Student
{
    public readonly string name = "Nguyễn Minh Khoa"; // chỉ đọc,gán khi khai báo thì đc
    public Student(string _name)
    {
        this.name = _name;
    }
}

class Vector
{
    double x;
    double y;
    public Vector(double _x, double _y)
    {
        x = _x;
        y = _y;
    }
    public void InFo()
    {
        Console.WriteLine($"Tọa độ {x} = {x}, Tọa độ {y} = {y}"); 
    }
    public static Vector operator+(Vector v1, Vector v2) // quá tải toán tử
    // phải là static và dùng operator+ (-,*,/,%,++)
    {
        return new Vector(v1.x + v2.x, v1.y + v2.y); 
    }

    public static Vector operator+(Vector v1, double value) // quá tải toán tử
    // phải là static và dùng operator+ (-,*,/,%,++)
    {
        return new Vector(v1.x + value, v1.y + value); 
    }

    // khai báo indexer
    public double this [int i]
    {
        set
        {
            switch (i)
            {
                case 0:
                x = value;
                break;
                case 1:
                y = value;
                break;
                default:
                throw new Exception("Chỉ số bị sai");
            }
        }
        get
        {
            switch(i)
            {
            case 0:
                return x; // return và default thì ko cần break
                case 1:
                return y;
                default:
                throw new Exception("Chỉ số bị sai");
            }
        }
    }

    public double this [string s]
    {
        set
        {
            switch (s)
            {
                case "toadox":
                x = value;
                break;
                case "toadoy":
                y = value;
                break;
                default:
                throw new Exception("Chỉ số bị sai");
            }
        }
        get
        {
            switch(s)
            {
                case "toadox":
                return x;
                case "toadoy":
                return y;
                default:
                throw new Exception("Chỉ số bị sai");
            }
        }
    }
}