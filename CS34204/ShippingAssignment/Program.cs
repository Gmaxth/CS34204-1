using System;
using System.Globalization;

namespace ShippingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal MemberDiscount = 0.10m;
            const decimal DistanceRate = 0.50m;
            const decimal ExpressFee = 50m;

            // TODO 1: รับข้อมูลผู้ส่งและพัสดุ
            Console.Write("Sender name: ");
            string senderName = Console.ReadLine();

            Console.Write("Weight (kg): ");
            string weightText = Console.ReadLine();

            Console.Write("Distance (km): ");
            string distanceText = Console.ReadLine();

            Console.Write("Service (1 = Standard, 2 = Express): ");
            string serviceText = Console.ReadLine();

            Console.Write("Member (Y/N): ");
            string member = Console.ReadLine();

            // TODO 2: ตรวจสอบข้อมูล
            if (string.IsNullOrWhiteSpace(senderName))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            bool validWeight = decimal.TryParse(weightText, out decimal weight);
            if (validWeight == false || weight <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            bool validDistance = decimal.TryParse(distanceText, out decimal distance);
            if (validDistance == false || distance <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            bool validService = int.TryParse(serviceText, out int service);
            if (validService == false || (service != 1 && service != 2))
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            if (member != "Y" && member != "y" && member != "N" && member != "n")
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 3: คำนวณค่าจัดส่งพื้นฐาน
            decimal baseFee = 0m;
            if (weight <= 1)
            {
                baseFee = 35m;
            }
            else if (weight <= 5)
            {
                baseFee = 60m;
            }
            else if (weight <= 10)
            {
                baseFee = 100m;
            }
            else
            {
                baseFee = 150m;
            }

            // TODO 4: คำนวณค่าระยะทาง
            decimal distanceFee = distance * DistanceRate;

            // TODO 5: คำนวณค่าบริการเพิ่มเติม
            decimal extraFee = 0m;
            string serviceName = "Standard";
            if (service == 2)
            {
                extraFee = ExpressFee;
                serviceName = "Express";
            }

            decimal total = baseFee + distanceFee + extraFee;

            // TODO 6: คำนวณส่วนลดสมาชิก
            decimal discount = 0m;
            if (member == "Y" || member == "y")
            {
                discount = total * MemberDiscount;
            }

            // TODO 7: คำนวณภาษีและยอดสุทธิ
            decimal afterDiscount = total - discount;
            decimal vat = afterDiscount * VatRate;
            decimal netAmount = afterDiscount + vat;

            // TODO 8: แสดงผลลัพธ์
            Console.WriteLine();
            Console.WriteLine("=== Shipping Summary ===");
            Console.WriteLine($"Sender: {senderName}");
            Console.WriteLine($"Service: {serviceName}");
            Console.WriteLine($"Weight: {weight:N2} kg");
            Console.WriteLine($"Base fee: {baseFee:N2}");
            Console.WriteLine($"Distance fee: {distanceFee:N2}");
            Console.WriteLine($"Extra fee: {extraFee:N2}");
            Console.WriteLine($"Total: {total:N2}");
            Console.WriteLine($"Discount: {discount:N2}");
            Console.WriteLine($"VAT: {vat:N2}");
            Console.WriteLine($"Net amount: {netAmount:N2} Baht");
        }
    }
}
