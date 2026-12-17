using System;
using System.Globalization;

namespace ParkingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo("en-US");
            const decimal MotorcycleRate = 10m;
            const decimal CarRate = 20m;
            const decimal MediumDiscount = 0.10m;
            const decimal HighDiscount = 0.20m;
            Console.WriteLine("Parking Assignment Starter");
            // TODO 1: สร้างเมนูและวนซ้ำ
            string choiceInput = "";
            do
            {
                Console.WriteLine("=== Parking Fee ===");
                Console.WriteLine("1. Calculate parking fees");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");
                choiceInput = Console.ReadLine();

                // TODO 2: ตรวจสอบตัวเลือกและจำนวนรถ
                switch (choiceInput)
                {
                    case "1":
                        int motorcycleCount = 0;
                        int carCount = 0;
                        decimal totalRevenue = 0m;

                        int vehicleCount = 0;
                        bool isVehicleCountValid = false;
                        while (isVehicleCountValid == false || vehicleCount < 1 || vehicleCount > 20)
                        {
                            Console.Write("Vehicle count: ");
                            string countInput = Console.ReadLine();
                            isVehicleCountValid = int.TryParse(countInput, out vehicleCount);

                            if (isVehicleCountValid == false || vehicleCount < 1 || vehicleCount > 20)
                            {
                                Console.WriteLine("Invalid input.");
                            }
                        }

                        // TODO 3: วนรับประเภทรถและชั่วโมง
                        for (int i = 1; i <= vehicleCount; i++)
                        {
                            int vehicleType = 0;
                            bool isTypeValid = false;
                            while (isTypeValid == false || (vehicleType != 1 && vehicleType != 2))
                            {
                                Console.Write($"Vehicle {i} type (1/2): ");
                                string typeInput = Console.ReadLine();
                                isTypeValid = int.TryParse(typeInput, out vehicleType);

                                if (isTypeValid == false || (vehicleType != 1 && vehicleType != 2))
                                {
                                    Console.WriteLine("Invalid input.");
                                }
                            }

                            int hours = 0;
                            bool isHoursValid = false;
                            while (isHoursValid == false || hours < 1 || hours > 24)
                            {
                                Console.Write("Hours: ");
                                string hoursInput = Console.ReadLine();
                                isHoursValid = int.TryParse(hoursInput, out hours);

                                if (isHoursValid == false || hours < 1 || hours > 24)
                                {
                                    Console.WriteLine("Invalid input.");
                                }
                            }

                            // TODO 4: เลือกอัตราและส่วนลด
                            decimal ratePerHour = 0m;
                            switch (vehicleType)
                            {
                                case 1:
                                    ratePerHour = MotorcycleRate;
                                    motorcycleCount++;
                                    break;
                                case 2:
                                    ratePerHour = CarRate;
                                    carCount++;
                                    break;
                            }

                            decimal discountRate = 0m;
                            if (hours <= 4)
                            {
                                discountRate = 0m;
                            }
                            else if (hours <= 9)
                            {
                                discountRate = MediumDiscount;
                            }
                            else
                            {
                                discountRate = HighDiscount;
                            }

                            // TODO 5: คำนวณและสะสมผลรายคัน
                            decimal subtotal = hours * ratePerHour;
                            decimal discount = subtotal * discountRate;
                            decimal netFee = subtotal - discount;

                            totalRevenue = totalRevenue + netFee;

                            Console.WriteLine($"Fee: {netFee:N2} Baht");
                            Console.WriteLine();
                        }

                        // TODO 6: แสดงรายงานและกลับสู่เมนู
                        Console.WriteLine("=== Batch Summary ===");
                        Console.WriteLine($"Vehicles: {vehicleCount}");
                        Console.WriteLine($"Motorcycles: {motorcycleCount}");
                        Console.WriteLine($"Cars: {carCount}");
                        Console.WriteLine($"Total revenue: {totalRevenue:N2} Baht");
                        Console.WriteLine();
                        break;

                    case "0":
                        Console.WriteLine("Goodbye.");
                        break;

                    default:
                        Console.WriteLine("Invalid input.");
                        Console.WriteLine();
                        break;
                }
            } while (choiceInput != "0");
        }
    }
}
