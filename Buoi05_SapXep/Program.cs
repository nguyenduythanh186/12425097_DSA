using System;
using System.Text;

namespace BaiTapSapXep
{
    // Bước 1: Khai báo cấu trúc dữ liệu sinh viên
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public double DiemMon1 { get; set; }
        public double DiemMon2 { get; set; }
        public double DiemMon3 { get; set; }

        public double DiemTB
        {
            get { return (DiemMon1 + DiemMon2 + DiemMon3) / 3.0; }
        }

        public SinhVien(string maSV, string hoTen, double m1, double m2, double m3)
        {
            MaSV = maSV;
            HoTen = hoTen;
            DiemMon1 = m1;
            DiemMon2 = m2;
            DiemMon3 = m3;
        }
    }

    public class QuanLySapXep
    {
        // Tạo danh sách sinh viên mẫu để kiểm thử
        public static SinhVien[] TaoDanhSachMau()
        {
            return new SinhVien[]
            {
                new SinhVien("SV01", "Nguyễn Văn An", 7.5, 8.0, 8.5),
                new SinhVien("SV02", "Trần Thị Bình", 6.0, 6.5, 7.0),
                new SinhVien("SV03", "Lê Hoàng Cường", 9.0, 8.5, 9.5),
                new SinhVien("SV04", "Phạm Minh Dũng", 5.5, 6.0, 6.5),
                new SinhVien("SV05", "Hoàng Thị Lan", 8.5, 8.0, 9.0)
            };
        }

        // Hiển thị danh sách sinh viên
        public static void HienThiDanhSach(SinhVien[] ds)
        {
            Console.WriteLine($"{"Mã SV",-8} {"Họ tên",-18} {"Môn 1",7} {"Môn 2",7} {"Môn 3",7} {"ĐTB",7}");
            Console.WriteLine(new string('-', 59));
            foreach (var sv in ds)
            {
                Console.WriteLine($"{sv.MaSV,-8} {sv.HoTen,-18} {sv.DiemMon1,7:F2} {sv.DiemMon2,7:F2} {sv.DiemMon3,7:F2} {sv.DiemTB,7:F2}");
            }
        }

        // Bài tập 1: Sắp xếp điểm trung bình của sinh viên từ cao xuống thấp (Selection Sort)
        public static void SapXepTheoDiemTBGiamDan(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[j].DiemTB > ds[maxIdx].DiemTB)
                    {
                        maxIdx = j;
                    }
                }
                if (maxIdx != i)
                {
                    SinhVien temp = ds[i];
                    ds[i] = ds[maxIdx];
                    ds[maxIdx] = temp;
                }
            }
        }

        // Bài tập 2: Sắp xếp theo họ tên của sinh viên từ A -> Z (Bubble Sort)
        public static void SapXepTheoHoTenTangDan(SinhVien[] ds)
        {
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(ds[j].HoTen, ds[j + 1].HoTen, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        SinhVien temp = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = temp;
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            SinhVien[] danhSach = QuanLySapXep.TaoDanhSachMau();

            Console.WriteLine("=== KẾT QUẢ THỰC THI BÀI TẬP SẮP XẾP (MỤC 7.7.2) ===\n");

            Console.WriteLine("--- Danh sách sinh viên ban đầu ---");
            QuanLySapXep.HienThiDanhSach(danhSach);
            Console.WriteLine();

            // Bài 1
            Console.WriteLine("--- Bài 1: Sắp xếp điểm trung bình từ cao xuống thấp ---");
            QuanLySapXep.SapXepTheoDiemTBGiamDan(danhSach);
            QuanLySapXep.HienThiDanhSach(danhSach);
            Console.WriteLine();

            // Bài 2
            Console.WriteLine("--- Bài 2: Sắp xếp theo họ tên sinh viên (A -> Z) ---");
            QuanLySapXep.SapXepTheoHoTenTangDan(danhSach);
            QuanLySapXep.HienThiDanhSach(danhSach);
        }
    }
}