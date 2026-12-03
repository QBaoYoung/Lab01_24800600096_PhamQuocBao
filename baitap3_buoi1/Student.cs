using System;
using System.Collections.Generic;
using System.Text;

namespace baitap3_buoi1
{
    internal class Student : Person
    {
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)

            : base(maSo, hoTen, khoa)
        {
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public override string ToString()
        {
            return $"[SV] {base.ToString()}, Điểm TB: {DiemTB:0.00}, SĐT: {SoDienThoai ?? "(chưa có)"}";
        }
    }
}

