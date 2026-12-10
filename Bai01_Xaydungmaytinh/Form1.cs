using System.Collections.Generic;
namespace Bai01_Xaydungmaytinh
{
    public partial class Form1 : Form
    {
        private List<string> lichSu = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void lstLichsu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnPheptinh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSo1.Text) ||
            string.IsNullOrWhiteSpace(txtSo2.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ 2 số ", "Bị thiếu thông tin rồi nhé ",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtSo1.Text, out double so1) ||
            !double.TryParse(txtSo2.Text, out double so2))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng ", "Bị lỗi nhập dữ liệu rồi nhé ",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Button btnDuocbam = (Button)sender;
            string kyHieu = btnDuocbam.Text;
            double ketQua = 0;
            switch(kyHieu)
            {
                case "+":
                    ketQua = so1 + so2; break;
                case "-":
                    ketQua = so1 - so2; break;
                case "×":
                    ketQua = so1 * so2; break;
                case "÷":
                    if(so2 == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0", "Bị lỗi dữ liệu rồi nhé ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    ketQua = so1 / so2; break;
            }
            lblKetqua.Text = $"Kết quả : {so1} {kyHieu} {so2} = {ketQua}";
            string dong = $"{so1} {kyHieu} {so2} = {ketQua}";
            lichSu.Add(dong);
            lstLichsu.Items.Insert(0, dong);
        }

        private void btnXoalichsu_Click(object sender, EventArgs e)
        {
            if (lichSu.Count == 0)
            {
                MessageBox.Show(
                "Chưa có lịch sử để xóa!", "Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
            var ketQuaXacNhan = MessageBox.Show(
            "Bạn có chắc muốn xóa toàn bộ lịch sử tính toán?","Xác nhận xóa",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ketQuaXacNhan == DialogResult.Yes)
            {
                lichSu.Clear();
                lstLichsu.Items.Clear();
            }
        }
    }
}
