using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapTimKiem
{
    // =========================================================================
    // BÀI TẬP 1: CHƯƠNG TRÌNH QUẢN LÝ DANH BẠ
    // =========================================================================
    public class NguoiDung
    {
        public string Ten { get; set; }
        public string SoDienThoai { get; set; }

        public NguoiDung(string ten, string soDienThoai)
        {
            Ten = ten;
            SoDienThoai = soDienThoai;
        }
    }

    public class QuanLyDanhBa
    {
        private List<NguoiDung> danhSach = new List<NguoiDung>();

        // Nhập danh sách người dùng từ bàn phím
        public void NhapDanhSach()
        {
            Console.Write("Nhập số lượng người dùng cần thêm: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Nhập thông tin người dùng thứ {i + 1}:");
                Console.Write("  + Tên người dùng: ");
                string ten = Console.ReadLine();
                Console.Write("  + Số điện thoại: ");
                string sdt = Console.ReadLine();
                ThemNguoiDung(new NguoiDung(ten, sdt));
            }
        }

        // Thêm người dùng vào danh bạ
        public void ThemNguoiDung(NguoiDung nd)
        {
            danhSach.Add(nd);
        }

        // Xóa người dùng khỏi danh bạ theo tên
        public bool XoaNguoiDung(string ten)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (string.Equals(danhSach[i].Ten, ten, StringComparison.OrdinalIgnoreCase))
                {
                    danhSach.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        // Tìm kiếm tuần tự theo tên hoặc số điện thoại
        public int TimKiemTuanTu(string tuKhoa)
        {
            for (int i = 0; i < danhSach.Count; i++)
            {
                if (string.Equals(danhSach[i].Ten, tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    danhSach[i].SoDienThoai == tuKhoa)
                {
                    return i;
                }
            }
            return -1;
        }

        // Sắp xếp danh sách theo tên người dùng (A -> Z) trước khi tìm kiếm nhị phân
        public void SapXepTheoTen()
        {
            int n = danhSach.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(danhSach[j].Ten, danhSach[j + 1].Ten, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        NguoiDung temp = danhSach[j];
                        danhSach[j] = danhSach[j + 1];
                        danhSach[j + 1] = temp;
                    }
                }
            }
        }

        // Tìm kiếm nhị phân theo tên người dùng (yêu cầu danh sách đã sắp xếp theo tên)
        public int TimKiemNhiPhanTheoTen(string tenCanTim)
        {
            int left = 0;
            int right = danhSach.Count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(danhSach[mid].Ten, tenCanTim, StringComparison.CurrentCultureIgnoreCase);

                if (cmp == 0)
                    return mid;
                else if (cmp < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        public NguoiDung LayTaiViTri(int index)
        {
            return (index >= 0 && index < danhSach.Count) ? danhSach[index] : null;
        }

        // Hiển thị danh sách người dùng
        public void HienThiDanhSach()
        {
            Console.WriteLine($"{"STT",-5} {"Tên người dùng",-22} {"Số điện thoại",-15}");
            Console.WriteLine(new string('-', 44));
            for (int i = 0; i < danhSach.Count; i++)
            {
                Console.WriteLine($"{i + 1,-5} {danhSach[i].Ten,-22} {danhSach[i].SoDienThoai,-15}");
            }
        }
    }

    // =========================================================================
    // BÀI TẬP 2: QUẢN LÝ SINH VIÊN BẰNG CÂY NHỊ PHÂN TÌM KIẾM (BST)
    // =========================================================================
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public double DiemTB { get; set; }

        public SinhVien(string maSV, string tenSV, double diemTB)
        {
            MaSV = maSV;
            TenSV = tenSV;
            DiemTB = diemTB;
        }
    }

    public class BSTNode
    {
        public SinhVien Data;
        public BSTNode Left;
        public BSTNode Right;

        public BSTNode(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    public class CayBSTSinhVien
    {
        public BSTNode Root { get; private set; }

        // Thêm sinh viên mới vào cây BST (khóa là MaSV)
        public void ThemSinhVien(SinhVien sv)
        {
            Root = ThemDeQuy(Root, sv);
        }

        private BSTNode ThemDeQuy(BSTNode node, SinhVien sv)
        {
            if (node == null) return new BSTNode(sv);

            int cmp = string.Compare(sv.MaSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
                node.Left = ThemDeQuy(node.Left, sv);
            else if (cmp > 0)
                node.Right = ThemDeQuy(node.Right, sv);
            else
                node.Data = sv; // Cập nhật nếu trùng mã SV

            return node;
        }

        // Tìm kiếm sinh viên theo mã sinh viên
        public SinhVien TimKiemSinhVien(string maSV)
        {
            BSTNode current = Root;
            while (current != null)
            {
                int cmp = string.Compare(maSV, current.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0)
                    return current.Data;
                else if (cmp < 0)
                    current = current.Left;
                else
                    current = current.Right;
            }
            return null;
        }

        // Xóa sinh viên khỏi cây BST dựa trên mã sinh viên (bảo toàn tính chất BST)
        public void XoaSinhVien(string maSV)
        {
            Root = XoaDeQuy(Root, maSV);
        }

        private BSTNode XoaDeQuy(BSTNode node, string maSV)
        {
            if (node == null) return null;

            int cmp = string.Compare(maSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
            {
                node.Left = XoaDeQuy(node.Left, maSV);
            }
            else if (cmp > 0)
            {
                node.Right = XoaDeQuy(node.Right, maSV);
            }
            else
            {
                // Trường hợp 1 & 2: Nút lá hoặc nút chỉ có 1 con
                if (node.Left == null) return node.Right;
                if (node.Right == null) return node.Left;

                // Trường hợp 3: Nút có đủ 2 con -> Tìm nút nhỏ nhất bên cây con phải thế mạng
                BSTNode minNode = TimNutNhoNhat(node.Right);
                node.Data = minNode.Data;
                node.Right = XoaDeQuy(node.Right, minNode.Data.MaSV);
            }
            return node;
        }

        private BSTNode TimNutNhoNhat(BSTNode node)
        {
            while (node.Left != null)
                node = node.Left;
            return node;
        }

        // Hiển thị danh sách sinh viên theo thứ tự mã sinh viên tăng dần (Duyệt trung thứ tự LNR)
        public void HienThiDanhSachTangDan()
        {
            Console.WriteLine($"{"Mã SV",-8} {"Tên sinh viên",-20} {"Điểm TB",8}");
            Console.WriteLine(new string('-', 38));
            DuyetLNR(Root);
        }

        private void DuyetLNR(BSTNode node)
        {
            if (node == null) return;
            DuyetLNR(node.Left);
            Console.WriteLine($"{node.Data.MaSV,-8} {node.Data.TenSV,-20} {node.Data.DiemTB,8:F2}");
            DuyetLNR(node.Right);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== KẾT QUẢ THỰC THI BÀI TẬP TÌM KIẾM (MỤC 8.9.2) ===\n");

            // -----------------------------------------------------------------
            // CHẠY KIỂM THỬ BÀI 1: QUẢN LÝ DANH BẠ
            // -----------------------------------------------------------------
            Console.WriteLine("==================== BÀI 1: QUẢN LÝ DANH BẠ ====================");
            QuanLyDanhBa danhBa = new QuanLyDanhBa();
            danhBa.ThemNguoiDung(new NguoiDung("Nguyễn Văn An", "0912345678"));
            danhBa.ThemNguoiDung(new NguoiDung("Lê Thị Bình", "0987654321"));
            danhBa.ThemNguoiDung(new NguoiDung("Trần Hoàng Cường", "0905112233"));
            danhBa.ThemNguoiDung(new NguoiDung("Phạm Minh Dũng", "0934556677"));

            Console.WriteLine("--- 1. Danh bạ ban đầu ---");
            danhBa.HienThiDanhSach();
            Console.WriteLine();

            Console.WriteLine("--- 2. Thêm người dùng mới (Hoàng Thùy Linh - 0977889900) ---");
            danhBa.ThemNguoiDung(new NguoiDung("Hoàng Thùy Linh", "0977889900"));
            danhBa.HienThiDanhSach();
            Console.WriteLine();

            Console.WriteLine("--- 3. Tìm kiếm tuần tự theo SĐT '0905112233' ---");
            int idxTuanTu = danhBa.TimKiemTuanTu("0905112233");
            if (idxTuanTu != -1)
            {
                NguoiDung kq = danhBa.LayTaiViTri(idxTuanTu);
                Console.WriteLine($"Tìm thấy tại vị trí {idxTuanTu + 1}: {kq.Ten} - {kq.SoDienThoai}");
            }
            Console.WriteLine();

            Console.WriteLine("--- 4. Xóa người dùng 'Phạm Minh Dũng' ---");
            danhBa.XoaNguoiDung("Phạm Minh Dũng");
            danhBa.HienThiDanhSach();
            Console.WriteLine();

            Console.WriteLine("--- 5. Sắp xếp danh bạ theo tên (A -> Z) ---");
            danhBa.SapXepTheoTen();
            danhBa.HienThiDanhSach();
            Console.WriteLine();

            Console.WriteLine("--- 6. Tìm kiếm nhị phân theo tên ---");
            string tenTim1 = "Nguyễn Văn An";
            int idxNhiPhan1 = danhBa.TimKiemNhiPhanTheoTen(tenTim1);
            if (idxNhiPhan1 != -1)
            {
                NguoiDung kq = danhBa.LayTaiViTri(idxNhiPhan1);
                Console.WriteLine($"Tìm '{tenTim1}': Tìm thấy tại vị trí {idxNhiPhan1 + 1} ({kq.Ten} - {kq.SoDienThoai})");
            }

            string tenTim2 = "Vũ Văn Nam";
            int idxNhiPhan2 = danhBa.TimKiemNhiPhanTheoTen(tenTim2);
            if (idxNhiPhan2 == -1)
            {
                Console.WriteLine($"Tìm '{tenTim2}': Không tìm thấy trong danh bạ.");
            }
            Console.WriteLine();

            // -----------------------------------------------------------------
            // CHẠY KIỂM THỬ BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST
            // -----------------------------------------------------------------
            Console.WriteLine("============= BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST =============");
            CayBSTSinhVien bst = new CayBSTSinhVien();
            bst.ThemSinhVien(new SinhVien("SV03", "Lê Hoàng Cường", 8.80));
            bst.ThemSinhVien(new SinhVien("SV01", "Nguyễn Văn An", 8.00));
            bst.ThemSinhVien(new SinhVien("SV05", "Hoàng Thị Lan", 8.50));
            bst.ThemSinhVien(new SinhVien("SV02", "Trần Thị Bình", 7.20));
            bst.ThemSinhVien(new SinhVien("SV04", "Phạm Minh Dũng", 6.50));
            bst.ThemSinhVien(new SinhVien("SV06", "Đỗ Quang Huy", 9.10));

            Console.WriteLine("--- 1. Hiển thị danh sách sinh viên tăng dần theo Mã SV (Duyệt LNR) ---");
            bst.HienThiDanhSachTangDan();
            Console.WriteLine();

            Console.WriteLine("--- 2. Tìm kiếm sinh viên theo Mã SV ---");
            SinhVien svTim1 = bst.TimKiemSinhVien("SV04");
            Console.WriteLine(svTim1 != null
                ? $"Tìm 'SV04': Tìm thấy -> {svTim1.MaSV} | {svTim1.TenSV} | ĐTB: {svTim1.DiemTB:F2}"
                : "Tìm 'SV04': Không tìm thấy.");

            SinhVien svTim2 = bst.TimKiemSinhVien("SV99");
            Console.WriteLine(svTim2 != null
                ? $"Tìm 'SV99': Tìm thấy -> {svTim2.MaSV} | {svTim2.TenSV} | ĐTB: {svTim2.DiemTB:F2}"
                : "Tìm 'SV99': Không tìm thấy sinh viên trong cây BST.");
            Console.WriteLine();

            Console.WriteLine("--- 3. Xóa sinh viên 'SV03' (nút gốc có 2 con) & kiểm tra tính chất BST ---");
            bst.XoaSinhVien("SV03");
            bst.HienThiDanhSachTangDan();
        }
    }
}