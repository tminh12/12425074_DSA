# Buổi 02 – Danh sách

Họ tên: Trần Tiến Minh · MSV: 12425074

## Bài đã làm
Bài 1, 2, 3, 4, 5

## Cách chạy
```bash
dotnet run --project Buoi02_DanhSach
```

## Kết quả chạy
```
=== Bài 1 ===
Nhap so phan tu n: 5
Nhap a[0] = 12
Nhap a[1] = 5
Nhap a[2] = 8
Nhap a[3] = 23
Nhap a[4] = 17
Danh sach vua nhap: 12 5 8 23 17 
Nhap phan tu x can chen: 99
Nhap vi tri k can chen: 3
Danh sach sau khi chen: 12 5 99 8 23 17 

=== Bài 2 ===
Nhap so luong nhan vien: 4
Nhap thong tin nhan vien thu 1:
Ma NV: NV01
Ho ten: Tran Tien Minh
Nam sinh: 2004
Phong ban: Ky thuat
Luong CB: 15000000
Thuong: 3000000
Nhap thong tin nhan vien thu 2:
Ma NV: NV02
Ho ten: Nguyen Van A
Nam sinh: 2003
Phong ban: Ke toan
Luong CB: 11000000
Thuong: 2000000
Nhap thong tin nhan vien thu 3:
Ma NV: NV03
Ho ten: Le Thi B
Nam sinh: 2004
Phong ban: Ky thuat
Luong CB: 18000000
Thuong: 4000000
Nhap thong tin nhan vien thu 4:
Ma NV: NV04
Ho ten: Hoang Van C
Nam sinh: 2002
Phong ban: Hanh chinh
Luong CB: 11000000
Thuong: 1500000

a. Tong thuc linh thang cua tat ca nhan vien: 65,500,000 VND

b. Danh sach nhan vien co luong co ban thap nhat:
Ma NV    | Ho ten             | Nam    | Phong ban    | Luong CB     | Thuong     | Thuc linh   
------------------------------------------------------------------------------------------
NV02     | Nguyen Van A       | 2003   | Ke toan      | 11,000,000   | 2,000,000  | 13,000,000  
NV04     | Hoang Van C        | 2002   | Hanh chinh   | 11,000,000   | 1,500,000  | 12,500,000  

c. So luong nhan vien co muc luong >= 1200000: 4

d. Danh sach nhan vien theo phong ban (tang dan) va ma NV (giam dan):
Ma NV    | Ho ten             | Nam    | Phong ban    | Luong CB     | Thuong     | Thuc linh   
------------------------------------------------------------------------------------------
NV04     | Hoang Van C        | 2002   | Hanh chinh   | 11,000,000   | 1,500,000  | 12,500,000  
NV02     | Nguyen Van A       | 2003   | Ke toan      | 11,000,000   | 2,000,000  | 13,000,000  
NV03     | Le Thi B           | 2004   | Ky thuat     | 18,000,000   | 4,000,000  | 22,000,000  
NV01     | Tran Tien Minh     | 2004   | Ky thuat     | 15,000,000   | 3,000,000  | 18,000,000  

e. Danh sach nhan vien sau khi tang luong 5%:
Ma NV    | Ho ten             | Nam    | Phong ban    | Luong CB     | Thuong     | Thuc linh   
------------------------------------------------------------------------------------------
NV04     | Hoang Van C        | 2002   | Hanh chinh   | 11,550,000   | 1,500,000  | 13,050,000  
NV02     | Nguyen Van A       | 2003   | Ke toan      | 11,550,000   | 2,000,000  | 13,550,000  
NV03     | Le Thi B           | 2004   | Ky thuat     | 18,900,000   | 4,000,000  | 22,900,000  
NV01     | Tran Tien Minh     | 2004   | Ky thuat     | 15,750,000   | 3,000,000  | 18,750,000  

=== Bài 3 ===
Nhap so hang m: 3
Nhap so cot n: 3
Nhap a[0,0] = 1
Nhap a[0,1] = 2
Nhap a[0,2] = 3
Nhap a[1,0] = 4
Nhap a[1,1] = 5
Nhap a[1,2] = 6
Nhap a[2,0] = 7
Nhap a[2,1] = 8
Nhap a[2,2] = 9
Ma tran vua nhap:
   1    2    3 
   4    5    6 
   7    8    9 
a. Tong phan tu ma tran = 45
b. Gia tri duong nho nhat ma tran = 1
c. Tong phan tu tren duong cheo phu = 15
d. Cac phan tu tren duong cheo chinh tang dan

=== Bài 4 ===
Nhap so phan tu n: 6
Nhap gia tri phan tu thu 1: 15
Nhap gia tri phan tu thu 2: -4
Nhap gia tri phan tu thu 3: 7
Nhap gia tri phan tu thu 4: 2
Nhap gia tri phan tu thu 5: 7
Nhap gia tri phan tu thu 6: 20
Danh sach ban dau: 15 -> -4 -> 7 -> 2 -> 7 -> 20 -> null
Nhap gia tri x can dem: 7
a. So luong phan tu bang 7 trong danh sach la: 2
b. Phan tu duong nho nhat trong danh sach la: 2
Nhap gia tri x can xoa: 7
c. Da xoa phan tu 7 xuat hien dau tien.
Danh sach sau khi xoa: 15 -> -4 -> 2 -> 7 -> 20 -> null

=== Bài 5 ===
Nhap so phan tu n: 8
Nhap gia tri phan tu thu 1: 12
Nhap gia tri phan tu thu 2: -5
Nhap gia tri phan tu thu 3: 7
Nhap gia tri phan tu thu 4: 0
Nhap gia tri phan tu thu 5: 11
Nhap gia tri phan tu thu 6: -3
Nhap gia tri phan tu thu 7: 0
Nhap gia tri phan tu thu 8: 19
Danh sach vua nhap:
12 -> -5 -> 7 -> 0 -> 11 -> -3 -> 0 -> 19 -> null
a. Phan tu lon nhat trong danh sach: 19
b. Tong cac phan tu trong danh sach: 41
c. So luong so nguyen to trong danh sach: 3
d. So am: 2 | So bang 0: 2 | So duong: 4
Nhap gia tri x can dem: 0
e. So luong phan tu bang 0 trong danh sach: 2
f. Phan tu duong nho nhat trong danh sach: 7
```
