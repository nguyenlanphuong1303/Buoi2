using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    // get cho phep lay gia tri, init cho phep gan gia tri chi 1 laanf trong khoi tao doi tuong
    public int Id { get; init; }
    public string Name { get; init; } 
    public int Age { get; init; }
 // $cho phép chèn biến vào chuỗi 
    public override string ToString() => $"Id={Id}, Name={Name}, Age={Age}";

//    public override string ToString()
//{
//    return "Id=" + Id + ", Name=" + Name + ", Age=" + Age;
//}

}

class Program
{
    static void Main()
    {
        var students = new List<Student>
        {
            new() { Id = 1, Name = "Phương", Age = 15 },
            new() { Id = 2, Name = "An",   Age = 25 },
            new() { Id = 3, Name = "Mít",  Age = 18 },
            new() { Id = 4, Name = "tên", Age = 20 },
            new() { Id = 5, Name = "Thư", Age = 16 },
            new() { Id = 6, Name = "Phú", Age = 91 }
        };

        // a) In toàn bộ học sinh
        Console.WriteLine("a) all hoc sinh:");
        students.ForEach(s => Console.WriteLine(s));
        Console.WriteLine();

        // b) Học sinh tuổi từ 15 đến 18
        Console.WriteLine("b) Tu 15 - 18:");
        students.Where(s => s.Age >= 15 && s.Age <= 18)
                .ToList()
                .ForEach(Console.WriteLine);
        Console.WriteLine();

        // c) Học sinh tên bắt đầu bằng 'A'
        Console.WriteLine("c) hs co name begin 'A':");
        students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                .ToList()
                .ForEach(Console.WriteLine);
        Console.WriteLine();

        // d) Tổng tuổi tất cả học sinh
        Console.WriteLine($"d) sum age hs trong ds: {students.Sum(s => s.Age)}\n");

        // e) Học sinh lớn tuổi nhất
        var maxAge = students.Max(s => s.Age);
        Console.WriteLine($"e) hs co age lon nha (Age = {maxAge}):");
        students.Where(s => s.Age == maxAge)
                .ToList()
                .ForEach(Console.WriteLine);
        Console.WriteLine();

        // f) Sắp xếp theo tuổi tăng dần
        Console.WriteLine("f) age tang dan:");
        students.OrderBy(s => s.Age)
                .ToList()
                .ForEach(Console.WriteLine);

    }
}

