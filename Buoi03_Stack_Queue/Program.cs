using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

Console.OutputEncoding = Encoding.UTF8;

bool interactive = args.Length > 0 && (args[0] == "-i" || args[0] == "--interactive");

Console.WriteLine("=== Bài 1 ===");
Bai1(interactive);

Console.WriteLine("\n=== Bài 2 ===");
Bai2(interactive);

Console.WriteLine("\n=== Bài 3 ===");
Bai3();

Console.WriteLine("\n=== Bài 4 ===");
Bai4(interactive);

Console.WriteLine("\n=== Bài 5 ===");
Bai5(interactive);

Console.WriteLine("\n=== Bài 6 ===");
Bai6(interactive);

#region Helper
static int GetInt(string prompt, int defaultValue, bool interactive)
{
    if (interactive)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (int.TryParse(line, out int val))
            return val;
    }
    Console.WriteLine($"{prompt}{defaultValue}");
    return defaultValue;
}

static string GetString(string prompt, string defaultValue, bool interactive)
{
    if (interactive)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(line))
            return line;
    }
    Console.WriteLine($"{prompt}{defaultValue}");
    return defaultValue;
}
#endregion

#region Bài 1: Kiểm tra tính hợp lệ của biểu thức dấu ngoặc
static bool KiemTraBieuThuc(string bieuthuc)
{
    Stack<char> stack = new Stack<char>();
    foreach (char c in bieuthuc)
    {
        if (c == '(' || c == '{' || c == '[')
        {
            stack.Push(c);
        }
        else if (c == ')' || c == '}' || c == ']')
        {
            if (stack.Count == 0)
            {
                return false;
            }
            char top = stack.Pop();
            if ((c == ')' && top != '(') ||
                (c == '}' && top != '{') ||
                (c == ']' && top != '['))
            {
                return false;
            }
        }
    }
    return stack.Count == 0;
}

static void Bai1(bool interactive)
{
    if (interactive)
    {
        Console.Write("Nhap bieu thuc can kiem tra: ");
        string bieuthuc = Console.ReadLine() ?? "";
        bool ok = KiemTraBieuThuc(bieuthuc);
        Console.WriteLine(ok ? "Bieu thuc hop le." : "Bieu thuc khong hop le.");
    }
    else
    {
        string[] testCases = {
            "{[(a + b) * c] - d}",
            "((a + b) * (c - d))",
            "{[a + b) * c]}",
            "(a + b]"
        };

        foreach (string bt in testCases)
        {
            Console.WriteLine($"Kiem tra bieu thuc: \"{bt}\"");
            if (KiemTraBieuThuc(bt))
                Console.WriteLine(" -> Bieu thuc hop le.");
            else
                Console.WriteLine(" -> Bieu thuc khong hop le.");
        }
    }
}
#endregion

#region Bài 2: Mô phỏng trình duyệt web (Back & Forward)
static void Bai2(bool interactive)
{
    Stack<string> backStack = new Stack<string>();
    Stack<string> forwardStack = new Stack<string>();
    string tranghientai = "Trang chu (Home)";

    if (interactive)
    {
        int chon;
        do
        {
            Console.WriteLine("\nTRANG HIEN TAI: {0}", tranghientai);
            Console.WriteLine($"(Lich su Back: {backStack.Count} trang | Forward: {forwardStack.Count} trang)");
            Console.WriteLine("1. Truy cap mot trang web moi");
            Console.WriteLine("2. Nhan nut 'Back' (Quay lai)");
            Console.WriteLine("3. Nhan nut 'Forward' (Chuyen tiep)");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon: ");
            chon = int.Parse(Console.ReadLine() ?? "0");
            switch (chon)
            {
                case 1:
                    Console.Write("Nhap dia chi trang moi: ");
                    string trangmoi = Console.ReadLine() ?? "";
                    backStack.Push(tranghientai);
                    forwardStack.Clear();
                    tranghientai = trangmoi;
                    break;
                case 2:
                    if (backStack.Count > 0)
                    {
                        forwardStack.Push(tranghientai);
                        tranghientai = backStack.Pop();
                    }
                    else
                    {
                        Console.WriteLine("Khong the Back");
                    }
                    break;
                case 3:
                    if (forwardStack.Count > 0)
                    {
                        backStack.Push(tranghientai);
                        tranghientai = forwardStack.Pop();
                    }
                    else
                    {
                        Console.WriteLine("Khong the Forward");
                    }
                    break;
            }
        } while (chon != 0);
    }
    else
    {
        Console.WriteLine($"Trang ban dau: {tranghientai}");

        void TruyCap(string url)
        {
            Console.WriteLine($"\n[Action] Truy cap trang moi: {url}");
            backStack.Push(tranghientai);
            forwardStack.Clear();
            tranghientai = url;
            Console.WriteLine($" -> Trang hien tai: {tranghientai} (Back stack: {backStack.Count}, Forward stack: {forwardStack.Count})");
        }

        void BamBack()
        {
            Console.WriteLine("\n[Action] Bấm 'Back'");
            if (backStack.Count > 0)
            {
                forwardStack.Push(tranghientai);
                tranghientai = backStack.Pop();
                Console.WriteLine($" -> Quay ve: {tranghientai} (Back stack: {backStack.Count}, Forward stack: {forwardStack.Count})");
            }
            else
            {
                Console.WriteLine(" -> Khong the Back");
            }
        }

        void BamForward()
        {
            Console.WriteLine("\n[Action] Bấm 'Forward'");
            if (forwardStack.Count > 0)
            {
                backStack.Push(tranghientai);
                tranghientai = forwardStack.Pop();
                Console.WriteLine($" -> Chuyen tiep toi: {tranghientai} (Back stack: {backStack.Count}, Forward stack: {forwardStack.Count})");
            }
            else
            {
                Console.WriteLine(" -> Khong the Forward");
            }
        }

        TruyCap("google.com");
        TruyCap("github.com/tminh12");
        TruyCap("utehy.edu.vn");
        BamBack();
        BamBack();
        BamForward();
        TruyCap("stackoverflow.com");
        BamBack();
    }
}
#endregion

#region Bài 3: Mô phỏng Call Stack
static void Bai3()
{
    Stack<StackFrame> callStack = new Stack<StackFrame>();

    void HienThiCallStack()
    {
        Console.WriteLine("   Trang thai (Call) Stack hien tai (tu dinh xuong day):");
        if (callStack.Count == 0)
        {
            Console.WriteLine("   (Rong)");
            return;
        }
        foreach (var f in callStack)
        {
            Console.WriteLine("   | " + f);
        }
    }

    void GoiHam(string tenHam, string thamSo, string diaChiTraVe)
    {
        StackFrame frame = new StackFrame(tenHam, thamSo, diaChiTraVe);
        callStack.Push(frame);
        Console.WriteLine($"\n CALL: Goi {frame}");
        HienThiCallStack();
    }

    void KetThucHam()
    {
        if (callStack.Count > 0)
        {
            StackFrame frame = callStack.Pop();
            Console.WriteLine($"\n RETURN: Ket thuc {frame.TenHam}, quay ve {frame.DiaChiTraVe}");
            HienThiCallStack();
        }
        else
        {
            Console.WriteLine("\nCall Stack rong, chuong trinh ket thuc");
        }
    }

    GoiHam("Main()", "args = []", "He dieu hanh (OS)");
    GoiHam("TinhTong(a, b)", "a = 3, b = 5", "Main() - dong 12");
    GoiHam("KiemTraSo(x)", "x = 3", "TinhTong() - dong 25");

    KetThucHam();
    KetThucHam();
    KetThucHam();
}
#endregion

#region Bài 4: Hệ thống hàng đợi in ấn (Printer Queue)
static void Bai4(bool interactive)
{
    Queue<string> HangDoiIn = new Queue<string>();

    if (interactive)
    {
        int chon;
        do
        {
            Console.WriteLine("\n HE THONG QUAN LY IN  ");
            Console.WriteLine("1. Them yeu cau in moi (Enqueue)");
            Console.WriteLine("2. Xu ly yeu cau in tiep theo (Dequeue)");
            Console.WriteLine("3. Xem danh sach tai lieu dang cho in");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");
            chon = int.Parse(Console.ReadLine() ?? "0");

            switch (chon)
            {
                case 1:
                    Console.Write("Nhap ten tai lieu can in: ");
                    string TaiLieu = Console.ReadLine() ?? "";
                    HangDoiIn.Enqueue(TaiLieu);
                    Console.WriteLine($" Da them '{TaiLieu}' vao cuoi hang doi in.");
                    break;
                case 2:
                    if (HangDoiIn.Count > 0)
                    {
                        string DangIn = HangDoiIn.Dequeue();
                        Console.WriteLine($"Dang in va hoan tat tai lieu: '{DangIn}'");
                    }
                    else
                    {
                        Console.WriteLine("Hang doi in dang trong");
                    }
                    break;
                case 3:
                    Console.WriteLine($"So tai lieu dang cho: {HangDoiIn.Count}");
                    foreach (string item in HangDoiIn)
                    {
                        Console.WriteLine(" - " + item);
                    }
                    break;
            }
        } while (chon != 0);
    }
    else
    {
        Console.WriteLine("Mô phỏng hàng đợi in ấn (Queue):");

        void EnqueueIn(string doc)
        {
            HangDoiIn.Enqueue(doc);
            Console.WriteLine($"[Enqueue] Da them '{doc}' vao hang doi in.");
        }

        void DequeueIn()
        {
            if (HangDoiIn.Count > 0)
            {
                string dangIn = HangDoiIn.Dequeue();
                Console.WriteLine($"[Dequeue] May in dang in va hoan tat: '{dangIn}'");
            }
            else
            {
                Console.WriteLine("[Dequeue] Hang doi in dang trong!");
            }
        }

        void XemHangDoi()
        {
            Console.WriteLine($"\n--- Danh sach tai lieu cho in (Tong so: {HangDoiIn.Count}) ---");
            if (HangDoiIn.Count == 0)
                Console.WriteLine("   (Khong co tai lieu nao dang cho)");
            else
            {
                int stt = 1;
                foreach (string item in HangDoiIn)
                {
                    Console.WriteLine($"   {stt++}. {item}");
                }
            }
            Console.WriteLine();
        }

        EnqueueIn("Bao cao thuc hanh CTDL&GT - Buoi03.docx");
        EnqueueIn("Slide thuyet trinh Do hoa may tinh.pptx");
        EnqueueIn("De thi thu mon He dieu hanh.pdf");
        XemHangDoi();

        DequeueIn();
        EnqueueIn("Tai lieu huong dan CSharp.pdf");
        DequeueIn();
        XemHangDoi();
    }
}
#endregion

#region Bài 5: Mô phỏng bộ đệm hàng đợi truyền gói tin qua mạng
static void Bai5(bool interactive)
{
    Queue<GoiTin> BoDemMang = new Queue<GoiTin>();
    Random rnd = new Random(42);

    int n = GetInt("Nhap so luong goi tin can gui qua mang: ", 4, interactive);

    string[] sampleNd = {
        "SYN - Yeu cau ket noi TCP",
        "DATA - Goi du lieu #01 (Payload 1024B)",
        "DATA - Goi du lieu #02 (Payload 1024B)",
        "FIN - Dong phien ket noi TCP"
    };

    for (int i = 1; i <= n; i++)
    {
        string def = (i - 1 < sampleNd.Length) ? sampleNd[i - 1] : $"DATA - Goi du lieu #{i}";
        string nd = GetString($"Nhap noi dung goi tin #{i}: ", def, interactive);
        BoDemMang.Enqueue(new GoiTin(i, nd));
    }

    Console.WriteLine("\n--- BAT DAU TRUYEN VA XU LY GOI TIN THEO THU TU DEN (FIFO) ---");
    while (BoDemMang.Count > 0)
    {
        GoiTin pkt = BoDemMang.Dequeue();
        int doTreMs = rnd.Next(10, 50);
        Thread.Sleep(doTreMs);

        bool biLoi = (pkt.MaGoi == 3); // Giả lập kịch bản mẫu
        if (biLoi)
        {
            Console.WriteLine($"[LOI] Goi tin #{pkt.MaGoi} ('{pkt.NoiDung}') bi mat/loi tren duong truyen (tre {doTreMs}ms).");
        }
        else
        {
            Console.WriteLine($"[OK]  Da nhan goi tin #{pkt.MaGoi}: '{pkt.NoiDung}' (do tre: {doTreMs}ms).");
        }
    }
    Console.WriteLine("Da xu ly xong toan bo goi tin.");
}
#endregion

#region Bài 6: Quản lý hàng đợi giao dịch ngân hàng
static void Bai6(bool interactive)
{
    Queue<KhachHang> HangDoiKH = new Queue<KhachHang>();
    int DemSTT = 0;

    if (interactive)
    {
        int chon;
        do
        {
            Console.WriteLine("\n QUAN LY HANG DOI GIAO DICH NGAN HANG");
            Console.WriteLine("1. Khach hang moi den lay so (Enqueue)");
            Console.WriteLine("2. Nhan vien ranh -> Goi phuc vu khach tiep theo (Dequeue)");
            Console.WriteLine("3. Hien thi trang thai hang doi hien tai");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon thao tac: ");
            chon = int.Parse(Console.ReadLine() ?? "0");

            switch (chon)
            {
                case 1:
                    DemSTT++;
                    Console.Write("Ho ten khach hang: ");
                    string ten = Console.ReadLine() ?? "";
                    Console.Write("Loai dich vu (Gui tien / Rut tien ...): ");
                    string dv = Console.ReadLine() ?? "";
                    string gioDen = DateTime.Now.ToString("HH:mm:ss");

                    KhachHang kh = new KhachHang(DemSTT, ten, gioDen, dv);
                    HangDoiKH.Enqueue(kh);
                    Console.WriteLine($"Da cap so {DemSTT:D3} va xep khach hang vao cuoi hang doi");
                    break;

                case 2:
                    if (HangDoiKH.Count > 0)
                    {
                        KhachHang khPhucVu = HangDoiKH.Dequeue();
                        Console.WriteLine("MOI KHACH HANG VAO QUAY PHUC VU:");
                        Console.WriteLine("   " + khPhucVu);
                    }
                    else
                    {
                        Console.WriteLine("Khong co khach cho");
                    }
                    break;

                case 3:
                    Console.WriteLine($"\nTrang thai (Dang cho: {HangDoiKH.Count} khach):");
                    if (HangDoiKH.Count == 0)
                    {
                        Console.WriteLine("   (Trong)");
                    }
                    else
                    {
                        foreach (var item in HangDoiKH)
                        {
                            Console.WriteLine("   " + item);
                        }
                    }
                    break;
            }
        } while (chon != 0);
    }
    else
    {
        Console.WriteLine("Mô phỏng hàng đợi khách hàng tại quầy giao dịch (FIFO):");

        void LaySo(string ten, string dichVu)
        {
            DemSTT++;
            string gioDen = DateTime.Now.ToString("HH:mm:ss");
            KhachHang kh = new KhachHang(DemSTT, ten, gioDen, dichVu);
            HangDoiKH.Enqueue(kh);
            Console.WriteLine($"[Enqueue] Cap so {DemSTT:D3} cho {ten} - Dich vu: {dichVu}");
        }

        void GoiPhucVu()
        {
            if (HangDoiKH.Count > 0)
            {
                KhachHang khPhucVu = HangDoiKH.Dequeue();
                Console.WriteLine($"[Dequeue] MOI KHACH HANG VAO QUAY PHUC VU:\n   -> {khPhucVu}");
            }
            else
            {
                Console.WriteLine("[Dequeue] Khong con khach nao dang cho phuc vu.");
            }
        }

        void XemHangDoi()
        {
            Console.WriteLine($"\n--- Trang thai hang doi hien tai (Dang cho: {HangDoiKH.Count} khach) ---");
            if (HangDoiKH.Count == 0)
            {
                Console.WriteLine("   (Trong)");
            }
            else
            {
                foreach (var item in HangDoiKH)
                {
                    Console.WriteLine("   " + item);
                }
            }
            Console.WriteLine();
        }

        LaySo("Tran Tien Minh", "Gui tien tiet kiem");
        LaySo("Nguyen Van A", "Rut tien mat");
        LaySo("Le Thi B", "Mo tai khoan doanh nghiep");
        LaySo("Hoang Van C", "Chuyen khoan quoc te");
        XemHangDoi();

        GoiPhucVu();
        GoiPhucVu();

        LaySo("Pham Thi D", "Dang ky Internet Banking");
        XemHangDoi();
    }
}
#endregion

#region Types
struct StackFrame
{
    public string TenHam;
    public string ThamSo;
    public string DiaChiTraVe;

    public StackFrame(string tenHam, string thamSo, string diaChiTraVe)
    {
        TenHam = tenHam;
        ThamSo = thamSo;
        DiaChiTraVe = diaChiTraVe;
    }

    public override string ToString()
    {
        return $"[Ham: {TenHam} | Tham so: {ThamSo} | Dia chi tra ve: {DiaChiTraVe}]";
    }
}

struct GoiTin
{
    public int MaGoi;
    public string NoiDung;

    public GoiTin(int maGoi, string noiDung)
    {
        MaGoi = maGoi;
        NoiDung = noiDung;
    }
}

struct KhachHang
{
    public int SoThuTu;
    public string TenKhachHang;
    public string ThoiGianDen;
    public string LoaiDichVu;

    public KhachHang(int stt, string ten, string thoiGian, string dichVu)
    {
        SoThuTu = stt;
        TenKhachHang = ten;
        ThoiGianDen = thoiGian;
        LoaiDichVu = dichVu;
    }

    public override string ToString()
    {
        return $"[STT: {SoThuTu:D3}] {TenKhachHang,-18} | Den luc: {ThoiGianDen} | Dich vu: {LoaiDichVu}";
    }
}
#endregion
