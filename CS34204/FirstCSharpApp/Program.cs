
//Main C# Application
Console.Clear();
Console.WriteLine("Welcome to my first C# application!");
strline("-", 30);
Console.WriteLine("โปรแกรมแนะนำตัวเอง");
Console.Write("โปรดกรอกชื่อของคุณ: ");
String name = Console.ReadLine();
Console.WriteLine("สวัสดี, " + name + "!");
strline("-", 30);
Console.WriteLine("ขอบคุณที่ใช้โปรแกรมของฉัน!");

//ทดสอบสร้าง Function
void strline(String StrInput, int n) //Function ชื่อ strline รับค่า String และจำนวนเต็ม n
{
    String StrOutput = ""; //สร้างตัวแปร StrOutput เพื่อเก็บผลลัพธ์
    for (int i = 0; i < n; i++) //วนลูป for ให้ i = 0 เมื่อ i < n ให้เพิ่มค่า i ทีละ 1
    {
        StrOutput += StrInput; //นนำค่า StrInput มาต่อกับ StrOutput
    }
    Console.WriteLine(StrOutput);
}