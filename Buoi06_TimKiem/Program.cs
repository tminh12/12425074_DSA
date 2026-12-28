using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

bool interactive = args.Length > 0 && (args[0] == "-i" || args[0] == "--interactive");

Console.WriteLine("=== Bài 1: Quản lý danh bạ (Tìm kiếm tuần tự & nhị phân) ===");
Bai1(interactive);

Console.WriteLine("\n=== Bài 2: Quản lý sinh viên (Cây nhị phân tìm kiếm - BST) ===");
Bai2(interactive);

#region Bài 1: Quản lý danh bạ
static void Bai1(bool interactive)
{
    NguoiDung[] danhBa = new NguoiDung[100];
    int n = 0;

    int TimKiemTuanTu(string tuKhoa)
    {
        for (int i = 0; i < n; i++)
        {
            if (string.Equals(danhBa[i].Ten, tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                danhBa[i].SoDienThoai == tuKhoa)
            {
                return i;
            }
        }
        return -1;
    }

    void SapXepTheoTen()
    {
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (string.Compare(danhBa[j].Ten, danhBa[minIndex].Ten, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    minIndex = j;
                }
            }
            NguoiDung temp = danhBa[i];
            danhBa[i] = danhBa[minIndex];
            danhBa[minIndex] = temp;
        }
    }

    int TimKiemNhiPhanTheoTen(string tenCanTim)
    {
        int left = 0;
        int right = n - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            int soSanh = string.Compare(danhBa[mid].Ten, tenCanTim, StringComparison.OrdinalIgnoreCase);

            if (soSanh == 0)
                return mid;
            else if (soSanh < 0)
                left = mid + 1;
            else
                right = mid - 1;
        }
        return -1;
    }

    void ThemNguoiDung(string ten, string sdt)
    {
        if (n >= danhBa.Length)
        {
            Console.WriteLine("Danh bạ đã đầy!");
            return;
        }
        danhBa[n].Ten = ten;
        danhBa[n].SoDienThoai = sdt;
        n++;
        Console.WriteLine($"=> Đã thêm thành công: {ten} - {sdt}");
    }

    void XoaNguoiDung(string tuKhoa)
    {
        int viTri = TimKiemTuanTu(tuKhoa);
        if (viTri == -1)
        {
            Console.WriteLine($"=> Không tìm thấy '{tuKhoa}' để xóa.");
            return;
        }

        string tenDaXoa = danhBa[viTri].Ten;
        for (int i = viTri; i < n - 1; i++)
        {
            danhBa[i] = danhBa[i + 1];
        }
        n--;
        Console.WriteLine($"=> Đã xóa người dùng '{tenDaXoa}' thành công!");
    }

    void HienThiDanhSach()
    {
        if (n == 0)
        {
            Console.WriteLine("Danh bạ trống.");
            return;
        }
        Console.WriteLine($"{"STT",-5} | {"Tên người dùng",-25} | {"Số điện thoại",-15}");
        Console.WriteLine(new string('-', 50));
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{i + 1,-5} | {danhBa[i].Ten,-25} | {danhBa[i].SoDienThoai,-15}");
        }
    }

    if (interactive)
    {
        int chon;
        do
        {
            Console.WriteLine("\n QUẢN LÝ DANH BẠ ");
            Console.WriteLine("1. Nhập danh sách người dùng");
            Console.WriteLine("2. Hiển thị danh sách");
            Console.WriteLine("3. Tìm kiếm tuần tự (theo Tên hoặc SĐT)");
            Console.WriteLine("4. Sắp xếp theo tên (A -> Z)");
            Console.WriteLine("5. Tìm kiếm nhị phân theo tên");
            Console.WriteLine("6. Thêm người dùng");
            Console.WriteLine("7. Xóa người dùng (theo Tên hoặc SĐT)");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");
            if (!int.TryParse(Console.ReadLine(), out chon)) chon = -1;

            switch (chon)
            {
                case 1:
                    Console.Write("Nhập số lượng người dùng: ");
                    n = int.Parse(Console.ReadLine() ?? "0");
                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine($"\nNgười dùng thứ {i + 1}:");
                        Console.Write("Tên người dùng: ");
                        danhBa[i].Ten = Console.ReadLine() ?? "";
                        Console.Write("Số điện thoại: ");
                        danhBa[i].SoDienThoai = Console.ReadLine() ?? "";
                    }
                    break;
                case 2:
                    HienThiDanhSach();
                    break;
                case 3:
                    Console.Write("Nhập tên hoặc SĐT cần tìm: ");
                    string keyTT = Console.ReadLine() ?? "";
                    int kqTT = TimKiemTuanTu(keyTT);
                    if (kqTT != -1)
                        Console.WriteLine($"=> Tìm thấy tại vị trí {kqTT + 1}: {danhBa[kqTT].Ten} - {danhBa[kqTT].SoDienThoai}");
                    else
                        Console.WriteLine("=> Không tìm thấy.");
                    break;
                case 4:
                    SapXepTheoTen();
                    Console.WriteLine("=> Đã sắp xếp danh bạ theo tên!");
                    HienThiDanhSach();
                    break;
                case 5:
                    SapXepTheoTen();
                    Console.Write("Nhập tên cần tìm (nhị phân): ");
                    string keyNP = Console.ReadLine() ?? "";
                    int kqNP = TimKiemNhiPhanTheoTen(keyNP);
                    if (kqNP != -1)
                        Console.WriteLine($"=> Tìm thấy tại vị trí {kqNP + 1} (sau khi sắp xếp): {danhBa[kqNP].Ten} - {danhBa[kqNP].SoDienThoai}");
                    else
                        Console.WriteLine("=> Không tìm thấy.");
                    break;
                case 6:
                    Console.Write("Nhập tên người dùng mới: ");
                    string tenMoi = Console.ReadLine() ?? "";
                    Console.Write("Nhập số điện thoại: ");
                    string sdtMoi = Console.ReadLine() ?? "";
                    ThemNguoiDung(tenMoi, sdtMoi);
                    break;
                case 7:
                    Console.Write("Nhập tên hoặc SĐT cần xóa: ");
                    string keyXoa = Console.ReadLine() ?? "";
                    XoaNguoiDung(keyXoa);
                    break;
            }
        } while (chon != 0);
    }
    else
    {
        // Kịch bản chạy mẫu
        Console.WriteLine("1. Khởi tạo danh bạ ban đầu:");
        ThemNguoiDung("Trần Tiến Minh", "0987654321");
        ThemNguoiDung("Nguyễn Văn An", "0912345678");
        ThemNguoiDung("Lê Thị Bình", "0934567890");
        ThemNguoiDung("Phạm Hoàng Dũng", "0901122334");
        Console.WriteLine("\nDanh bạ hiện tại:");
        HienThiDanhSach();

        Console.WriteLine("\n2. Tìm kiếm tuần tự theo SĐT '0912345678':");
        int kqTT = TimKiemTuanTu("0912345678");
        if (kqTT != -1)
            Console.WriteLine($"=> Tìm thấy tại vị trí {kqTT + 1}: {danhBa[kqTT].Ten} - {danhBa[kqTT].SoDienThoai}");
        else
            Console.WriteLine("=> Không tìm thấy.");

        Console.WriteLine("\n3. Sắp xếp danh bạ theo tên (A -> Z):");
        SapXepTheoTen();
        HienThiDanhSach();

        Console.WriteLine("\n4. Tìm kiếm nhị phân theo tên 'Trần Tiến Minh':");
        int kqNP = TimKiemNhiPhanTheoTen("Trần Tiến Minh");
        if (kqNP != -1)
            Console.WriteLine($"=> Tìm thấy tại vị trí {kqNP + 1} (sau khi sắp xếp): {danhBa[kqNP].Ten} - {danhBa[kqNP].SoDienThoai}");
        else
            Console.WriteLine("=> Không tìm thấy.");

        Console.WriteLine("\n5. Thêm người dùng mới và xóa 'Nguyễn Văn An':");
        ThemNguoiDung("Hoàng Minh Tuấn", "0977889900");
        XoaNguoiDung("Nguyễn Văn An");
        Console.WriteLine("\nDanh bạ sau khi cập nhật:");
        HienThiDanhSach();
    }
}
#endregion

#region Bài 2: Quản lý sinh viên bằng cây nhị phân tìm kiếm (BST)
static void Bai2(bool interactive)
{
    BSTNode? Root = null;

    BSTNode Insert(SinhVien sv, BSTNode? root)
    {
        if (root == null)
        {
            return new BSTNode(sv);
        }

        if (sv.MaSV < root.info.MaSV)
        {
            root.pLeft = Insert(sv, root.pLeft);
        }
        else if (sv.MaSV > root.info.MaSV)
        {
            root.pRight = Insert(sv, root.pRight);
        }
        else
        {
            Console.WriteLine($"=> Mã sinh viên {sv.MaSV} đã tồn tại, không thể thêm trùng!");
        }
        return root;
    }

    BSTNode? Find(int maSV, BSTNode? root)
    {
        BSTNode? p = root;
        while (p != null)
        {
            if (maSV == p.info.MaSV)
                return p;
            else if (maSV < p.info.MaSV)
                p = p.pLeft;
            else
                p = p.pRight;
        }
        return null;
    }

    BSTNode FindMax(BSTNode node)
    {
        BSTNode current = node;
        while (current.pRight != null)
        {
            current = current.pRight;
        }
        return current;
    }

    BSTNode? Delete(int maSV, BSTNode? root)
    {
        if (root == null)
            return null;

        if (maSV < root.info.MaSV)
        {
            root.pLeft = Delete(maSV, root.pLeft);
        }
        else if (maSV > root.info.MaSV)
        {
            root.pRight = Delete(maSV, root.pRight);
        }
        else
        {
            if (root.pLeft == null)
                return root.pRight;
            else if (root.pRight == null)
                return root.pLeft;

            BSTNode temp = FindMax(root.pLeft);
            root.info = temp.info;
            root.pLeft = Delete(temp.info.MaSV, root.pLeft);
        }
        return root;
    }

    void Inorder(BSTNode? node)
    {
        if (node != null)
        {
            Inorder(node.pLeft);
            Console.WriteLine($"{node.info.MaSV,-10} | {node.info.TenSV,-25} | {node.info.DiemTB,-6:F2}");
            Inorder(node.pRight);
        }
    }

    void HienThiBST()
    {
        if (Root == null)
        {
            Console.WriteLine("Danh sách sinh viên đang trống.");
        }
        else
        {
            Console.WriteLine($"{"Mã SV",-10} | {"Tên sinh viên",-25} | {"ĐTB",-6}");
            Console.WriteLine(new string('-', 47));
            Inorder(Root);
        }
    }

    if (interactive)
    {
        int chon;
        do
        {
            Console.WriteLine("\n QUẢN LÝ SINH VIÊN (CÂY BST) ");
            Console.WriteLine("1. Thêm sinh viên");
            Console.WriteLine("2. Tìm kiếm sinh viên theo Mã SV");
            Console.WriteLine("3. Xóa sinh viên theo Mã SV");
            Console.WriteLine("4. Hiển thị danh sách (Mã SV tăng dần)");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng: ");
            if (!int.TryParse(Console.ReadLine(), out chon)) chon = -1;

            switch (chon)
            {
                case 1:
                    SinhVien sv = new SinhVien();
                    Console.Write("Nhập Mã SV (số nguyên): ");
                    sv.MaSV = int.Parse(Console.ReadLine() ?? "0");
                    Console.Write("Nhập Tên SV: ");
                    sv.TenSV = Console.ReadLine() ?? "";
                    Console.Write("Nhập Điểm trung bình: ");
                    sv.DiemTB = double.Parse(Console.ReadLine() ?? "0");
                    Root = Insert(sv, Root);
                    break;

                case 2:
                    Console.Write("Nhập Mã SV cần tìm: ");
                    int maTim = int.Parse(Console.ReadLine() ?? "0");
                    BSTNode? kq = Find(maTim, Root);
                    if (kq != null)
                        Console.WriteLine($"=> Tìm thấy: {kq.info.MaSV} - {kq.info.TenSV} - ĐTB: {kq.info.DiemTB:F2}");
                    else
                        Console.WriteLine("=> Không tìm thấy sinh viên có Mã SV này.");
                    break;

                case 3:
                    Console.Write("Nhập Mã SV cần xóa: ");
                    int maXoa = int.Parse(Console.ReadLine() ?? "0");
                    if (Find(maXoa, Root) != null)
                    {
                        Root = Delete(maXoa, Root);
                        Console.WriteLine($"=> Đã xóa sinh viên có Mã SV {maXoa}.");
                    }
                    else
                    {
                        Console.WriteLine("=> Không tìm thấy sinh viên để xóa.");
                    }
                    break;

                case 4:
                    HienThiBST();
                    break;
            }
        } while (chon != 0);
    }
    else
    {
        // Kịch bản chạy mẫu
        Console.WriteLine("1. Thêm danh sách sinh viên vào cây BST:");
        SinhVien[] sampleSV =
        {
            new SinhVien { MaSV = 12425074, TenSV = "Trần Tiến Minh", DiemTB = 8.75 },
            new SinhVien { MaSV = 12425001, TenSV = "Nguyễn Văn An", DiemTB = 7.50 },
            new SinhVien { MaSV = 12425090, TenSV = "Lê Thị Bình", DiemTB = 9.20 },
            new SinhVien { MaSV = 12425032, TenSV = "Phạm Hoàng Dũng", DiemTB = 6.80 },
            new SinhVien { MaSV = 12425080, TenSV = "Hoàng Minh Tuấn", DiemTB = 8.10 }
        };

        foreach (var sv in sampleSV)
        {
            Root = Insert(sv, Root);
            Console.WriteLine($"=> Đã thêm: {sv.MaSV} - {sv.TenSV} - ĐTB: {sv.DiemTB:F2}");
        }

        Console.WriteLine("\n2. Hiển thị danh sách sinh viên (duyệt Inorder - Mã SV tăng dần):");
        HienThiBST();

        Console.WriteLine("\n3. Tìm kiếm sinh viên theo Mã SV (12425074 và 12425999):");
        foreach (int maTim in new[] { 12425074, 12425999 })
        {
            BSTNode? kq = Find(maTim, Root);
            if (kq != null)
                Console.WriteLine($"=> Tìm {maTim}: Tìm thấy {kq.info.MaSV} - {kq.info.TenSV} - ĐTB: {kq.info.DiemTB:F2}");
            else
                Console.WriteLine($"=> Tìm {maTim}: Không tìm thấy sinh viên có Mã SV này.");
        }

        Console.WriteLine("\n4. Xóa sinh viên có Mã SV 12425074 (nút có 2 con):");
        if (Find(12425074, Root) != null)
        {
            Root = Delete(12425074, Root);
            Console.WriteLine("=> Đã xóa sinh viên có Mã SV 12425074.");
        }

        Console.WriteLine("\n5. Danh sách sinh viên sau khi xóa:");
        HienThiBST();
    }
}
#endregion

#region Types
struct NguoiDung
{
    public string Ten;
    public string SoDienThoai;
}

struct SinhVien
{
    public int MaSV;
    public string TenSV;
    public double DiemTB;
}

class BSTNode
{
    public SinhVien info;
    public BSTNode? pLeft;
    public BSTNode? pRight;

    public BSTNode(SinhVien sv)
    {
        info = sv;
        pLeft = null;
        pRight = null;
    }
}
#endregion
