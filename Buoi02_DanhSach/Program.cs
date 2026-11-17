using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

bool interactive = args.Length > 0 && (args[0] == "-i" || args[0] == "--interactive");

Console.WriteLine("=== Bài 1 ===");
Bai1(interactive);

Console.WriteLine("\n=== Bài 2 ===");
Bai2(interactive);

Console.WriteLine("\n=== Bài 3 ===");
Bai3(interactive);

Console.WriteLine("\n=== Bài 4 ===");
Bai4(interactive);

Console.WriteLine("\n=== Bài 5 ===");
Bai5(interactive);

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

static double GetDouble(string prompt, double defaultValue, bool interactive)
{
    if (interactive)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (double.TryParse(line, out double val))
            return val;
    }
    Console.WriteLine($"{prompt}{defaultValue}");
    return defaultValue;
}
#endregion

#region Bài 1: Mảng 1 chiều
static void Bai1(bool interactive)
{
    int n = GetInt("Nhap so phan tu n: ", 5, interactive);
    int[] a = new int[n];
    int[] defaultVals = { 12, 5, 8, 23, 17 };

    for (int i = 0; i < n; i++)
    {
        int def = (i < defaultVals.Length) ? defaultVals[i] : (i + 1) * 2;
        a[i] = GetInt($"Nhap a[{i}] = ", def, interactive);
    }

    // b. Hien thi ra man hinh
    Console.Write("Danh sach vua nhap: ");
    for (int i = 0; i < n; i++)
    {
        Console.Write(a[i] + " ");
    }
    Console.WriteLine();

    // c. Chen phan tu x vao vi tri k
    int x = GetInt("Nhap phan tu x can chen: ", 99, interactive);
    int k = GetInt("Nhap vi tri k can chen: ", 3, interactive);

    int idx = (k > 0 && k <= a.Length + 1) ? k - 1 : Math.Clamp(k, 0, a.Length);
    int[] tmp = new int[a.Length + 1];
    for (int i = 0; i < idx; i++)
    {
        tmp[i] = a[i];
    }
    tmp[idx] = x;
    for (int i = idx; i < a.Length; i++)
    {
        tmp[i + 1] = a[i];
    }
    a = tmp;

    Console.Write("Danh sach sau khi chen: ");
    for (int i = 0; i < a.Length; i++)
    {
        Console.Write(a[i] + " ");
    }
    Console.WriteLine();
}
#endregion

#region Bài 2: Danh sách nhân viên
static void Bai2(bool interactive)
{
    int n = GetInt("Nhap so luong nhan vien: ", 4, interactive);
    NhanVien[] DS = new NhanVien[n];

    NhanVien[] sample = {
        new NhanVien { MaNV = "NV01", Hoten = "Tran Tien Minh", Namsinh = 2004, Phongban = "Ky thuat", LuongCB = 15000000, Thuong = 3000000 },
        new NhanVien { MaNV = "NV02", Hoten = "Nguyen Van A", Namsinh = 2003, Phongban = "Ke toan", LuongCB = 11000000, Thuong = 2000000 },
        new NhanVien { MaNV = "NV03", Hoten = "Le Thi B", Namsinh = 2004, Phongban = "Ky thuat", LuongCB = 18000000, Thuong = 4000000 },
        new NhanVien { MaNV = "NV04", Hoten = "Hoang Van C", Namsinh = 2002, Phongban = "Hanh chinh", LuongCB = 11000000, Thuong = 1500000 }
    };

    for (int i = 0; i < n; i++)
    {
        NhanVien s = (i < sample.Length) ? sample[i] : new NhanVien { MaNV = $"NV{i+1:D2}", Hoten = $"Nhan Vien {i+1}", Namsinh = 2000, Phongban = "Ky thuat", LuongCB = 12000000, Thuong = 1000000 };
        Console.WriteLine($"Nhap thong tin nhan vien thu {i + 1}:");
        DS[i].MaNV = GetString("Ma NV: ", s.MaNV, interactive);
        DS[i].Hoten = GetString("Ho ten: ", s.Hoten, interactive);
        DS[i].Namsinh = GetInt("Nam sinh: ", s.Namsinh, interactive);
        DS[i].Phongban = GetString("Phong ban: ", s.Phongban, interactive);
        DS[i].LuongCB = GetDouble("Luong CB: ", s.LuongCB, interactive);
        DS[i].Thuong = GetInt("Thuong: ", s.Thuong, interactive);
    }

    static void InThongTin(NhanVien nv, double luongHienThi)
    {
        double thucLinh = nv.Thuong + luongHienThi;
        Console.WriteLine($"{nv.MaNV,-8} | {nv.Hoten,-18} | {nv.Namsinh,-6} | {nv.Phongban,-12} | {luongHienThi,-12:N0} | {nv.Thuong,-10:N0} | {thucLinh,-12:N0}");
    }

    // a. Tinh tong thuc linh thang cua tat ca NV
    long tongThucLinh = 0;
    for (int i = 0; i < DS.Length; i++)
    {
        tongThucLinh += (long)(DS[i].LuongCB + DS[i].Thuong);
    }
    Console.WriteLine($"\na. Tong thuc linh thang cua tat ca nhan vien: {tongThucLinh:N0} VND");

    // b. In danh sach NV co luong co ban thap nhat
    double minLuong = double.MaxValue;
    for (int i = 0; i < DS.Length; i++)
    {
        if (DS[i].LuongCB < minLuong)
            minLuong = DS[i].LuongCB;
    }
    Console.WriteLine("\nb. Danh sach nhan vien co luong co ban thap nhat:");
    Console.WriteLine($"{"Ma NV",-8} | {"Ho ten",-18} | {"Nam",-6} | {"Phong ban",-12} | {"Luong CB",-12} | {"Thuong",-10} | {"Thuc linh",-12}");
    Console.WriteLine(new string('-', 90));
    for (int i = 0; i < DS.Length; i++)
    {
        if (Math.Abs(DS[i].LuongCB - minLuong) < 0.001)
        {
            InThongTin(DS[i], DS[i].LuongCB);
        }
    }

    // c. Dem so luong NV co muc luong >= 1200000
    int demLuong = 0;
    for (int i = 0; i < DS.Length; i++)
    {
        if (DS[i].LuongCB >= 1200000)
            demLuong++;
    }
    Console.WriteLine($"\nc. So luong nhan vien co muc luong >= 1200000: {demLuong}");

    // d. Sap xep tang dan theo phong ban, neu trung thi giam dan theo ma NV
    for (int i = 0; i < DS.Length - 1; i++)
    {
        for (int j = i + 1; j < DS.Length; j++)
        {
            int cmpPhong = string.Compare(DS[i].Phongban, DS[j].Phongban, StringComparison.OrdinalIgnoreCase);
            if (cmpPhong > 0 || (cmpPhong == 0 && string.Compare(DS[i].MaNV, DS[j].MaNV, StringComparison.OrdinalIgnoreCase) < 0))
            {
                NhanVien temp = DS[i];
                DS[i] = DS[j];
                DS[j] = temp;
            }
        }
    }
    Console.WriteLine("\nd. Danh sach nhan vien theo phong ban (tang dan) va ma NV (giam dan):");
    Console.WriteLine($"{"Ma NV",-8} | {"Ho ten",-18} | {"Nam",-6} | {"Phong ban",-12} | {"Luong CB",-12} | {"Thuong",-10} | {"Thuc linh",-12}");
    Console.WriteLine(new string('-', 90));
    for (int i = 0; i < DS.Length; i++)
    {
        InThongTin(DS[i], DS[i].LuongCB);
    }

    // e. Cap nhat tang luong tat ca nhan vien len 5%
    for (int i = 0; i < DS.Length; i++)
    {
        DS[i].LuongCB *= 1.05;
    }
    Console.WriteLine("\ne. Danh sach nhan vien sau khi tang luong 5%:");
    Console.WriteLine($"{"Ma NV",-8} | {"Ho ten",-18} | {"Nam",-6} | {"Phong ban",-12} | {"Luong CB",-12} | {"Thuong",-10} | {"Thuc linh",-12}");
    Console.WriteLine(new string('-', 90));
    for (int i = 0; i < DS.Length; i++)
    {
        InThongTin(DS[i], DS[i].LuongCB);
    }
}
#endregion

#region Bài 3: Ma trận
static void Bai3(bool interactive)
{
    int m = GetInt("Nhap so hang m: ", 3, interactive);
    int n = GetInt("Nhap so cot n: ", 3, interactive);
    int[,] a = new int[m, n];

    int[,] sample = {
        { 1, 2, 3 },
        { 4, 5, 6 },
        { 7, 8, 9 }
    };

    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < n; j++)
        {
            int def = (i < 3 && j < 3) ? sample[i, j] : (i + 1) * 10 + (j + 1);
            a[i, j] = GetInt($"Nhap a[{i},{j}] = ", def, interactive);
        }
    }

    // In ma tran
    Console.WriteLine("Ma tran vua nhap:");
    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < n; j++)
        {
            Console.Write($"{a[i, j],4} ");
        }
        Console.WriteLine();
    }

    // a. Tinh tong phan tu ma tran
    int tong = 0;
    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < n; j++)
        {
            tong += a[i, j];
        }
    }
    Console.WriteLine($"a. Tong phan tu ma tran = {tong}");

    // b. Tim gia tri duong nho nhat ma tran
    int minDuong = int.MaxValue;
    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < n; j++)
        {
            if (a[i, j] > 0 && a[i, j] < minDuong)
            {
                minDuong = a[i, j];
            }
        }
    }
    if (minDuong == int.MaxValue)
        Console.WriteLine("b. Khong co gia tri duong trong ma tran.");
    else
        Console.WriteLine($"b. Gia tri duong nho nhat ma tran = {minDuong}");

    // c. Tinh tong phan tu nam tren duong cheo phu
    int tongCheoPhu = 0;
    for (int i = 0; i < m; i++)
    {
        for (int j = 0; j < n; j++)
        {
            if (i + j == n - 1)
            {
                tongCheoPhu += a[i, j];
            }
        }
    }
    Console.WriteLine($"c. Tong phan tu tren duong cheo phu = {tongCheoPhu}");

    // d. Kiem tra xem cac phan tu tren duong cheo chinh co tang dan hay khong
    int minDim = Math.Min(m, n);
    bool tangDan = true;
    for (int i = 0; i < minDim - 1; i++)
    {
        if (a[i, i] >= a[i + 1, i + 1])
        {
            tangDan = false;
            break;
        }
    }
    if (tangDan)
        Console.WriteLine("d. Cac phan tu tren duong cheo chinh tang dan");
    else
        Console.WriteLine("d. Cac phan tu tren duong cheo chinh khong tang dan");
}
#endregion

#region Bài 4: Danh sách liên kết đơn (DSLKD 1)
static void Bai4(bool interactive)
{
    Node4? pHead = null;

    void ThemCuoi(int giaTri)
    {
        Node4 moi = new Node4(giaTri);
        if (pHead == null)
        {
            pHead = moi;
            return;
        }
        Node4 p = pHead;
        while (p.Next != null)
        {
            p = p.Next;
        }
        p.Next = moi;
    }

    void InDanhSach()
    {
        Node4? p = pHead;
        while (p != null)
        {
            Console.Write(p.Data + " -> ");
            p = p.Next;
        }
        Console.WriteLine("null");
    }

    int n = GetInt("Nhap so phan tu n: ", 6, interactive);
    int[] sampleVals = { 15, -4, 7, 2, 7, 20 };

    for (int i = 0; i < n; i++)
    {
        int def = (i < sampleVals.Length) ? sampleVals[i] : (i + 1);
        int giaTri = GetInt($"Nhap gia tri phan tu thu {i + 1}: ", def, interactive);
        ThemCuoi(giaTri);
    }

    Console.Write("Danh sach ban dau: ");
    InDanhSach();

    // a. Dem xem co bao nhieu so bang x
    int x = GetInt("Nhap gia tri x can dem: ", 7, interactive);
    int dem = 0;
    Node4? pCur = pHead;
    while (pCur != null)
    {
        if (pCur.Data == x) dem++;
        pCur = pCur.Next;
    }
    Console.WriteLine($"a. So luong phan tu bang {x} trong danh sach la: {dem}");

    // b. Tim phan tu duong nho nhat
    int minDuong = int.MaxValue;
    pCur = pHead;
    while (pCur != null)
    {
        if (pCur.Data > 0 && pCur.Data < minDuong)
        {
            minDuong = pCur.Data;
        }
        pCur = pCur.Next;
    }
    if (minDuong == int.MaxValue)
        Console.WriteLine("b. Khong co phan tu duong trong danh sach.");
    else
        Console.WriteLine($"b. Phan tu duong nho nhat trong danh sach la: {minDuong}");

    // c. Xoa phan tu x xuat hien dau tien
    int xoa = GetInt("Nhap gia tri x can xoa: ", 7, interactive);
    Node4? pNode = pHead;
    Node4? tNode = null;
    while (pNode != null && pNode.Data != xoa)
    {
        tNode = pNode;
        pNode = pNode.Next;
    }
    if (pNode == null)
    {
        Console.WriteLine($"c. Khong tim thay phan tu {xoa} trong danh sach.");
    }
    else
    {
        if (pNode == pHead)
        {
            pHead = pHead.Next;
        }
        else
        {
            tNode!.Next = pNode.Next;
        }
        Console.WriteLine($"c. Da xoa phan tu {xoa} xuat hien dau tien.");
    }
    Console.Write("Danh sach sau khi xoa: ");
    InDanhSach();
}
#endregion

#region Bài 5: Danh sách liên kết đơn (DSLKD 2)
static void Bai5(bool interactive)
{
    Node5? l = null;

    void ThemCuoi(int giaTri)
    {
        Node5 moi = new Node5(giaTri);
        if (l == null)
        {
            l = moi;
            return;
        }
        Node5 p = l;
        while (p.Next != null)
        {
            p = p.Next;
        }
        p.Next = moi;
    }

    void InDanhSach()
    {
        Node5? p = l;
        while (p != null)
        {
            Console.Write(p.Data + " -> ");
            p = p.Next;
        }
        Console.WriteLine("null");
    }

    bool KTNT(int val)
    {
        if (val < 2) return false;
        for (int i = 2; i * i <= val; i++)
        {
            if (val % i == 0) return false;
        }
        return true;
    }

    int n = GetInt("Nhap so phan tu n: ", 8, interactive);
    int[] sampleVals = { 12, -5, 7, 0, 11, -3, 0, 19 };

    for (int i = 0; i < n; i++)
    {
        int def = (i < sampleVals.Length) ? sampleVals[i] : (i + 1);
        int giaTri = GetInt($"Nhap gia tri phan tu thu {i + 1}: ", def, interactive);
        ThemCuoi(giaTri);
    }

    Console.WriteLine("Danh sach vua nhap:");
    InDanhSach();

    // a. Tim max
    int max = int.MinValue;
    Node5? pCur = l;
    while (pCur != null)
    {
        if (pCur.Data > max) max = pCur.Data;
        pCur = pCur.Next;
    }
    Console.WriteLine($"a. Phan tu lon nhat trong danh sach: {max}");

    // b. Tinh tong
    int tong = 0;
    pCur = l;
    while (pCur != null)
    {
        tong += pCur.Data;
        pCur = pCur.Next;
    }
    Console.WriteLine($"b. Tong cac phan tu trong danh sach: {tong}");

    // c. Dem so nguyen to
    int demNT = 0;
    pCur = l;
    while (pCur != null)
    {
        if (KTNT(pCur.Data)) demNT++;
        pCur = pCur.Next;
    }
    Console.WriteLine($"c. So luong so nguyen to trong danh sach: {demNT}");

    // d. Dem am, 0, duong
    int demAm = 0, demDuong = 0, demKhong = 0;
    pCur = l;
    while (pCur != null)
    {
        if (pCur.Data < 0) demAm++;
        else if (pCur.Data > 0) demDuong++;
        else demKhong++;
        pCur = pCur.Next;
    }
    Console.WriteLine($"d. So am: {demAm} | So bang 0: {demKhong} | So duong: {demDuong}");

    // e. Dem so luong bang x
    int x = GetInt("Nhap gia tri x can dem: ", 0, interactive);
    int demX = 0;
    pCur = l;
    while (pCur != null)
    {
        if (pCur.Data == x) demX++;
        pCur = pCur.Next;
    }
    Console.WriteLine($"e. So luong phan tu bang {x} trong danh sach: {demX}");

    // f. Tim phan tu duong nho nhat
    int minDuong = int.MaxValue;
    pCur = l;
    while (pCur != null)
    {
        if (pCur.Data > 0 && pCur.Data < minDuong)
        {
            minDuong = pCur.Data;
        }
        pCur = pCur.Next;
    }
    if (minDuong == int.MaxValue)
        Console.WriteLine("f. Khong co so duong trong danh sach.");
    else
        Console.WriteLine($"f. Phan tu duong nho nhat trong danh sach: {minDuong}");
}
#endregion

#region Types
struct NhanVien
{
    public string MaNV;
    public string Hoten;
    public int Namsinh;
    public string Phongban;
    public double LuongCB;
    public int Thuong;
}

class Node4
{
    public int Data;
    public Node4? Next;

    public Node4(int data)
    {
        Data = data;
        Next = null;
    }
}

class Node5
{
    public int Data;
    public Node5? Next;

    public Node5(int data)
    {
        Data = data;
        Next = null;
    }
}
#endregion
