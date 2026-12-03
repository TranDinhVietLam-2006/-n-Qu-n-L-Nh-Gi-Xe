using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhaXe
{
    public partial class Form1
    {
        // 7. XỬ LÝ SỰ CỐ
        private void LoadIncidentData()
        {
            dgvSuCo.DataSource = GetData("SELECT * FROM SuCo ORDER BY MaSuCo DESC");
        }

        private void btnIncSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIncMoTa.Text))
            {
                MessageBox.Show("Vui lòng nhập mô tả sự cố.");
                return;
            }

            int.TryParse(txtIncPhiPhat.Text.Trim(), out int phiPhat);
            string maVe = txtIncMaVe.Text.Trim().ToUpper();

            ExecuteSql(
                "INSERT INTO SuCo (BienSo, MaVe, MoTa, PhiPhat, ThoiGian) VALUES (@bs, @mv, @mt, @pp, GETDATE())",
                new SqlParameter("@bs", txtIncBienSo.Text.Trim().ToUpper()),
                new SqlParameter("@mv", maVe),
                new SqlParameter("@mt", txtIncMoTa.Text.Trim()),
                new SqlParameter("@pp", phiPhat));

            if (!string.IsNullOrEmpty(maVe))
            {
                ExecuteSql("UPDATE VeXe SET TrangThai = N'Mất/Hỏng' WHERE MaVe = @mv", new SqlParameter("@mv", maVe));
                ExecuteSql("UPDATE LuotGuiXe SET ThoiGianRa = GETDATE(), TrangThai = N'Đã trả' WHERE MaVe = @mv AND TrangThai = N'Đang gửi'",
                    new SqlParameter("@mv", maVe));
            }

            MessageBox.Show("Đã ghi nhận sự cố.");
            txtIncBienSo.Clear();
            txtIncMaVe.Clear();
            txtIncMoTa.Clear();
            LoadIncidentData();
        }
    }
}