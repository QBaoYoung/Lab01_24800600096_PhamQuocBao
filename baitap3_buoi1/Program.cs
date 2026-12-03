using System.Globalization;
using System.Text;
using baitap3_buoi1;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

List<Student> danhSachSV = new List<Student>();
List<Teacher> danhSachGV = new List<Teacher>();

bool tiepTuc = true;
while (tiepTuc)
{
    Console.Clear();
    Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
    Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
    Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    string? luaChon = Console.ReadLine();
    switch (luaChon?.Trim())
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSachSV(danhSachSV); break;
        case "4": XuatDanhSachGV(danhSachGV); break;
        case "5": SoLuongTungDanhSach(); break;
        case "6": SinhVienKhoaCNTT(); break;
        case "7": GiaoVienChuyenMonLapTrinh(); break;
        case "8": SinhVienDiemCaoNhatCNTT(); break;
        case "9": ThongKeXepLoai(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey();
    }
}

// ===================== CHUC NANG =====================

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");

    string maSo = NhapMaSoKhongTrung("Ma so: ", danhSachSV.Select(x => x.MaSo));
    string hoTen = NhapChuoiKhongRong("Ho ten: ");
    string khoa = NhapChuoiKhongRong("Khoa: ");
    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

    Console.Write("So dien thoai (co the bo trong): ");
    string? sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput.Trim();

    danhSachSV.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them sinh vien thanh cong!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIAO VIEN ---");

    string maSo = NhapMaSoKhongTrung("Ma so: ", danhSachGV.Select(x => x.MaSo));
    string hoTen = NhapChuoiKhongRong("Ho ten: ");
    string khoa = NhapChuoiKhongRong("Khoa: ");
    string chuyenMon = NhapChuoiKhongRong("Chuyen mon: ");

    danhSachGV.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("=> Them giao vien thanh cong!");
}

void XuatDanhSachSV(IEnumerable<Student> ds)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in ds)
        Console.WriteLine(sv);
}

void XuatDanhSachGV(IEnumerable<Teacher> ds)
{
    Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var gv in ds)
        Console.WriteLine(gv);
}

void SoLuongTungDanhSach()
{
    Console.WriteLine("\n--- SO LUONG ---");
    Console.WriteLine("Tong so sinh vien: " + danhSachSV.Count());
    Console.WriteLine("Tong so giao vien: " + danhSachGV.Count());
}

void SinhVienKhoaCNTT()
{
    var ketQua = danhSachSV.Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachSV(ketQua);
}

void GiaoVienChuyenMonLapTrinh()
{
    // Bo dau de "Lap trinh" va "Lập trình" deu tim duoc
    string tuKhoa = BoDau("Lap trinh");
    var ketQua = danhSachGV.Where(x => BoDau(x.ChuyenMon).Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
    XuatDanhSachGV(ketQua);
}

void SinhVienDiemCaoNhatCNTT()
{
    Console.WriteLine("\n--- SINH VIEN CNTT CO DIEM TB CAO NHAT ---");
    var dsCNTT = danhSachSV
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (!dsCNTT.Any())
    {
        Console.WriteLine("(Khong co sinh vien khoa CNTT)");
        return;
    }

    double diemCaoNhat = dsCNTT.Max(x => x.DiemTB);
    // Lay tat ca sinh vien dong diem cao nhat (xu ly truong hop bang diem)
    foreach (var sv in dsCNTT.Where(x => x.DiemTB == diemCaoNhat))
        Console.WriteLine(sv);
}

void ThongKeXepLoai()
{
    Console.WriteLine("\n--- THONG KE THEO XEP LOAI HOC LUC ---");
    if (!danhSachSV.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }

    var thongKe = danhSachSV
        .GroupBy(x => XepLoai(x.DiemTB))
        .ToDictionary(g => g.Key, g => g.Count());

    string[] thuTu = { "Xuat sac", "Gioi", "Kha", "Trung binh", "Yeu" };
    foreach (string loai in thuTu)
    {
        int soLuong = thongKe.ContainsKey(loai) ? thongKe[loai] : 0;
        Console.WriteLine("{0,-12}: {1}", loai, soLuong);
    }
}

// ===================== HAM PHU =====================

string XepLoai(double diemTB)
{
    if (diemTB >= 9.0) return "Xuat sac";
    if (diemTB >= 8.0) return "Gioi";
    if (diemTB >= 6.5) return "Kha";
    if (diemTB >= 5.0) return "Trung binh";
    return "Yeu";
}

string NhapChuoiKhongRong(string thongBao)
{
    while (true)
    {
        Console.Write(thongBao);
        string? s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s))
            return s.Trim();
        Console.WriteLine("=> Khong duoc de trong, nhap lai.");
    }
}

string NhapMaSoKhongTrung(string thongBao, IEnumerable<string> dsMaSoHienCo)
{
    while (true)
    {
        string maSo = NhapChuoiKhongRong(thongBao);
        if (dsMaSoHienCo.Any(x => x.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
            Console.WriteLine("=> Ma so da ton tai, nhap ma so khac.");
        else
            return maSo;
    }
}

double NhapSoThuc(string thongBao, double min, double max)
{
    while (true)
    {
        Console.Write(thongBao);
        string? s = Console.ReadLine();
        // Cho phep nhap 8.5 hoac 8,5
        s = s?.Trim().Replace(',', '.');
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double gtri)
            && gtri >= min && gtri <= max)
            return gtri;

        Console.WriteLine("=> Gia tri khong hop le, nhap lai (tu " + min + " den " + max + ").");
    }
}

string BoDau(string s)
{
    s = s.Replace('đ', 'd').Replace('Đ', 'D');
    string normalized = s.Normalize(NormalizationForm.FormD);
    var sb = new StringBuilder();
    foreach (char c in normalized)
    {
        if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            sb.Append(c);
    }
    return sb.ToString().Normalize(NormalizationForm.FormC);
}

