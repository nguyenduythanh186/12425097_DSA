using System;
using System.Text;

namespace BaiTapCayNhiPhan
{
    // Định nghĩa cấu trúc một nút trên cây nhị phân
    public class Node
    {
        public int Data;
        public Node Left;
        public Node Right;

        public Node(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    public class CayNhiPhan
    {
        // Tạo cây nhị phân mẫu để kiểm thử:
        //         10
        //       /    \
        //      5      16
        //     / \    /  \
        //    3   8  12   20
        //       /
        //      7
        public static Node TaoCayMau()
        {
            Node root = new Node(10);
            root.Left = new Node(5);
            root.Right = new Node(16);

            root.Left.Left = new Node(3);
            root.Left.Right = new Node(8);
            root.Left.Right.Left = new Node(7);

            root.Right.Left = new Node(12);
            root.Right.Right = new Node(20);

            return root;
        }

        // Bài tập 1: Đếm số nút trên cây nhị phân
        public static int DemSoNut(Node root)
        {
            if (root == null) return 0;
            return 1 + DemSoNut(root.Left) + DemSoNut(root.Right);
        }

        // Bài tập 2: Tính tổng giá trị các nút trên cây nhị phân
        public static int TinhTongGiaTri(Node root)
        {
            if (root == null) return 0;
            return root.Data + TinhTongGiaTri(root.Left) + TinhTongGiaTri(root.Right);
        }

        // Bài tập 3: Hiển thị giá trị các nút trên cây nhị phân (duyệt NLR)
        public static void HienThiTatCaNut(Node root)
        {
            if (root == null) return;
            Console.Write(root.Data + " ");
            HienThiTatCaNut(root.Left);
            HienThiTatCaNut(root.Right);
        }

        // Bài tập 4: Hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân
        public static void HienThiNutChan(Node root)
        {
            if (root == null) return;
            if (root.Data % 2 == 0)
            {
                Console.Write(root.Data + " ");
            }
            HienThiNutChan(root.Left);
            HienThiNutChan(root.Right);
        }

        // Bài tập 5: Đếm số lượng nút có giá trị chẵn trên cây nhị phân
        public static int DemNutChan(Node root)
        {
            if (root == null) return 0;
            int dem = (root.Data % 2 == 0) ? 1 : 0;
            return dem + DemNutChan(root.Left) + DemNutChan(root.Right);
        }

        // Bài tập 6: Đếm số con của một nút trên cây nhị phân (trả về 0, 1 hoặc 2)
        public static int DemSoCon(Node p)
        {
            if (p == null) return 0;
            int soCon = 0;
            if (p.Left != null) soCon++;
            if (p.Right != null) soCon++;
            return soCon;
        }

        // Bài tập 7: Hiển thị giá trị các nút trên cây con trái của cây nhị phân
        public static void HienThiCayConTrai(Node root)
        {
            if (root == null || root.Left == null)
            {
                Console.Write("Cây con trái rỗng");
                return;
            }
            HienThiTatCaNut(root.Left);
        }

        // Bài tập 8: Duyệt cây nhị phân theo các thứ tự
        // 8a. Tiền thứ tự (Node - Left - Right)
        public static void DuyetTienThuTu_NLR(Node root)
        {
            if (root == null) return;
            Console.Write(root.Data + " ");
            DuyetTienThuTu_NLR(root.Left);
            DuyetTienThuTu_NLR(root.Right);
        }

        // 8b. Trung thứ tự (Left - Node - Right)
        public static void DuyetTrungThuTu_LNR(Node root)
        {
            if (root == null) return;
            DuyetTrungThuTu_LNR(root.Left);
            Console.Write(root.Data + " ");
            DuyetTrungThuTu_LNR(root.Right);
        }

        // 8c. Hậu thứ tự (Left - Right - Node)
        public static void DuyetHauThuTu_LRN(Node root)
        {
            if (root == null) return;
            DuyetHauThuTu_LRN(root.Left);
            DuyetHauThuTu_LRN(root.Right);
            Console.Write(root.Data + " ");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Khởi tạo cây nhị phân mẫu
            Node root = CayNhiPhan.TaoCayMau();

            Console.WriteLine("=== KẾT QUẢ THỰC THI BÀI TẬP CÂY NHỊ PHÂN (MỤC 6.7.2) ===\n");

            // Bài 1
            Console.WriteLine($"Bài 1 - Tổng số nút trên cây: {CayNhiPhan.DemSoNut(root)}");

            // Bài 2
            Console.WriteLine($"Bài 2 - Tổng giá trị các nút: {CayNhiPhan.TinhTongGiaTri(root)}");

            // Bài 3
            Console.Write("Bài 3 - Giá trị các nút trên cây (NLR): ");
            CayNhiPhan.HienThiTatCaNut(root);
            Console.WriteLine();

            // Bài 4
            Console.Write("Bài 4 - Các nút có giá trị chẵn: ");
            CayNhiPhan.HienThiNutChan(root);
            Console.WriteLine();

            // Bài 5
            Console.WriteLine($"Bài 5 - Số lượng nút có giá trị chẵn: {CayNhiPhan.DemNutChan(root)}");

            // Bài 6
            Console.WriteLine("Bài 6 - Đếm số con của một nút:");
            Console.WriteLine($"   + Nút gốc ({root.Data}): {CayNhiPhan.DemSoCon(root)} con");
            Console.WriteLine($"   + Nút ({root.Left.Right.Data}): {CayNhiPhan.DemSoCon(root.Left.Right)} con");
            Console.WriteLine($"   + Nút ({root.Left.Left.Data}): {CayNhiPhan.DemSoCon(root.Left.Left)} con");

            // Bài 7
            Console.Write("Bài 7 - Giá trị các nút trên cây con trái: ");
            CayNhiPhan.HienThiCayConTrai(root);
            Console.WriteLine();

            // Bài 8
            Console.WriteLine("Bài 8 - Duyệt cây nhị phân theo các thứ tự:");
            Console.Write("   + Tiền thứ tự (NLR): ");
            CayNhiPhan.DuyetTienThuTu_NLR(root);
            Console.WriteLine();

            Console.Write("   + Trung thứ tự (LNR): ");
            CayNhiPhan.DuyetTrungThuTu_LNR(root);
            Console.WriteLine();

            Console.Write("   + Hậu thứ tự (LRN): ");
            CayNhiPhan.DuyetHauThuTu_LRN(root);
            Console.WriteLine();
        }
    }
}