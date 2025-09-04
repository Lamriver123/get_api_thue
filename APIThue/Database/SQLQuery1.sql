use thong_tin_thue;
go

create table thong_tin(
	ma_so_thue int primary key,
	ten_nguoi_nop_Thue NVarchar(100) Not null,
	dia_chi Nvarchar(200) Not null,
	co_quan_thue Nvarchar(200) Not null,
	trang_thai BIT Not null
);


INSERT INTO thong_tin (ma_so_thue, ten_nguoi_nop_thue, dia_chi, co_quan_thue, trang_thai)
VALUES
(1001, N'Nguyễn Văn A', N'123 Lê Lợi, Hà Nội', N'Cục thuế Hà Nội', 1),
(1002, N'Trần Thị B', N'45 Nguyễn Huệ, Đà Nẵng', N'Cục thuế Đà Nẵng', 1),
(1003, N'Lê Văn C', N'78 Pasteur, TP.HCM', N'Cục thuế TP.HCM', 0);

select *from thong_tin