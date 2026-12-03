using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhaXe
{
    public partial class Form1
    {
        private int checkoutMaLuot = -1;
        private string checkoutMaVe = "";
        private string checkoutBienSo = "";
        private string checkoutChuXe = "";
        private int checkoutTongTien = 0;

        // 3. DANH SÁCH XE (MAIN)
        private void LoadDanhSachXe()
        {
            string sql = chkDangGui.Checked
                ? "SELECT * FROM LuotGuiXe WHERE TrangThai = N'Đang gửi' ORDER BY MaLuot DESC"
                : "SELECT * FROM LuotGuiXe ORDER BY MaLuot DESC";
            dgvXe.DataSource = GetData(sql);
        }

        private void chkDangGui_CheckedChanged(object sender, EventArgs e)
        {
            LoadDanhSachXe();
        }

        private void btnDeleteLuot_Click(object sender, EventArgs e)
        {
            if (dgvXe.CurrentRow == null) return;
            int maLuot = Convert.ToInt32(dgvXe.CurrentRow.Cells["MaLuot"].Value);
            string maVe = dgvXe.CurrentRow.Cells["MaVe"].Value.ToString();

            if (MessageBox.Show("Xóa lượt gửi xe này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ExecuteSql("DELETE FROM LuotGuiXe WHERE MaLuot = @id", new SqlParameter("@id", maLuot));
                ExecuteSql("UPDATE VeXe SET TrangThai = N'Trống' WHERE MaVe = @mv", new SqlParameter("@mv", maVe));
                LoadDanhSachXe();
            }
        }

        // 4. THÊM XE VÀO BÃI
        private void LoadAddVehicleData()
        {
            cboAddLoaiXe.DataSource = GetData("SELECT LoaiXe FROM BangGia");
            cboAddLoaiXe.DisplayMember = "LoaiXe";
            cboAddLoaiXe.ValueMember = "LoaiXe";

            cboAddMaVe.DataSource = GetData("SELECT MaVe FROM VeXe WHERE TrangThai = N'Trống'");
            cboAddMaVe.DisplayMember = "MaVe";
            cboAddMaVe.ValueMember = "MaVe";

            DataTable dtTang = GetData(@"
                SELECT t.MaTang,
                       t.TenTang + N' (Trống: ' + CAST(t.SucChua - COUNT(l.MaLuot) AS NVARCHAR) + ')' AS HienThi,
                       (t.SucChua - COUNT(l.MaLuot)) AS ConTrong
                FROM Tang t
                LEFT JOIN LuotGuiXe l ON t.MaTang = l.MaTang AND l.TrangThai = N'Đang gửi'
                GROUP BY t.MaTang, t.TenTang, t.SucChua");

            cboAddTang.DataSource = dtTang;
            cboAddTang.DisplayMember = "HienThi";
            cboAddTang.ValueMember = "MaTang";
        }

        private void btnAddSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddBienSo.Text) || string.IsNullOrWhiteSpace(txtAddChuXe.Text) ||
                cboAddMaVe.SelectedValue == null || cboAddTang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và chọn vé/tầng.");
                return;
            }

            DataRowView tangRow = (DataRowView)cboAddTang.SelectedItem;
            if (Convert.ToInt32(tangRow["ConTrong"]) <= 0)
            {
                MessageBox.Show("Tầng này đã hết chỗ trống.");
                return;
            }

            string maVe = cboAddMaVe.SelectedValue.ToString();
            ExecuteSql(
                @"INSERT INTO LuotGuiXe (BienSo, TenChuXe, LoaiXe, MaVe, MaTang, ThoiGianVao, TrangThai)
                  VALUES (@bs, @cx, @lx, @mv, @mt, GETDATE(), N'Đang gửi')",
                new SqlParameter("@bs", txtAddBienSo.Text.Trim().ToUpper()),
                new SqlParameter("@cx", txtAddChuXe.Text.Trim()),
                new SqlParameter("@lx", cboAddLoaiXe.SelectedValue.ToString()),
                new SqlParameter("@mv", maVe),
                new SqlParameter("@mt", cboAddTang.SelectedValue.ToString()));

            ExecuteSql("UPDATE VeXe SET TrangThai = N'Đang dùng' WHERE MaVe = @mv", new SqlParameter("@mv", maVe));

            MessageBox.Show("Đã thêm xe vào bãi.");
            txtAddBienSo.Clear();
            txtAddChuXe.Clear();
            LoadAddVehicleData();
        }

        // 5. TRA CỨU XE
        private void LoadSearchData()
        {
            dgvSearch.DataSource = GetData("SELECT * FROM LuotGuiXe ORDER BY MaLuot DESC");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string kw = "%" + txtSearchKey.Text.Trim() + "%";
            dgvSearch.DataSource = GetData(
                "SELECT * FROM LuotGuiXe WHERE BienSo LIKE @kw OR TenChuXe LIKE @kw ORDER BY MaLuot DESC",
                new SqlParameter("@kw", kw));
        }

        // 6. XÁC NHẬN TRẢ XE
        private void btnOutCheck_Click(object sender, EventArgs e)
        {
            string key = txtOutMaVe.Text.Trim().ToUpper();
            DataTable dt = GetData(@"
                SELECT l.MaLuot, l.BienSo, l.TenChuXe, l.LoaiXe, l.MaVe, l.ThoiGianVao, ISNULL(b.DonGia, 5000) AS DonGia
                FROM LuotGuiXe l
                LEFT JOIN BangGia b ON l.LoaiXe = b.LoaiXe
                WHERE l.MaVe = @mv AND l.TrangThai = N'Đang gửi'",
                new SqlParameter("@mv", key));

            if (dt.Rows.Count == 0)
            {
                checkoutMaLuot = -1;
                lblOutInfo.Text = "Vé không hợp lệ hoặc xe đã trả.";
                return;
            }

            DataRow r = dt.Rows[0];
            checkoutMaLuot = Convert.ToInt32(r["MaLuot"]);
            checkoutMaVe = r["MaVe"].ToString();
            checkoutBienSo = r["BienSo"].ToString();
            checkoutChuXe = r["TenChuXe"].ToString();
            DateTime gioVao = Convert.ToDateTime(r["ThoiGianVao"]);
            int donGia = Convert.ToInt32(r["DonGia"]);

            int soNgay = Math.Max(1, (int)Math.Ceiling((DateTime.Now - gioVao).TotalDays));
            checkoutTongTien = donGia * soNgay;

            lblOutInfo.Text =
                $"Mã vé: {checkoutMaVe} | Biển số: {checkoutBienSo}\n" +
                $"Chủ xe: {checkoutChuXe} | Loại xe: {r["LoaiXe"]}\n" +
                $"Giờ vào: {gioVao:dd/MM/yyyy HH:mm}\n" +
                $"Tổng tiền thanh toán: {checkoutTongTien:N0} VNĐ";
        }

        private void btnOutConfirm_Click(object sender, EventArgs e)
        {
            if (checkoutMaLuot == -1)
            {
                MessageBox.Show("Vui lòng kiểm tra vé hợp lệ trước khi trả xe.");
                return;
            }

            string hinhThuc = "Tiền mặt";
            if (chkOutQR.Checked)
            {
                DialogResult dr = MessageBox.Show(
                    $"Số tiền cần thanh toán: {checkoutTongTien:N0} VNĐ\nXác nhận khách đã quét mã QR thành công?",
                    "Thanh toán QR", MessageBoxButtons.YesNo);
                if (dr != DialogResult.Yes) return;
                hinhThuc = "Thanh toán QR";
            }

            ExecuteSql(
                @"UPDATE LuotGuiXe
                  SET ThoiGianRa = GETDATE(), TongTien = @tien, HinhThucTT = @ht, TrangThai = N'Đã trả'
                  WHERE MaLuot = @id",
                new SqlParameter("@tien", checkoutTongTien),
                new SqlParameter("@ht", hinhThuc),
                new SqlParameter("@id", checkoutMaLuot));

            ExecuteSql("UPDATE VeXe SET TrangThai = N'Trống' WHERE MaVe = @mv", new SqlParameter("@mv", checkoutMaVe));

            if (chkOutReceipt.Checked)
            {
                MessageBox.Show(
                    $"BIÊN LAI THANH TOÁN\n" +
                    $"--------------------------\n" +
                    $"Biển số: {checkoutBienSo}\n" +
                    $"Chủ xe: {checkoutChuXe}\n" +
                    $"Mã vé: {checkoutMaVe}\n" +
                    $"Thời gian trả: {DateTime.Now:dd/MM/yyyy HH:mm}\n" +
                    $"Hình thức: {hinhThuc}\n" +
                    $"Tổng tiền: {checkoutTongTien:N0} VNĐ",
                    "Biên lai");
            }
            else
            {
                MessageBox.Show("Trả xe thành công.");
            }

            checkoutMaLuot = -1;
            txtOutMaVe.Clear();
            lblOutInfo.Text = "Chưa có thông tin vé.";
        }
    }
}