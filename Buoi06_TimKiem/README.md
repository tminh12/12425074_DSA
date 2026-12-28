# Buổi 06 – Tìm kiếm

Họ tên: Trần Tiến Minh · MSV: 12425074

## Bài đã làm
Bài 1, 2

## Cách chạy
```bash
dotnet run --project Buoi06_TimKiem
```

## Kết quả chạy
```
=== Bài 1: Quản lý danh bạ (Tìm kiếm tuần tự & nhị phân) ===
1. Khởi tạo danh bạ ban đầu:
=> Đã thêm thành công: Trần Tiến Minh - 0987654321
=> Đã thêm thành công: Nguyễn Văn An - 0912345678
=> Đã thêm thành công: Lê Thị Bình - 0934567890
=> Đã thêm thành công: Phạm Hoàng Dũng - 0901122334

Danh bạ hiện tại:
STT   | Tên người dùng            | Số điện thoại  
--------------------------------------------------
1     | Trần Tiến Minh            | 0987654321     
2     | Nguyễn Văn An             | 0912345678     
3     | Lê Thị Bình               | 0934567890     
4     | Phạm Hoàng Dũng           | 0901122334     

2. Tìm kiếm tuần tự theo SĐT '0912345678':
=> Tìm thấy tại vị trí 2: Nguyễn Văn An - 0912345678

3. Sắp xếp danh bạ theo tên (A -> Z):
STT   | Tên người dùng            | Số điện thoại  
--------------------------------------------------
1     | Lê Thị Bình               | 0934567890     
2     | Nguyễn Văn An             | 0912345678     
3     | Phạm Hoàng Dũng           | 0901122334     
4     | Trần Tiến Minh            | 0987654321     

4. Tìm kiếm nhị phân theo tên 'Trần Tiến Minh':
=> Tìm thấy tại vị trí 4 (sau khi sắp xếp): Trần Tiến Minh - 0987654321

5. Thêm người dùng mới và xóa 'Nguyễn Văn An':
=> Đã thêm thành công: Hoàng Minh Tuấn - 0977889900
=> Đã xóa người dùng 'Nguyễn Văn An' thành công!

Danh bạ sau khi cập nhật:
STT   | Tên người dùng            | Số điện thoại  
--------------------------------------------------
1     | Lê Thị Bình               | 0934567890     
2     | Phạm Hoàng Dũng           | 0901122334     
3     | Trần Tiến Minh            | 0987654321     
4     | Hoàng Minh Tuấn           | 0977889900     

=== Bài 2: Quản lý sinh viên (Cây nhị phân tìm kiếm - BST) ===
1. Thêm danh sách sinh viên vào cây BST:
=> Đã thêm: 12425074 - Trần Tiến Minh - ĐTB: 8.75
=> Đã thêm: 12425001 - Nguyễn Văn An - ĐTB: 7.50
=> Đã thêm: 12425090 - Lê Thị Bình - ĐTB: 9.20
=> Đã thêm: 12425032 - Phạm Hoàng Dũng - ĐTB: 6.80
=> Đã thêm: 12425080 - Hoàng Minh Tuấn - ĐTB: 8.10

2. Hiển thị danh sách sinh viên (duyệt Inorder - Mã SV tăng dần):
Mã SV      | Tên sinh viên             | ĐTB   
-----------------------------------------------
12425001   | Nguyễn Văn An             | 7.50  
12425032   | Phạm Hoàng Dũng           | 6.80  
12425074   | Trần Tiến Minh            | 8.75  
12425080   | Hoàng Minh Tuấn           | 8.10  
12425090   | Lê Thị Bình               | 9.20  

3. Tìm kiếm sinh viên theo Mã SV (12425074 và 12425999):
=> Tìm 12425074: Tìm thấy 12425074 - Trần Tiến Minh - ĐTB: 8.75
=> Tìm 12425999: Không tìm thấy sinh viên có Mã SV này.

4. Xóa sinh viên có Mã SV 12425074 (nút có 2 con):
=> Đã xóa sinh viên có Mã SV 12425074.

5. Danh sách sinh viên sau khi xóa:
Mã SV      | Tên sinh viên             | ĐTB   
-----------------------------------------------
12425001   | Nguyễn Văn An             | 7.50  
12425032   | Phạm Hoàng Dũng           | 6.80  
12425080   | Hoàng Minh Tuấn           | 8.10  
12425090   | Lê Thị Bình               | 9.20  
```
