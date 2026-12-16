using System;
using System.Collections.Generic;
using System.Text;

namespace Quanlysinhvien
{
    public class SinhVien
    {
        public string MaSV { get; set; } = string.Empty;

        public string HoTen { get; set; } = string.Empty;

        public DateTime NgaySinh { get; set; }

        public string GioiTinh { get; set; } = string.Empty;

        public string Khoa { get; set; } = string.Empty;

        public double? DiemTB { get; set; }

        public SinhVien()
        {
        }

        public SinhVien(string maSV, string hoTen,
            DateTime ngaySinh, string gioiTinh,
            string khoa, double? diemTB)
        {
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            Khoa = khoa;
            DiemTB = diemTB;
        }
    }
}
