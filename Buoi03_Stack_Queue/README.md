# Buổi 03 – Stack và Queue

Họ tên: Trần Tiến Minh · MSV: 12425074

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6

## Cách chạy
```bash
dotnet run --project Buoi03_Stack_Queue
```

## Kết quả chạy
```
=== Bài 1 ===
Kiem tra bieu thuc: "{[(a + b) * c] - d}"
 -> Bieu thuc hop le.
Kiem tra bieu thuc: "((a + b) * (c - d))"
 -> Bieu thuc hop le.
Kiem tra bieu thuc: "{[a + b) * c]}"
 -> Bieu thuc khong hop le.
Kiem tra bieu thuc: "(a + b]"
 -> Bieu thuc khong hop le.

=== Bài 2 ===
Trang ban dau: Trang chu (Home)

[Action] Truy cap trang moi: google.com
 -> Trang hien tai: google.com (Back stack: 1, Forward stack: 0)

[Action] Truy cap trang moi: github.com/tminh12
 -> Trang hien tai: github.com/tminh12 (Back stack: 2, Forward stack: 0)

[Action] Truy cap trang moi: utehy.edu.vn
 -> Trang hien tai: utehy.edu.vn (Back stack: 3, Forward stack: 0)

[Action] Bấm 'Back'
 -> Quay ve: github.com/tminh12 (Back stack: 2, Forward stack: 1)

[Action] Bấm 'Back'
 -> Quay ve: google.com (Back stack: 1, Forward stack: 2)

[Action] Bấm 'Forward'
 -> Chuyen tiep toi: github.com/tminh12 (Back stack: 2, Forward stack: 1)

[Action] Truy cap trang moi: stackoverflow.com
 -> Trang hien tai: stackoverflow.com (Back stack: 3, Forward stack: 0)

[Action] Bấm 'Back'
 -> Quay ve: github.com/tminh12 (Back stack: 2, Forward stack: 1)

=== Bài 3 ===

 CALL: Goi [Ham: Main() | Tham so: args = [] | Dia chi tra ve: He dieu hanh (OS)]
   Trang thai (Call) Stack hien tai (tu dinh xuong day):
   | [Ham: Main() | Tham so: args = [] | Dia chi tra ve: He dieu hanh (OS)]

 CALL: Goi [Ham: TinhTong(a, b) | Tham so: a = 3, b = 5 | Dia chi tra ve: Main() - dong 12]
   Trang thai (Call) Stack hien tai (tu dinh xuong day):
   | [Ham: TinhTong(a, b) | Tham so: a = 3, b = 5 | Dia chi tra ve: Main() - dong 12]
   | [Ham: Main() | Tham so: args = [] | Dia chi tra ve: He dieu hanh (OS)]

 CALL: Goi [Ham: KiemTraSo(x) | Tham so: x = 3 | Dia chi tra ve: TinhTong() - dong 25]
   Trang thai (Call) Stack hien tai (tu dinh xuong day):
   | [Ham: KiemTraSo(x) | Tham so: x = 3 | Dia chi tra ve: TinhTong() - dong 25]
   | [Ham: TinhTong(a, b) | Tham so: a = 3, b = 5 | Dia chi tra ve: Main() - dong 12]
   | [Ham: Main() | Tham so: args = [] | Dia chi tra ve: He dieu hanh (OS)]

 RETURN: Ket thuc KiemTraSo(x), quay ve TinhTong() - dong 25
   Trang thai (Call) Stack hien tai (tu dinh xuong day):
   | [Ham: TinhTong(a, b) | Tham so: a = 3, b = 5 | Dia chi tra ve: Main() - dong 12]
   | [Ham: Main() | Tham so: args = [] | Dia chi tra ve: He dieu hanh (OS)]

 RETURN: Ket thuc TinhTong(a, b), quay ve Main() - dong 12
   Trang thai (Call) Stack hien tai (tu dinh xuong day):
   | [Ham: Main() | Tham so: args = [] | Dia chi tra ve: He dieu hanh (OS)]

 RETURN: Ket thuc Main(), quay ve He dieu hanh (OS)
   Trang thai (Call) Stack hien tai (tu dinh xuong day):
   (Rong)

=== Bài 4 ===
Mô phỏng hàng đợi in ấn (Queue):
[Enqueue] Da them 'Bao cao thuc hanh CTDL&GT - Buoi03.docx' vao hang doi in.
[Enqueue] Da them 'Slide thuyet trinh Do hoa may tinh.pptx' vao hang doi in.
[Enqueue] Da them 'De thi thu mon He dieu hanh.pdf' vao hang doi in.

--- Danh sach tai lieu cho in (Tong so: 3) ---
   1. Bao cao thuc hanh CTDL&GT - Buoi03.docx
   2. Slide thuyet trinh Do hoa may tinh.pptx
   3. De thi thu mon He dieu hanh.pdf

[Dequeue] May in dang in va hoan tat: 'Bao cao thuc hanh CTDL&GT - Buoi03.docx'
[Enqueue] Da them 'Tai lieu huong dan CSharp.pdf' vao hang doi in.
[Dequeue] May in dang in va hoan tat: 'Slide thuyet trinh Do hoa may tinh.pptx'

--- Danh sach tai lieu cho in (Tong so: 2) ---
   1. De thi thu mon He dieu hanh.pdf
   2. Tai lieu huong dan CSharp.pdf

=== Bài 5 ===
Nhap so luong goi tin can gui qua mang: 4
Nhap noi dung goi tin #1: SYN - Yeu cau ket noi TCP
Nhap noi dung goi tin #2: DATA - Goi du lieu #01 (Payload 1024B)
Nhap noi dung goi tin #3: DATA - Goi du lieu #02 (Payload 1024B)
Nhap noi dung goi tin #4: FIN - Dong phien ket noi TCP

--- BAT DAU TRUYEN VA XU LY GOI TIN THEO THU TU DEN (FIFO) ---
[OK]  Da nhan goi tin #1: 'SYN - Yeu cau ket noi TCP' (do tre: 36ms).
[OK]  Da nhan goi tin #2: 'DATA - Goi du lieu #01 (Payload 1024B)' (do tre: 15ms).
[LOI] Goi tin #3 ('DATA - Goi du lieu #02 (Payload 1024B)') bi mat/loi tren duong truyen (tre 15ms).
[OK]  Da nhan goi tin #4: 'FIN - Dong phien ket noi TCP' (do tre: 30ms).
Da xu ly xong toan bo goi tin.

=== Bài 6 ===
Mô phỏng hàng đợi khách hàng tại quầy giao dịch (FIFO):
[Enqueue] Cap so 001 cho Tran Tien Minh - Dich vu: Gui tien tiet kiem
[Enqueue] Cap so 002 cho Nguyen Van A - Dich vu: Rut tien mat
[Enqueue] Cap so 003 cho Le Thi B - Dich vu: Mo tai khoan doanh nghiep
[Enqueue] Cap so 004 cho Hoang Van C - Dich vu: Chuyen khoan quoc te

--- Trang thai hang doi hien tai (Dang cho: 4 khach) ---
   [STT: 001] Tran Tien Minh     | Den luc: 21:30:03 | Dich vu: Gui tien tiet kiem
   [STT: 002] Nguyen Van A       | Den luc: 21:30:03 | Dich vu: Rut tien mat
   [STT: 003] Le Thi B           | Den luc: 21:30:03 | Dich vu: Mo tai khoan doanh nghiep
   [STT: 004] Hoang Van C        | Den luc: 21:30:03 | Dich vu: Chuyen khoan quoc te

[Dequeue] MOI KHACH HANG VAO QUAY PHUC VU:
   -> [STT: 001] Tran Tien Minh     | Den luc: 21:30:03 | Dich vu: Gui tien tiet kiem
[Dequeue] MOI KHACH HANG VAO QUAY PHUC VU:
   -> [STT: 002] Nguyen Van A       | Den luc: 21:30:03 | Dich vu: Rut tien mat
[Enqueue] Cap so 005 cho Pham Thi D - Dich vu: Dang ky Internet Banking

--- Trang thai hang doi hien tai (Dang cho: 3 khach) ---
   [STT: 003] Le Thi B           | Den luc: 21:30:03 | Dich vu: Mo tai khoan doanh nghiep
   [STT: 004] Hoang Van C        | Den luc: 21:30:03 | Dich vu: Chuyen khoan quoc te
   [STT: 005] Pham Thi D         | Den luc: 21:30:03 | Dich vu: Dang ky Internet Banking
```
