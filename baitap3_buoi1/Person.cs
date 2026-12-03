using System;
using System.Collections.Generic;
using System.Text;

namespace baitap3_buoi1
{
    internal class Person
    {

        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }

        public Person(string maSo, string hoTen, string khoa)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
        }

        public override string ToString()
        {
            return $"Mã số: {MaSo}, Họ tên: {HoTen}, Khoa: {Khoa}";
        }
    }
}
