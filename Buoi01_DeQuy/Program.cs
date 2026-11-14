using System;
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

Console.WriteLine("\n=== Bài 6 ===");
Bai6(interactive);

Console.WriteLine("\n=== Bài 7 ===");
Bai7(interactive);

Console.WriteLine("\n=== Bài 8 ===");
Bai8(interactive);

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
#endregion

#region Bài 1: S(n) = 1 + 2 + ... + n
static int S1(int n)
{
    if (n <= 1)
    {
        return 1;
    }
    else
    {
        return n + S1(n - 1);
    }
}

static void Bai1(bool interactive)
{
    int n = GetInt("Nhap n: ", 5, interactive);
    Console.WriteLine($"Tong S({n}) = {S1(n)}");
}
#endregion

#region Bài 2: S(n) = 1^2 + 2^2 + ... + n^2
static int S2(int n)
{
    if (n <= 1)
    {
        return 1;
    }
    else
    {
        return S2(n - 1) + n * n;
    }
}

static void Bai2(bool interactive)
{
    int n = GetInt("Nhap n: ", 5, interactive);
    Console.WriteLine($"Tong S({n}) = {S2(n)}");
}
#endregion

#region Bài 3: S(n) = 1 + 1/2 + ... + 1/n
static double S3(int n)
{
    if (n <= 1)
    {
        return 1.0;
    }
    else
    {
        return S3(n - 1) + 1.0 / n;
    }
}

static void Bai3(bool interactive)
{
    int n = GetInt("Nhap n: ", 5, interactive);
    Console.WriteLine($"Tong S({n}) = {S3(n)}");
}
#endregion

#region Bài 4: x^n
static int LUYTHUA(int x, int n)
{
    if (n <= 0)
    {
        return 1;
    }
    else
    {
        return x * LUYTHUA(x, n - 1);
    }
}

static void Bai4(bool interactive)
{
    int x = GetInt("Nhap x: ", 2, interactive);
    int n = GetInt("Nhap n: ", 5, interactive);
    Console.WriteLine($"{x}^{n} = {LUYTHUA(x, n)}");
}
#endregion

#region Bài 5: Uoc le lon nhat
static int UocLeMax(int n)
{
    if (n <= 0)
    {
        return 0;
    }
    if (n % 2 == 1)
    {
        return n;
    }
    else
    {
        return UocLeMax(n / 2);
    }
}

static void Bai5(bool interactive)
{
    int n = GetInt("Nhap n: ", 40, interactive);
    Console.WriteLine($"Uoc le lon nhat cua {n} la: {UocLeMax(n)}");
}
#endregion

#region Bài 6: UCLN(a, b)
static int UCLN(int a, int b)
{
    if (b == 0)
    {
        return a;
    }
    if (a % b == 0)
    {
        return b;
    }
    else
    {
        return UCLN(b, a % b);
    }
}

static void Bai6(bool interactive)
{
    int a = GetInt("Nhap a: ", 48, interactive);
    int b = GetInt("Nhap b: ", 18, interactive);
    Console.WriteLine($"UCLN cua {a} va {b} la: {UCLN(a, b)}");
}
#endregion

#region Bài 7: Dem so chu so
static int SoChuSo(int n)
{
    if (n == 0)
    {
        return 0;
    }
    else
    {
        return SoChuSo(n / 10) + 1;
    }
}

static void Bai7(bool interactive)
{
    int n = GetInt("Nhap n: ", 12425074, interactive);
    Console.WriteLine($"So chu so cua {n} = {SoChuSo(n)}");
}
#endregion

#region Bài 8: Tong can bac hai
static double S8(int i, int n)
{
    if (i == n)
    {
        return Math.Sqrt(n);
    }
    else
    {
        return Math.Sqrt(i) + S8(i + 1, n);
    }
}

static void Bai8(bool interactive)
{
    int n = GetInt("Nhap n: ", 5, interactive);
    Console.WriteLine($"Tong S({n}) = {S8(1, n)}");
}
#endregion
