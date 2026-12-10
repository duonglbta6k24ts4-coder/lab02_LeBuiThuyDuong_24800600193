namespace Bai00_Thongtinnhanvien
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnXacnhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoten.Text))
            {
                MessageBox.Show(
                "Vui lòng nhập họ tên!",
                "Thiếu thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                txtHoten.Focus();
                return;
            }
            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";

            int tuoi = DateTime.Now.Year - dtNgaysinh.Value.Year;

            List<string> soThich = new List<string>();
            if (ckDocsach.Checked) soThich.Add("Đọc sách");
            if (ckNghenhac.Checked) soThich.Add("Nghe nhạc");
            if (ckDulich.Checked) soThich.Add("Du lịch");
            string chuoiSoThich = soThich.Count > 0
            ? string.Join(", ", soThich)
            : "chưa chọn sở thích nào";
            // 5. Hiển thị kết quả tổng hợp
            lblKetqua1.Text = $"Xin chào {gioiTinh} {txtHoten.Text}, {tuoi} tuổi.\n" +
            $"Sở thích: {chuoiSoThich}";
        }
    }
}
