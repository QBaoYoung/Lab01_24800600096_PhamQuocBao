Console.OutputEncoding= System.Text.Encoding.UTF8;   

int a = 0, b = 0, c = 0;
bool checkA, checkB, checkC;

do
{
    Console.Write("Nhập giá trị a:");
    checkA = int.TryParse(Console.ReadLine(), out a);
    Console.Write("Nhập giá trị b:");
    checkB = int.TryParse(Console.ReadLine(), out b);
    Console.Write("Nhập giá trị c:");
    checkC = int.TryParse(Console.ReadLine(), out c);
    if (!checkA || !checkB || !checkC)
    {
        Console.WriteLine("Vui lòng nhập lại!");
    }
} while (!checkA || !checkB || !checkC);

int TONG = a + b + c;
int TICH = a * b * c;
Console.WriteLine($"Tổng và Tích 3 số: {TONG}, {TICH} ");
float TBC = (float)TONG / 3;
Console.WriteLine($"Trung bình cộng 3 sô: {TBC}");

int max = a;
if (max < b)
    max = b;
if (max < c)
    max = c;
int min = a;
if (min > b) min = b;
if (min > c) min = c;

Console.WriteLine($"Max và Min: {max} {min} ");
