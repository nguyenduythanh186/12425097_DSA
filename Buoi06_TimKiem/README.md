# Buổi 06 – Tìm kiếm

Họ tên: Nguyễn Duy Thành · MSV: 12425097

## Bài đã làm
Bài 1, 2 (Mục 8.9.2 – Bài tập áp dụng Tìm kiếm & Cây nhị phân tìm kiếm BST)

## Cách chạy
```
dotnet run --project Buoi06_TimKiem
```

## Kết quả chạy
```
=== KẾT QUẢ THỰC THI BÀI TẬP TÌM KIẾM (MỤC 8.9.2) ===

==================== BÀI 1: QUẢN LÝ DANH BẠ ====================
--- 1. Danh bạ ban đầu ---
STT   Tên người dùng         Số điện thoại  
--------------------------------------------
1     Nguyễn Văn An          0912345678     
2     Lê Thị Bình            0987654321     
3     Trần Hoàng Cường       0905112233     
4     Phạm Minh Dũng         0934556677     

--- 2. Thêm người dùng mới (Hoàng Thùy Linh - 0977889900) ---
STT   Tên người dùng         Số điện thoại  
--------------------------------------------
1     Nguyễn Văn An          0912345678     
2     Lê Thị Bình            0987654321     
3     Trần Hoàng Cường       0905112233     
4     Phạm Minh Dũng         0934556677     
5     Hoàng Thùy Linh        0977889900     

--- 3. Tìm kiếm tuần tự theo SĐT '0905112233' ---
Tìm thấy tại vị trí 3: Trần Hoàng Cường - 0905112233

--- 4. Xóa người dùng 'Phạm Minh Dũng' ---
STT   Tên người dùng         Số điện thoại  
--------------------------------------------
1     Nguyễn Văn An          0912345678     
2     Lê Thị Bình            0987654321     
3     Trần Hoàng Cường       0905112233     
4     Hoàng Thùy Linh        0977889900     

--- 5. Sắp xếp danh bạ theo tên (A -> Z) ---
STT   Tên người dùng         Số điện thoại  
--------------------------------------------
1     Hoàng Thùy Linh        0977889900     
2     Lê Thị Bình            0987654321     
3     Nguyễn Văn An          0912345678     
4     Trần Hoàng Cường       0905112233     

--- 6. Tìm kiếm nhị phân theo tên ---
Tìm 'Nguyễn Văn An': Tìm thấy tại vị trí 3 (Nguyễn Văn An - 0912345678)
Tìm 'Vũ Văn Nam': Không tìm thấy trong danh bạ.

============= BÀI 2: QUẢN LÝ SINH VIÊN BẰNG CÂY BST =============
--- 1. Hiển thị danh sách sinh viên tăng dần theo Mã SV (Duyệt LNR) ---
Mã SV    Tên sinh viên         Điểm TB
--------------------------------------
SV01     Nguyễn Văn An            8.00
SV02     Trần Thị Bình            7.20
SV03     Lê Hoàng Cường           8.80
SV04     Phạm Minh Dũng           6.50
SV05     Hoàng Thị Lan            8.50
SV06     Đỗ Quang Huy             9.10

--- 2. Tìm kiếm sinh viên theo Mã SV ---
Tìm 'SV04': Tìm thấy -> SV04 | Phạm Minh Dũng | ĐTB: 6.50
Tìm 'SV99': Không tìm thấy sinh viên trong cây BST.

--- 3. Xóa sinh viên 'SV03' (nút gốc có 2 con) & kiểm tra tính chất BST ---
Mã SV    Tên sinh viên         Điểm TB
--------------------------------------
SV01     Nguyễn Văn An            8.00
SV02     Trần Thị Bình            7.20
SV04     Phạm Minh Dũng           6.50
SV05     Hoàng Thị Lan            8.50
SV06     Đỗ Quang Huy             9.10
```