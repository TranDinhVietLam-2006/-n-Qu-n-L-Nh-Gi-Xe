using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhaXe
{
    public partial class Form1
    {
        // 8. QUẢN LÝ BÃI XE (QUẢN LÝ)
        private void LoadManagementData()
        {
            dgvMgmtGia.DataSource = GetData("SELECT * FROM BangGia");
            dgvMgmtVe.DataSource = GetData("SELECT * FROM VeXe");

            DataTable dtNV = GetData("SELECT MaNV, TenDangNhap, HoTen, VaiTro FROM TaiKhoan");
            dgvMgmtNV.DataSource = dtNV;

            cboMgmtNVCa.DataSource = dtNV;
            cboMgmtNVCa.DisplayMember = "HoTen";
            cboMgmtNVCa.ValueMember = "MaNV";

            dgvMgmtCa.Columns.Clear();
            dgvMgmtCa.AutoGenerateColumns = true;
            dgvMgmtCa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMgmtCa.DataSource = GetData("SELECT MaCa, MaNV, TenNV, NgayLam, CaTruc FROM CaLamViec ORDER BY MaCa DESC");

            if (dgvMgmtCa.Columns.Count >= 5)
            {
                dgvMgmtCa.Columns["MaCa"].HeaderText = "Mã ca";
                dgvMgmtCa.Columns["MaNV"].HeaderText = "Mã NV";
                dgvMgmtCa.Columns["TenNV"].HeaderText = "Tên nhân viên";
                dgvMgmtCa.Columns["NgayLam"].HeaderText = "Ngày làm";
                dgvMgmtCa.Columns["CaTruc"].HeaderText = "Ca trực";
            }
        }

        private void btnMgmtCapNhatGia_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMgmtDonGia.Text.Trim(), out int gia) || gia <= 0)
            {
                MessageBox.Show("Nhập đơn giá hợp lệ.");
                return;
            }
            ExecuteSql("UPDATE BangGia SET DonGia = @g WHERE LoaiXe = @lx",
                new SqlParameter("@g", gia),
                new SqlParameter("@lx", cboMgmtLoaiXe.Text));
            txtMgmtDonGia.Clear();
            LoadManagementData();
        }

        private void btnMgmtThemVe_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMgmtMaVe.Text)) return;
            try
            {
                ExecuteSql("INSERT INTO VeXe VALUES (@mv, @lv, N'Trống')",
                    new SqlParameter("@mv", txtMgmtMaVe.Text.Trim().ToUpper()),
                    new SqlParameter("@lv", cboMgmtLoaiVe.Text));
                txtMgmtMaVe.Clear();
                LoadManagementData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnMgmtKhoaVe_Click(object sender, EventArgs e)
        {
            if (dgvMgmtVe.CurrentRow == null) return;
            string maVe = dgvMgmtVe.CurrentRow.Cells["MaVe"].Value.ToString();
            ExecuteSql("UPDATE VeXe SET TrangThai = N'Mất/Hỏng' WHERE MaVe = @mv", new SqlParameter("@mv", maVe));
            LoadManagementData();
        }

        private void btnMgmtThemNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMgmtMaNV.Text) || string.IsNullOrWhiteSpace(txtMgmtUser.Text)) return;
            try
            {
                ExecuteSql("INSERT INTO TaiKhoan VALUES (@ma, @u, @p, @ht, @vt)",
                    new SqlParameter("@ma", txtMgmtMaNV.Text.Trim().ToUpper()),
                    new SqlParameter("@u", txtMgmtUser.Text.Trim()),
                    new SqlParameter("@p", txtMgmtPass.Text.Trim()),
                    new SqlParameter("@ht", txtMgmtHoTen.Text.Trim()),
                    new SqlParameter("@vt", cboMgmtVaiTro.Text));
                txtMgmtMaNV.Clear(); txtMgmtHoTen.Clear(); txtMgmtUser.Clear(); txtMgmtPass.Clear();
                LoadManagementData();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnMgmtXoaNV_Click(object sender, EventArgs e)
        {
            if (dgvMgmtNV.CurrentRow == null) return;
            string maNV = dgvMgmtNV.CurrentRow.Cells["MaNV"].Value.ToString();
            ExecuteSql("DELETE FROM TaiKhoan WHERE MaNV = @ma", new SqlParameter("@ma", maNV));
            LoadManagementData();
        }

        private void btnMgmtPhanCa_Click(object sender, EventArgs e)
        {
            if (cboMgmtNVCa.SelectedValue == null) return;
            ExecuteSql(
                "INSERT INTO CaLamViec (MaNV, TenNV, NgayLam, CaTruc) VALUES (@ma, @ten, @ngay, @ca)",
                new SqlParameter("@ma", cboMgmtNVCa.SelectedValue.ToString()),
                new SqlParameter("@ten", cboMgmtNVCa.Text),
                new SqlParameter("@ngay", dtpMgmtNgayLam.Value.Date),
                new SqlParameter("@ca", cboMgmtCaTruc.Text));
            LoadManagementData();
        }
    }
}