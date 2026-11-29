
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab01_03
{
    class Person
    {
        public string MaSo, HoTen, Khoa;

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }
    }

    class Student : Person
    {
        public double DiemTB;
        public string? SoDienThoai;

        public Student(string maSo, string hoTen, string khoa, double diemTB, string? sdt)
            : base(maSo, hoTen, khoa)
        {
            DiemTB = diemTB;
            SoDienThoai = sdt;
        }

        public override string ToString()
        {
            return $"{MaSo} | {HoTen} | {Khoa} | {DiemTB} | {SoDienThoai ?? "Chua co"}";
        }
    }

    class Teacher : Person
    {
        public string ChuyenMon;

        public Teacher(string maSo, string hoTen, string khoa, string chuyenMon)
            : base(maSo, hoTen, khoa)
        {
            ChuyenMon = chuyenMon;
        }

        public override string ToString()
        {
            return $"{MaSo} | {HoTen} | {Khoa} | {ChuyenMon}";
        }
    }

    class Program
    {
        static List<Person> danhSach = new();
        static List<Student> dsSV = new();
        static List<Teacher> dsGV = new();

        static void Main()
        {
            int chon;
            do
            {
                Console.WriteLine("\n===== QUAN LY SINH VIEN VA GIANG VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Them giao vien");
                Console.WriteLine("3. Xuat danh sach sinh vien");
                Console.WriteLine("4. Xuat danh sach giao vien");
                Console.WriteLine("5. So luong tung danh sach");
                Console.WriteLine("6. Sinh vien khoa CNTT");
                Console.WriteLine("7. Giao vien chuyen mon Lap trinh");
                Console.WriteLine("8. Sinh vien diem cao nhat khoa CNTT");
                Console.WriteLine("9. Thong ke xep loai hoc luc");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    Console.WriteLine("Nhap sai!");
                    chon = -1;
                    continue;
                }

                switch (chon)
                {
                    case 1: ThemSV(); break;
                    case 2: ThemGV(); break;
                    case 3: Xuat(dsSV); break;
                    case 4: Xuat(dsGV); break;
                    case 5:
                        Console.WriteLine($"Sinh vien: {dsSV.Count}");
                        Console.WriteLine($"Giao vien: {dsGV.Count}");
                        break;
                    case 6:
                        Xuat(dsSV.Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase)));
                        break;
                    case 7:
                        Xuat(dsGV.Where(x => x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase)));
                        break;
                    case 8:
                        var sv = dsSV.Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
                        if (!sv.Any())
                            Console.WriteLine("Khong co sinh vien CNTT!");
                        else
                            Xuat(sv.Where(x => x.DiemTB == sv.Max(y => y.DiemTB)));
                        break;
                    case 9:
                        if (!dsSV.Any())
                            Console.WriteLine("Chua co sinh vien!");
                        else
                            foreach (var x in dsSV.GroupBy(x => XepLoai(x.DiemTB)))
                                Console.WriteLine($"{x.Key}: {x.Count()} sinh vien");
                        break;
                    case 0: Console.WriteLine("Da thoat!"); break;
                    default: Console.WriteLine("Chuc nang khong hop le!"); break;
                }
            } while (chon != 0);
        }

        static void ThemSV()
        {
            Console.Write("Ma so: ");
            string ma = Console.ReadLine() ?? "";
            if (danhSach.Any(x => x.MaSo == ma))
            {
                Console.WriteLine("Ma so da ton tai!");
                return;
            }

            Console.Write("Ho ten: ");
            string ten = Console.ReadLine() ?? "";
            Console.Write("Khoa: ");
            string khoa = Console.ReadLine() ?? "";

            double diem;
            while (true)
            {
                Console.Write("Diem TB: ");
                if (double.TryParse(Console.ReadLine(), out diem) && diem >= 0 && diem <= 10)
                    break;
                Console.WriteLine("Diem phai tu 0 den 10!");
            }

            Console.Write("So dien thoai: ");
            string? sdt = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(sdt)) sdt = null;

            Student sv = new(ma, ten, khoa, diem, sdt);
            dsSV.Add(sv);
            danhSach.Add(sv);
            Console.WriteLine("Them thanh cong!");
        }

        static void ThemGV()
        {
            Console.Write("Ma so: ");
            string ma = Console.ReadLine() ?? "";
            if (danhSach.Any(x => x.MaSo == ma))
            {
                Console.WriteLine("Ma so da ton tai!");
                return;
            }

            Console.Write("Ho ten: ");
            string ten = Console.ReadLine() ?? "";
            Console.Write("Khoa: ");
            string khoa = Console.ReadLine() ?? "";
            Console.Write("Chuyen mon: ");
            string cm = Console.ReadLine() ?? "";

            Teacher gv = new(ma, ten, khoa, cm);
            dsGV.Add(gv);
            danhSach.Add(gv);
            Console.WriteLine("Them thanh cong!");
        }

        static void Xuat<T>(IEnumerable<T> ds)
        {
            if (!ds.Any())
                Console.WriteLine("Danh sach trong!");
            else
                foreach (var x in ds)
                    Console.WriteLine(x);
        }

        static string XepLoai(double diem)
        {
            if (diem >= 9) return "Xuat sac";
            if (diem >= 8) return "Gioi";
            if (diem >= 6.5) return "Kha";
            if (diem >= 5) return "Trung binh";
            return "Yeu";
        }
    }
}
