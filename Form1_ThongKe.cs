using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhaXe
{
    public partial class Form1
    {
        // 9. THỐNG KÊ VÀ TÌNH TRẠNG CHỖ TRỐNG
        private void btnStatXem_Click(object sender, EventArgs e)
        {
            LoadStatisticData();
        }

        private void LoadStatisticData()
        {
            DateTime tuNgay = dtpStatTuNgay.Value.Date;
            DateTime denNgay = dtpStatDenNgay.Value.Date.AddDays(1).AddSeconds(-1);

            dgvStatTang.DataSource = GetData(@"
                SELECT t.TenTang, t.SucChua,
                       COUNT(l.MaLuot) AS DangGui,
                       (t.SucChua - COUNT(l.MaLuot)) AS ConTrong
                FROM Tang t
                LEFT JOIN LuotGuiXe l ON t.MaTang = l.MaTang AND l.TrangThai = N'Đang gửi'
                GROUP BY t.TenTang, t.SucChua");

            dgvStatLuuLuong.DataSource = GetData(
                "SELECT * FROM LuotGuiXe WHERE ThoiGianVao BETWEEN @tu AND @den ORDER BY MaLuot DESC",
                new SqlParameter("@tu", tuNgay),
                new SqlParameter("@den", denNgay));

            DataTable dtDoanhThu = GetData(@"
                SELECT 
                    COUNT(*) AS TongLuotVao,
                    COUNT(CASE WHEN TrangThai = N'Đã trả' THEN 1 END) AS TongLuotRa,
                    ISNULL(SUM(TongTien), 0) AS DoanhThuVe
                FROM LuotGuiXe
                WHERE ThoiGianVao BETWEEN @tu AND @den",
                new SqlParameter("@tu", tuNgay),
                new SqlParameter("@den", denNgay));

            DataTable dtPhat = GetData(
                "SELECT ISNULL(SUM(PhiPhat), 0) AS TienPhat FROM SuCo WHERE ThoiGian BETWEEN @tu AND @den",
                new SqlParameter("@tu", tuNgay),
                new SqlParameter("@den", denNgay));

            int luotVao = Convert.ToInt32(dtDoanhThu.Rows[0]["TongLuotVao"]);
            int luotRa = Convert.ToInt32(dtDoanhThu.Rows[0]["TongLuotRa"]);
            int dtVe = Convert.ToInt32(dtDoanhThu.Rows[0]["DoanhThuVe"]);
            int tienPhat = Convert.ToInt32(dtPhat.Rows[0]["TienPhat"]);

            lblStatTongHop.Text =
                $"Tổng lượt xe vào: {luotVao}\n" +
                $"Tổng lượt xe đã trả: {luotRa}\n" +
                $"Doanh thu vé gửi xe: {dtVe:N0} VNĐ\n" +
                $"Doanh thu phí phạt sự cố: {tienPhat:N0} VNĐ\n" +
                $"Tổng doanh thu: {(dtVe + tienPhat):N0} VNĐ";
        }
    }
}