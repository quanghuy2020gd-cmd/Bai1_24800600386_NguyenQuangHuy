Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Write("Ba số nguyên là: ");
int a = 0 , b = 0 , c = 0 ;

Console.Write("Nhập a: ");
a = int.Parse(Console.ReadLine());
Console.Write("Nhập b: ");
b = int.Parse(Console.ReadLine());
Console.Write("Nhập c: ");
c = int.Parse(Console.ReadLine());

int tong = a + b + c;
int tbc = tong / 3;
Console.WriteLine($"Tổng ba số nguyên là {tong}");
Console.WriteLine($"Trung bình cộng ba số là  {tbc}");
int max = a;
if (b > max)
    max = b;
if (c > max)
    max = c;
Console.WriteLine($"Số lớn nhát trong ba số là  {max}");