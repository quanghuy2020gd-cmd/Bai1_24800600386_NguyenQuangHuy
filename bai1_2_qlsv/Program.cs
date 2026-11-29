using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab01_02
{
    public class Student
    {
        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public Student(string maSo, string hoTen, string khoa,
                       double diemTB, string? soDienThoai)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public override string ToString()
        {
            return $"{MaSo} - {HoTen} - {Khoa} - Diem TB: {DiemTB:0.0} - " +
                   $"{(string.IsNullOrWhiteSpace(SoDienThoai) ? "Chua cap nhat" : SoDienThoai)}";
        }
    }

    internal class Program
    {
        static List<Student> danhSach = new List<Student>();

        void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            bool tiepTuc = true;

            while (tiepTuc)
            {
                Console.WriteLine("\n===== QUAN LY SINH VIEN =====");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Xuat danh sach sinh vien");
                Console.WriteLine("3. Tim kiem sinh vien theo ho ten");
                Console.WriteLine("4. Loc sinh vien theo khoa");
                Console.WriteLine("5. Sap xep theo diem trung binh (giam dan)");
                Console.WriteLine("6. Thong ke theo khoa");
                Console.WriteLine("0. Thoat");

                Console.Write("Chon chuc nang: ");
                string? luaChon = Console.ReadLine();

                switch (luaChon)
                {
                    case "1":
                        ThemSinhVien();
                        break;

                    case "2":
                        XuatDanhSach(danhSach);
                        break;

                    case "3":
                        TimKiemTheoHoTen();
                        break;

                    case "4":
                        LocTheoKhoa();
                        break;

                    case "5":
                        SapXepTheoDiemTB();
                        break;

                    case "6":
                        ThongKeTheoKhoa();
                        break;

                    case "0":
                        tiepTuc = false;
                        Console.WriteLine("Da thoat chuong trinh!");
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }

                if (tiepTuc)
                {
                    Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                    Console.ReadKey();
                }
            }
        }
        void ThemSinhVien()
        {
            Console.WriteLine("\n--- THEM SINH VIEN ---");

            Console.Write("Ma so: ");
            string maSo = Console.ReadLine() ?? "";

            Console.Write("Ho ten: ");
            string hoTen = Console.ReadLine() ?? "";

            Console.Write("Khoa: ");
            string khoa = Console.ReadLine() ?? "";

            double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

            Console.Write("So dien thoai (co the bo trong): ");
            string? sdtInput = Console.ReadLine();

            string? soDienThoai =
                string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput;

            danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));

            Console.WriteLine("Them thanh cong!");
        }


        double NhapSoThuc(string thongBao, double min, double max)
        {
            double giaTri;

            while (true)
            {
                Console.Write(thongBao);

                if (double.TryParse(Console.ReadLine(), out giaTri)
                    && giaTri >= min && giaTri <= max)
                {
                    return giaTri;
                }

                Console.WriteLine("Gia tri khong hop le! Vui long nhap lai.");
            }
        }


        void XuatDanhSach(IEnumerable<Student> ds)
        {
            Console.WriteLine("\n--- DANH SACH SINH VIEN ---");

            if (!ds.Any())
            {
                Console.WriteLine("Khong co du lieu!");
                return;
            }

            foreach (var sv in ds)
            {
                Console.WriteLine(sv);
            }
        }


        void TimKiemTheoHoTen()
        {
            Console.Write("\nNhap ten can tim: ");
            string tuKhoa = Console.ReadLine() ?? "";

            var ketQua = danhSach.Where(sv =>
                sv.HoTen.Contains(tuKhoa,
                StringComparison.OrdinalIgnoreCase)).ToList();

            if (!ketQua.Any())
            {
                Console.WriteLine("Khong tim thay sinh vien!");
            }
            else
            {
                XuatDanhSach(ketQua);
            }
        }


        void LocTheoKhoa()
        {
            Console.Write("\nNhap khoa can loc: ");
            string khoa = Console.ReadLine() ?? "";

            var ketQua = danhSach.Where(sv =>
                sv.Khoa.Equals(khoa,
                StringComparison.OrdinalIgnoreCase)).ToList();

            if (!ketQua.Any())
            {
                Console.WriteLine("Khong co sinh vien thuoc khoa nay!");
            }
            else
            {
                XuatDanhSach(ketQua);
            }
        }


        void SapXepTheoDiemTB()
        {
            Console.WriteLine("\n--- SAP XEP THEO DIEM TRUNG BINH ---");

            var ketQua = danhSach
                .OrderByDescending(sv => sv.DiemTB)
                .ToList();
            XuatDanhSach(ketQua);
        }


        void ThongKeTheoKhoa()
        {
            Console.WriteLine("\n--- THONG KE THEO KHOA ---");

            if (!danhSach.Any())
            {
                Console.WriteLine("Khong co du lieu!");
                return;
            }

            var thongKe = danhSach.GroupBy(sv => sv.Khoa);

            foreach (var nhom in thongKe)
            {
                int soLuong = nhom.Count();

                double diemTrungBinh = nhom.Average(sv => sv.DiemTB);

                Console.WriteLine("\nKhoa: " + nhom.Key);
                Console.WriteLine("So luong sinh vien: " + soLuong);
                Console.WriteLine("Diem trung binh: " + diemTrungBinh.ToString("0.00"));
            }
        }
    }
}