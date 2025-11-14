using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace Demo
    {
        class HelloWorld
        {
            static void Main()
            {
                // Bắt buộc để nhập & xuất tiếng Việt có dấu
                Console.InputEncoding = Encoding.UTF8;
                Console.OutputEncoding = Encoding.UTF8;

                Console.Write("Nhập họ tên: ");
                string hoTen = Console.ReadLine();

                Console.Write("Nhập tuổi: ");
                int tuoi = int.Parse(Console.ReadLine());

                Console.WriteLine("\n--- Thông tin vừa nhập ---");
                Console.WriteLine("Họ tên: " + hoTen);
                Console.WriteLine("Tuổi: " + tuoi);

                Console.ReadKey();
            }
        }
    }
