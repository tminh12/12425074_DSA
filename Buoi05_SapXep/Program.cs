using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

bool interactive = args.Length > 0 && (args[0] == "-i" || args[0] == "--interactive");

Console.WriteLine("=== Bài 1 ===");
Bai1(interactive);

Console.WriteLine("\n=== Bài 2 ===");
Bai2(interactive);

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

static SinhVien[] NhapDanhSach(bool interactive)
{
    SinhVien[] sample =
    {
        new SinhVien { MaSV = "12425074", HoTen = "Trần Tiến Minh", Diem1 = 8.5, Diem2 = 9.0, Diem3 = 8.8 },
        new SinhVien { MaSV = "12425001", HoTen = "Nguyễn Văn An", Diem1 = 7.0, Diem2 = 7.5, Diem3 = 8.0 },
        new SinhVien { MaSV = "12425015", HoTen = "Lê Thị Bình", Diem1 = 9.0, Diem2 = 9.5, Diem3 = 9.2 },
        new SinhVien { MaSV = "12425032", HoTen = "Phạm Hoàng Dũng", Diem1 = 6.5, Diem2 = 7.0, Diem3 = 6.8 }
    };

    int n = GetInt("Nhập số lượng sinh viên n = ", sample.Length, interactive);
    SinhVien[] ds = new SinhVien[n];

    for (int i = 0; i < n; i++)
    {
        SinhVien def = i < sample.Length
            ? sample[i]
            : new SinhVien { MaSV = $"12425{i + 1:D3}", HoTen = $"Sinh viên {i + 1}", Diem1 = 7.0, Diem2 = 7.5, Diem3 = 8.0 };

        Console.WriteLine($"\nNhập sinh viên thứ {i + 1}:");
        ds[i].MaSV = GetString("Mã sinh viên: ", def.MaSV, interactive);
        ds[i].HoTen = GetString("Họ tên sinh viên: ", def.HoTen, interactive);
        ds[i].Diem1 = GetDouble("Điểm môn 1: ", def.Diem1, interactive);
        ds[i].Diem2 = GetDouble("Điểm môn 2: ", def.Diem2, interactive);
        ds[i].Diem3 = GetDouble("Điểm môn 3: ", def.Diem3, interactive);

        ds[i].DiemTB = (ds[i].Diem1 + ds[i].Diem2 + ds[i].Diem3) / 3.0;
    }
    return ds;
}

static void InDanhSach(SinhVien[] arr)
{
    Console.WriteLine($"{"Mã SV",-10} | {"Họ tên",-22} | {"Môn 1",-6} | {"Môn 2",-6} | {"Môn 3",-6} | {"ĐTB",-6}");
    Console.WriteLine(new string('-', 70));
    foreach (SinhVien sv in arr)
    {
        Console.WriteLine($"{sv.MaSV,-10} | {sv.HoTen,-22} | {sv.Diem1,-6:F1} | {sv.Diem2,-6:F1} | {sv.Diem3,-6:F1} | {sv.DiemTB,-6:F2}");
    }
}
#endregion

#region Bài 1: Sắp xếp danh sách sinh viên theo ĐTB giảm dần (Selection Sort)
static void SelectionSortGiamDan(SinhVien[] arr)
{
    int n = arr.Length;
    for (int i = 0; i < n - 1; i++)
    {
        int maxIndex = i;
        for (int j = i + 1; j < n; j++)
        {
            if (arr[j].DiemTB > arr[maxIndex].DiemTB)
            {
                maxIndex = j;
            }
        }

        SinhVien temp = arr[i];
        arr[i] = arr[maxIndex];
        arr[maxIndex] = temp;
    }
}

static void Bai1(bool interactive)
{
    SinhVien[] dsSV = NhapDanhSach(interactive);
    SelectionSortGiamDan(dsSV);

    Console.WriteLine("\nDANH SÁCH SINH VIÊN SAU KHI SẮP XẾP ĐTB TỪ CAO XUỐNG THẤP:");
    InDanhSach(dsSV);
}
#endregion

#region Bài 2: Sắp xếp danh sách sinh viên tăng dần theo Họ tên (Selection Sort)
static void SapXepTheoHoTen(SinhVien[] arr)
{
    int n = arr.Length;
    for (int i = 0; i < n - 1; i++)
    {
        int minIndex = i;
        for (int j = i + 1; j < n; j++)
        {
            if (arr[j].HoTen.CompareTo(arr[minIndex].HoTen) < 0)
            {
                minIndex = j;
            }
        }

        SinhVien temp = arr[i];
        arr[i] = arr[minIndex];
        arr[minIndex] = temp;
    }
}

static void Bai2(bool interactive)
{
    SinhVien[] dsSV = NhapDanhSach(interactive);
    SapXepTheoHoTen(dsSV);

    Console.WriteLine("\nDANH SÁCH SINH VIÊN SAU KHI SẮP XẾP THEO HỌ TÊN:");
    InDanhSach(dsSV);
}
#endregion

#region Types
struct SinhVien
{
    public string MaSV;
    public string HoTen;
    public double Diem1;
    public double Diem2;
    public double Diem3;
    public double DiemTB;
}
#endregion
