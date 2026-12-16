
using Quanlysinhvien;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Quanlysinhvien
{
    public partial class Form1 : Form
    {
        private BindingList<SinhVien> danhSachSV =
            new BindingList<SinhVien>();

        private BindingSource nguonDuLieu =
            new BindingSource();

        private SinhVien? sinhVienDangChon = null;

        private TextBox txtMaSV = null!;
        private TextBox txtHoTen = null!;
        private TextBox txtDiemTB = null!;
        private TextBox txtTimKiem = null!;

        private DateTimePicker dtpNgaySinh = null!;

        private RadioButton radNam = null!;
        private RadioButton radNu = null!;

        private ComboBox cboKhoa = null!;

        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;

        private DataGridView dgvSinhVien = null!;

        private Label lblTongSo = null!;
        private Label lblThongKeKhoa = null!;

        private string[] danhSachKhoa =
        {
            "Công nghệ thông tin",
            "Quản trị kinh doanh",
            "Kỹ thuật Công trình",
            "Ngôn ngữ Anh",
            "Dược"
        };

        public Form1()
        {
            InitializeComponent();
            dgvSinhVien.AutoGenerateColumns = false;

            KhoiTaoDuLieu();

            HienThiDanhSach();
        }
  
        private void KhoiTaoDuLieu()
        {
            danhSachSV.Add(new SinhVien(
                "SV001", "Nguyễn Văn An",
                new DateTime(2003, 12, 5),
                "Nam", "Công nghệ thông tin", 8.2));

            danhSachSV.Add(new SinhVien(
                "SV002", "Trần Thị Bích",
                new DateTime(2003, 8, 20),
                "Nữ", "Quản trị kinh doanh", 7.5));

            danhSachSV.Add(new SinhVien(
                "SV003", "Lê Văn Cường",
                new DateTime(2004, 1, 15),
                "Nam", "Kỹ thuật Công trình", null));

            nguonDuLieu.DataSource = danhSachSV;
            dgvSinhVien.DataSource = nguonDuLieu;
        }


        private void HienThiDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            var ketQua = danhSachSV.Where(sv =>
                sv.MaSV.Contains(tuKhoa,
                    StringComparison.OrdinalIgnoreCase)
                ||
                sv.HoTen.Contains(tuKhoa,
                    StringComparison.OrdinalIgnoreCase)
                ||
                sv.Khoa.Contains(tuKhoa,
                    StringComparison.OrdinalIgnoreCase)
            ).ToList();

            nguonDuLieu.DataSource =
                new BindingList<SinhVien>(ketQua);

            dgvSinhVien.DataSource = nguonDuLieu;

            CapNhatThongKe();
        }


        private void CapNhatThongKe()
        {
            lblTongSo.Text =
                "Tổng số sinh viên: " + danhSachSV.Count;

            var thongKe = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(nhom =>
                    nhom.Key + ": " + nhom.Count())
                .ToList();

            lblThongKeKhoa.Text =
                "Thống kê theo khoa: " +
                string.Join(" | ", thongKe);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!");
                txtMaSV.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return;
            }

            string maSV = txtMaSV.Text.Trim();

            bool trungMa = danhSachSV.Any(sv =>
                sv.MaSV.Equals(maSV,
                    StringComparison.OrdinalIgnoreCase));

            if (trungMa)
            {
                MessageBox.Show("Mã sinh viên đã tồn tại!");
                txtMaSV.Focus();
                return;
            }

            if (cboKhoa.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khoa!");
                cboKhoa.Focus();
                return;
            }

            double? diemTB = null;

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                double diem;

                bool hopLe = double.TryParse(
                    txtDiemTB.Text.Trim().Replace(',', '.'),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out diem);

                if (!hopLe || diem < 0 || diem > 10)
                {
                    MessageBox.Show(
                        "Điểm trung bình phải từ 0 đến 10!");

                    txtDiemTB.Focus();
                    return;
                }

                diemTB = diem;
            }

            string gioiTinh =
                radNam.Checked ? "Nam" : "Nữ";

            SinhVien sv = new SinhVien(
                maSV,
                txtHoTen.Text.Trim(),
                dtpNgaySinh.Value,
                gioiTinh,
                cboKhoa.Text,
                diemTB);

            danhSachSV.Add(sv);

            HienThiDanhSach();

            MessageBox.Show(
                "Thêm sinh viên thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LamMoi();
        }


        private void dgvSinhVien_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow dong =
                dgvSinhVien.Rows[e.RowIndex];

            if (dong.DataBoundItem is not SinhVien sv)
                return;

            sinhVienDangChon = sv;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;

            txtDiemTB.Text = sv.DiemTB.HasValue
                ? sv.DiemTB.Value.ToString(
                    CultureInfo.InvariantCulture)
                : "";

            radNam.Checked = sv.GioiTinh == "Nam";
            radNu.Checked = sv.GioiTinh == "Nữ";

            cboKhoa.SelectedItem = sv.Khoa;

            txtMaSV.ReadOnly = true;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (sinhVienDangChon == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                txtHoTen.Focus();
                return;
            }

            if (cboKhoa.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khoa!");
                cboKhoa.Focus();
                return;
            }

            double? diemTB = null;

            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                double diem;

                bool hopLe = double.TryParse(
                    txtDiemTB.Text.Trim().Replace(',', '.'),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out diem);

                if (!hopLe || diem < 0 || diem > 10)
                {
                    MessageBox.Show(
                        "Điểm phải từ 0 đến 10!");

                    txtDiemTB.Focus();
                    return;
                }

                diemTB = diem;
            }

            sinhVienDangChon.HoTen =
                txtHoTen.Text.Trim();

            sinhVienDangChon.NgaySinh =
                dtpNgaySinh.Value;

            sinhVienDangChon.GioiTinh =
                radNam.Checked ? "Nam" : "Nữ";

            sinhVienDangChon.Khoa =
                cboKhoa.Text;

            sinhVienDangChon.DiemTB = diemTB;

            HienThiDanhSach();

            MessageBox.Show(
                "Cập nhật sinh viên thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (sinhVienDangChon == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên: "
                + sinhVienDangChon.HoTen + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                danhSachSV.Remove(sinhVienDangChon);

                HienThiDanhSach();

                MessageBox.Show("Xóa sinh viên thành công!");

                LamMoi();
            }
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            dtpNgaySinh.Value =
                new DateTime(2000, 1, 1);

            radNam.Checked = true;

            cboKhoa.SelectedIndex = 0;

            txtMaSV.ReadOnly = false;

            sinhVienDangChon = null;

            dgvSinhVien.ClearSelection();

            txtMaSV.Focus();
        }

        private void btnLamMoi_Click(
            object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            LamMoi();

            HienThiDanhSach();
        }
        private void txtTimKiem_TextChanged(
            object sender, EventArgs e)
        {
            sinhVienDangChon = null;
            txtMaSV.ReadOnly = false;

            HienThiDanhSach();
        }


        private void dgvSinhVien_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                dgvSinhVien.Columns[e.ColumnIndex].Name
                == "colDiemTB")
            {
                if (e.Value == null ||
                    e.Value == DBNull.Value)
                {
                    e.Value = "Chưa có";
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
