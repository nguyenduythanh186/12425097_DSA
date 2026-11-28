using System;
using System.Collections.Generic;

namespace BaiTapStack
{
    // ==================== BÀI 5.1: ĐẢO NGƯỢC CHUỖI ====================
    public class Bai51
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BAI 5.1: DAO NGUOC CHUOI BANG STACK ---");
            string chuoiDau;

            do
            {
                Console.Write("Nhap chuoi can dao: ");
                chuoiDau = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(chuoiDau))
                {
                    Console.WriteLine("Chuoi khong duoc de trong! Vui long nhap lai.");
                }
            } while (string.IsNullOrWhiteSpace(chuoiDau));

            Stack<char> st = new Stack<char>();
            foreach (char c in chuoiDau)
            {
                st.Push(c);
            }

            string chuoiDao = "";
            while (st.Count > 0)
            {
                chuoiDao += st.Pop();
            }

            Console.WriteLine($"Chuoi ban dau  : {chuoiDau}");
            Console.WriteLine($"Chuoi dao nguoc: {chuoiDao}");
        }
    }

    // ==================== BÀI 5.2: THẬP PHÂN SANG NHỊ PHÂN ====================
    public class Bai52
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BAI 5.2: CHUYEN SO NGUYEN TU HE 10 SANG HE 2 ---");
            int n;

            while (true)
            {
                Console.Write("Nhap so nguyen khong am n (he 10): ");
                if (int.TryParse(Console.ReadLine(), out n) && n >= 0)
                    break;
                Console.WriteLine("Vui long nhap mot so nguyen >= 0!");
            }

            if (n == 0)
            {
                Console.WriteLine("Ket qua he 2: 0");
                return;
            }

            Stack<int> st = new Stack<int>();
            int temp = n;

            while (temp > 0)
            {
                st.Push(temp % 2);
                temp /= 2;
            }

            Console.Write($"So {n} (he 10) sang he 2 la: ");
            while (st.Count > 0)
            {
                Console.Write(st.Pop());
            }
            Console.WriteLine();
        }
    }

    // ==================== BÀI 5.3: TRUNG TỐ -> HẬU TỐ & TÍNH GIÁ TRỊ ====================
    public class Bai53
    {
        private static int DoUuTien(char op)
        {
            if (op == '*' || op == '/') return 2;
            if (op == '+' || op == '-') return 1;
            return 0;
        }

        private static string ChuyenTrungToSangHauTo(string trungTo)
        {
            Stack<char> st = new Stack<char>();
            string hauTo = "";
            int i = 0;

            while (i < trungTo.Length)
            {
                char c = trungTo[i];

                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                if (char.IsDigit(c))
                {
                    string so = "";
                    while (i < trungTo.Length && (char.IsDigit(trungTo[i]) || trungTo[i] == '.'))
                    {
                        so += trungTo[i];
                        i++;
                    }
                    hauTo += so + " ";
                    continue;
                }

                if (c == '(')
                {
                    st.Push(c);
                }
                else if (c == ')')
                {
                    while (st.Count > 0 && st.Peek() != '(')
                    {
                        hauTo += st.Pop() + " ";
                    }
                    if (st.Count > 0) st.Pop();
                }
                else if (c == '+' || c == '-' || c == '*' || c == '/')
                {
                    while (st.Count > 0 && DoUuTien(st.Peek()) >= DoUuTien(c))
                    {
                        hauTo += st.Pop() + " ";
                    }
                    st.Push(c);
                }

                i++;
            }

            while (st.Count > 0)
            {
                hauTo += st.Pop() + " ";
            }

            return hauTo.Trim();
        }

        private static double TinhGiaTriHauTo(string hauTo)
        {
            Stack<double> st = new Stack<double>();
            string[] tokens = hauTo.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (double.TryParse(token, out double so))
                {
                    st.Push(so);
                }
                else
                {
                    double b = st.Pop();
                    double a = st.Pop();

                    switch (token)
                    {
                        case "+": st.Push(a + b); break;
                        case "-": st.Push(a - b); break;
                        case "*": st.Push(a * b); break;
                        case "/":
                            if (b == 0) throw new DivideByZeroException("Loi chia cho 0!");
                            st.Push(a / b);
                            break;
                    }
                }
            }

            return st.Pop();
        }

        public static void Run()
        {
            Console.WriteLine("\n--- BAI 5.3: TRUNG TO SANG HAU TO & TINH GIA TRI ---");
            Console.Write("Nhap bieu thuc trung to (VD: 5 + (1 + 2 * 4) + 3): ");
            string trungTo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(trungTo))
            {
                Console.WriteLine("Bieu thuc khong hop le!");
                return;
            }

            try
            {
                string hauTo = ChuyenTrungToSangHauTo(trungTo);
                double ketQua = TinhGiaTriHauTo(hauTo);

                Console.WriteLine($"Bieu thuc hau to : {hauTo}");
                Console.WriteLine($"Gia tri bieu thuc: {ketQua}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Bieu thuc nhap vao bi sai cu phap! ({ex.Message})");
            }
        }
    }

    // ==================== CHƯƠNG TRÌNH CHÍNH (MENU) ====================
    class Program
    {
        static void Main(string[] args)
        {
            int chon;
            do
            {
                Console.WriteLine("\n================ MENU BAI TAP STACK ================");
                Console.WriteLine("1. Bai 5.1: Dao nguoc chuoi");
                Console.WriteLine("2. Bai 5.2: Chuyen so thap phan sang nhi phan");
                Console.WriteLine("3. Bai 5.3: Chuyen trung to sang hau to & tinh gia tri");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon bai muon chay: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    chon = -1;
                }

                switch (chon)
                {
                    case 1: Bai51.Run(); break;
                    case 2: Bai52.Run(); break;
                    case 3: Bai53.Run(); break;
                    case 0: Console.WriteLine("Ket thuc chuong trinh."); break;
                    default: Console.WriteLine("Lua chon khong hop le, vui long chon lai!"); break;
                }
            } while (chon != 0);
        }
    }
}
namespace BaiTapQueue
{
    // ==================== BÀI 5.4: XỬ LÝ CUỘC GỌI ĐẾN BẰNG QUEUE ====================
    public class Bai54
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BAI 5.4: XU LY DANH SACH SO DIEN THOAI GOI DEN ---");
            Queue<string> hangDoiCuocGoi = new Queue<string>();
            List<string> danhSachLuuTru = new List<string>();
            int chon;

            do
            {
                Console.WriteLine("\n[Menu Bai 5.4]");
                Console.WriteLine("1. Nhan cuoc goi moi (Enqueue)");
                Console.WriteLine("2. Xu ly cuoc goi dau hang doi (Dequeue)");
                Console.WriteLine("3. Hien thi cac cuoc goi dang cho xu ly");
                Console.WriteLine("4. Luu so dien thoai dau hang doi vao danh sach luu tru");
                Console.WriteLine("0. Quay lai menu chinh");
                Console.Write("Chon thao tac: ");

                if (!int.TryParse(Console.ReadLine(), out chon)) chon = -1;

                switch (chon)
                {
                    case 1: // Nhận cuộc gọi -> Enqueue vào cuối hàng đợi
                        Console.Write("Nhap so dien thoai goi den: ");
                        string sdt = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(sdt))
                        {
                            hangDoiCuocGoi.Enqueue(sdt);
                            Console.WriteLine($"-> Da them so [{sdt}] vao cuoi hang doi.");
                        }
                        else
                        {
                            Console.WriteLine("So dien thoai khong duoc de trong!");
                        }
                        break;

                    case 2: // Xử lý cuộc gọi -> Dequeue khỏi đầu hàng đợi
                        if (hangDoiCuocGoi.Count > 0)
                        {
                            string dangXuLy = hangDoiCuocGoi.Dequeue();
                            Console.WriteLine($"-> Dang xu ly va ket thuc cuoc goi tu so: [{dangXuLy}]");
                        }
                        else
                        {
                            Console.WriteLine("-> Hang doi rong! Khong co cuoc goi nao de xu ly.");
                        }
                        break;

                    case 3: // Hiển thị cuộc gọi đang chờ
                        if (hangDoiCuocGoi.Count > 0)
                        {
                            Console.WriteLine("-> Cac so dien thoai dang cho (tu dau den cuoi): " + string.Join(", ", hangDoiCuocGoi));
                        }
                        else
                        {
                            Console.WriteLine("-> Khong co cuoc goi nao dang cho.");
                        }
                        break;

                    case 4: // Lưu số điện thoại đầu tiên vào danh sách lưu trữ và xóa khỏi hàng đợi
                        if (hangDoiCuocGoi.Count > 0)
                        {
                            string soCanLuu = hangDoiCuocGoi.Dequeue();
                            danhSachLuuTru.Add(soCanLuu);
                            Console.WriteLine($"-> Da luu so [{soCanLuu}] vao danh sach va xoa khoi hang doi.");
                            Console.WriteLine("-> Danh sach cac so da luu: " + string.Join(", ", danhSachLuuTru));
                        }
                        else
                        {
                            Console.WriteLine("-> Hang doi rong! Khong co so nao de luu.");
                        }
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }
            } while (chon != 0);
        }
    }

    // ==================== BÀI 5.5: MÔ PHỎNG QUẦY THU NGÂN SIÊU THỊ ====================
    public class Bai55
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BAI 5.5: QUAN LY KHACH HANG TAI QUAY THU NGAN ---");
            int soQuay;

            while (true)
            {
                Console.Write("Nhap so luong quay thu ngan co dinh (VD: 3): ");
                if (int.TryParse(Console.ReadLine(), out soQuay) && soQuay > 0)
                    break;
                Console.WriteLine("Vui long nhap so nguyen > 0!");
            }

            // Bước 1: Khởi tạo danh sách các quầy thu ngân, mỗi quầy là 1 Queue riêng
            List<Queue<string>> cacQuay = new List<Queue<string>>();
            for (int i = 0; i < soQuay; i++)
            {
                cacQuay.Add(new Queue<string>());
            }

            int chon;
            do
            {
                Console.WriteLine("\n[Menu Bai 5.5]");
                Console.WriteLine("1. Them khach hang vao quay thanh toan");
                Console.WriteLine("2. Xu ly thanh toan tai mot quay");
                Console.WriteLine("3. Xu ly thanh toan dong loat tat ca cac quay (1 khach/quay)");
                Console.WriteLine("4. Hien thi danh sach khach dang cho o cac quay");
                Console.WriteLine("0. Quay lai menu chinh");
                Console.Write("Chon thao tac: ");

                if (!int.TryParse(Console.ReadLine(), out chon)) chon = -1;

                switch (chon)
                {
                    case 1: // Tìm quầy ít khách nhất (bằng nhau thì chọn quầy đầu tiên) -> Enqueue
                        Console.Write("Nhap ten/ma khach hang: ");
                        string khach = Console.ReadLine()?.Trim();
                        if (string.IsNullOrWhiteSpace(khach))
                        {
                            Console.WriteLine("Ten khach hang khong duoc de trong!");
                            break;
                        }

                        int viTriQuayItNhat = 0;
                        for (int i = 1; i < cacQuay.Count; i++)
                        {
                            if (cacQuay[i].Count < cacQuay[viTriQuayItNhat].Count)
                            {
                                viTriQuayItNhat = i;
                            }
                        }

                        cacQuay[viTriQuayItNhat].Enqueue(khach);
                        Console.WriteLine($"-> Da xep khach [{khach}] vao cuoi hang doi Quay {viTriQuayItNhat + 1}.");
                        break;

                    case 2: // Xử lý thanh toán tại 1 quầy chỉ định -> Dequeue
                        Console.Write($"Nhap so thu tu quay muon xu ly (1 -> {soQuay}): ");
                        if (int.TryParse(Console.ReadLine(), out int qIndex) && qIndex >= 1 && qIndex <= soQuay)
                        {
                            Queue<string> quayChon = cacQuay[qIndex - 1];
                            if (quayChon.Count > 0)
                            {
                                string khachXong = quayChon.Dequeue();
                                Console.WriteLine($"-> Quay {qIndex} da thanh toan xong cho khach: [{khachXong}]");
                            }
                            else
                            {
                                Console.WriteLine($"-> Quay {qIndex} hien khong co khach nao dang cho.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("So thu tu quay khong hop le!");
                        }
                        break;

                    case 3: // Mỗi quầy có khách đều phục vụ 1 khách đầu hàng -> Dequeue
                        for (int i = 0; i < cacQuay.Count; i++)
                        {
                            if (cacQuay[i].Count > 0)
                            {
                                string khachXong = cacQuay[i].Dequeue();
                                Console.WriteLine($"-> Quay {i + 1}: Da thanh toan xong cho khach [{khachXong}].");
                            }
                            else
                            {
                                Console.WriteLine($"-> Quay {i + 1}: Khong co khach dang cho.");
                            }
                        }
                        break;

                    case 4: // Hiển thị toàn bộ các quầy
                        Console.WriteLine("--- TRANG THAI CAC QUAY THU NGAN ---");
                        for (int i = 0; i < cacQuay.Count; i++)
                        {
                            string dsKhach = cacQuay[i].Count > 0 ? string.Join(" <- ", cacQuay[i]) : "(Trong)";
                            Console.WriteLine($"Quay {i + 1} ({cacQuay[i].Count} khach): {dsKhach}");
                        }
                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }
            } while (chon != 0);
        }
    }

    // ==================== CHƯƠNG TRÌNH CHÍNH (MENU) ====================
    class Program
    {
        static void Main(string[] args)
        {
            int chon;
            do
            {
                Console.WriteLine("\n================ MENU BAI TAP QUEUE ================");
                Console.WriteLine("1. Bai 5.4: Xu ly danh sach so dien thoai goi den");
                Console.WriteLine("2. Bai 5.5: Mo phong quan ly khach hang tai quay thu ngan");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon bai muon chay: ");

                if (!int.TryParse(Console.ReadLine(), out chon)) chon = -1;

                switch (chon)
                {
                    case 1: Bai54.Run(); break;
                    case 2: Bai55.Run(); break;
                    case 0: Console.WriteLine("Ket thuc chuong trinh."); break;
                    default: Console.WriteLine("Lua chon khong hop le, vui long chon lai!"); break;
                }
            } while (chon != 0);
        }
    }
}