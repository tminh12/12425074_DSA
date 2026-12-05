using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Node root = TaoCayMau();

Console.WriteLine("=== Bài 1 ===");
Bai1(root);

Console.WriteLine("\n=== Bài 2 ===");
Bai2(root);

Console.WriteLine("\n=== Bài 3 ===");
Bai3(root);

Console.WriteLine("\n=== Bài 4 ===");
Bai4(root);

Console.WriteLine("\n=== Bài 5 ===");
Bai5(root);

Console.WriteLine("\n=== Bài 6 ===");
Bai6(root);

Console.WriteLine("\n=== Bài 7 ===");
Bai7(root);

Console.WriteLine("\n=== Bài 8 ===");
Bai8(root);

#region Khởi tạo cây mẫu
static Node TaoCayMau()
{
    Node root = new Node(10);
    root.pLeft = new Node(6);
    root.pRight = new Node(15);
    root.pLeft.pLeft = new Node(3);
    root.pLeft.pRight = new Node(8);
    root.pRight.pRight = new Node(20);
    return root;
}
#endregion

#region Bài 1: Đếm tổng số nút trên cây nhị phân
static int DemSoNut(Node? root)
{
    if (root == null)
        return 0;
    return 1 + DemSoNut(root.pLeft) + DemSoNut(root.pRight);
}

static void Bai1(Node root)
{
    Console.WriteLine("Tổng số nút trên cây nhị phân: " + DemSoNut(root));
}
#endregion

#region Bài 2: Tính tổng giá trị các nút trên cây
static int TinhTong(Node? root)
{
    if (root == null)
        return 0;
    return root.info + TinhTong(root.pLeft) + TinhTong(root.pRight);
}

static void Bai2(Node root)
{
    Console.WriteLine("Tổng giá trị các nút trên cây: " + TinhTong(root));
}
#endregion

#region Bài 3: Hiển thị giá trị các nút trên cây
static void HienThi(Node? root)
{
    if (root != null)
    {
        Console.Write(root.info + " ");
        HienThi(root.pLeft);
        HienThi(root.pRight);
    }
}

static void Bai3(Node root)
{
    Console.Write("Giá trị các nút trên cây: ");
    HienThi(root);
    Console.WriteLine();
}
#endregion

#region Bài 4: Hiển thị các nút có giá trị chẵn trên cây
static void HienThiChan(Node? root)
{
    if (root != null)
    {
        if (root.info % 2 == 0)
            Console.Write(root.info + " ");
        HienThiChan(root.pLeft);
        HienThiChan(root.pRight);
    }
}

static void Bai4(Node root)
{
    Console.Write("Các nút có giá trị chẵn trên cây: ");
    HienThiChan(root);
    Console.WriteLine();
}
#endregion

#region Bài 5: Đếm số lượng nút có giá trị chẵn
static int DemNutChan(Node? root)
{
    if (root == null)
        return 0;
    int dem = (root.info % 2 == 0) ? 1 : 0;
    return dem + DemNutChan(root.pLeft) + DemNutChan(root.pRight);
}

static void Bai5(Node root)
{
    Console.WriteLine("Số lượng nút có giá trị chẵn: " + DemNutChan(root));
}
#endregion

#region Bài 6: Đếm số con của một nút
static int DemSoCon(Node? p)
{
    if (p == null)
        return 0;
    int soCon = 0;
    if (p.pLeft != null) soCon++;
    if (p.pRight != null) soCon++;
    return soCon;
}

static void Bai6(Node root)
{
    Console.WriteLine("Số con của nút gốc (10): " + DemSoCon(root));
    Console.WriteLine("Số con của nút (15): " + DemSoCon(root.pRight));
    Console.WriteLine("Số con của nút lá (3): " + DemSoCon(root.pLeft?.pLeft));
}
#endregion

#region Bài 7: Hiển thị các nút trên cây con trái của gốc
static void HienThiCayConTrai(Node? root)
{
    if (root != null && root.pLeft != null)
    {
        HienThi(root.pLeft);
    }
    else
    {
        Console.Write("Cây không có cây con trái.");
    }
}

static void Bai7(Node root)
{
    Console.Write("Các nút trên cây con trái của gốc: ");
    HienThiCayConTrai(root);
    Console.WriteLine();
}
#endregion

#region Bài 8: Duyệt cây theo Preorder (NLR), Inorder (LNR), Postorder (LRN)
static void Preorder(Node? node)
{
    if (node != null)
    {
        Console.Write(node.info + " ");
        Preorder(node.pLeft);
        Preorder(node.pRight);
    }
}

static void Inorder(Node? node)
{
    if (node != null)
    {
        Inorder(node.pLeft);
        Console.Write(node.info + " ");
        Inorder(node.pRight);
    }
}

static void Postorder(Node? node)
{
    if (node != null)
    {
        Postorder(node.pLeft);
        Postorder(node.pRight);
        Console.Write(node.info + " ");
    }
}

static void Bai8(Node root)
{
    Console.Write("1. Duyệt Tiền thứ tự (NLR): ");
    Preorder(root);

    Console.Write("\n2. Duyệt Trung thứ tự (LNR): ");
    Inorder(root);

    Console.Write("\n3. Duyệt Hậu thứ tự (LRN): ");
    Postorder(root);
    Console.WriteLine();
}
#endregion

#region Types
class Node
{
    public int info;
    public Node? pLeft;
    public Node? pRight;

    public Node(int data)
    {
        info = data;
        pLeft = null;
        pRight = null;
    }
}
#endregion
