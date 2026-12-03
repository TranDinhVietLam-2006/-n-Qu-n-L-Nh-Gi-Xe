using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhaXe
{
    public partial class Form1
    {
        // 1. ĐĂNG NHẬP
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = GetData(
                    "SELECT HoTen, VaiTro FROM TaiKhoan WHERE TenDangNhap = @u AND MatKhau = @p",
                    new SqlParameter("@u", txtLoginUser.Text.Trim()),
                    new SqlParameter("@p", txtLoginPass.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    currentUser = dt.Rows[0]["HoTen"].ToString();
                    PhanQuyen(dt.Rows[0]["VaiTro"].ToString());
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnGoRegister_Click(object sender, EventArgs e)
        {
            tabControlMain.SelectedTab = tabRegister;
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            currentUser = "";
            txtLoginPass.Clear();
            PhanQuyen("");
        }

        // 2. ĐĂNG KÝ TÀI KHOẢN NHÂN VIÊN
        private void btnRegSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRegMaNV.Text) || string.IsNullOrWhiteSpace(txtRegUser.Text) ||
                string.IsNullOrWhiteSpace(txtRegPass.Text) || string.IsNullOrWhiteSpace(txtRegHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            try
            {
                ExecuteSql(
                    "INSERT INTO TaiKhoan VALUES (@ma, @u, @p, @ht, 'NhanVien')",
                    new SqlParameter("@ma", txtRegMaNV.Text.Trim().ToUpper()),
                    new SqlParameter("@u", txtRegUser.Text.Trim()),
                    new SqlParameter("@p", txtRegPass.Text.Trim()),
                    new SqlParameter("@ht", txtRegHoTen.Text.Trim()));

                MessageBox.Show("Đăng ký tài khoản thành công.");
                txtRegMaNV.Clear();
                txtRegHoTen.Clear();
                txtRegUser.Clear();
                txtRegPass.Clear();
                tabControlMain.SelectedTab = tabLogin;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký: " + ex.Message);
            }
        }

        private void btnRegBack_Click(object sender, EventArgs e)
        {
            tabControlMain.SelectedTab = tabLogin;
        }
    }
}