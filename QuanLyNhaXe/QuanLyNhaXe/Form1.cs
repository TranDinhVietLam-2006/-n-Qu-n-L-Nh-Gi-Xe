using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuanLyNhaXe
{
    public partial class Form1 : Form
    {
        private readonly string connStr = $@"Data Source={(File.Exists("server.txt") ? File.ReadAllText("server.txt").Trim() : "localhost")};Initial Catalog=QuanLyNhaXe;Integrated Security=True";
        private string currentUser = "";
        private string currentRole = "";

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        private void SetPlaceholder(TextBox box, string text)
        {
            SendMessage(box.Handle, 0x1501, 1, text);
        }

        public Form1()
        {
            InitializeComponent();
            CauHinhCoGianManHinh();

            SetPlaceholder(txtMgmtMaNV, "Mã NV ");
            SetPlaceholder(txtMgmtHoTen, "Họ và tên");
            SetPlaceholder(txtMgmtUser, "Tên đăng nhập");
            SetPlaceholder(txtMgmtPass, "Mật khẩu");
            SetPlaceholder(txtMgmtDonGia, "Nhập đơn giá mới");
            SetPlaceholder(txtMgmtMaVe, "Mã vé (VD: VE06)");

            dtpStatTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpStatDenNgay.Value = DateTime.Today;
            PhanQuyen("");
        }

        private void CauHinhCoGianManHinh()
        {
            this.SuspendLayout();
            this.MinimumSize = System.Drawing.Size.Empty;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.PerformAutoScale();
            this.ResumeLayout(true);

            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = this.Size;

            AnchorStyles full = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteLuot.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tabControlMain.Anchor = full;
            dgvXe.Anchor = full;
            dgvSearch.Anchor = full;
            dgvSuCo.Anchor = full;
            tabMgmtSub.Anchor = full;
            dgvMgmtGia.Anchor = full;
            dgvMgmtVe.Anchor = full;
            dgvMgmtNV.Anchor = full;
            dgvMgmtCa.Anchor = full;
            dgvStatTang.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvStatLuuLuong.Anchor = full;

            DinhDangTatCaBang(dgvXe, dgvSearch, dgvSuCo, dgvMgmtGia, dgvMgmtVe, dgvMgmtNV, dgvMgmtCa, dgvStatTang, dgvStatLuuLuong);
        }

        private void DinhDangTatCaBang(params DataGridView[] dsBang)
        {
            foreach (DataGridView dgv in dsBang)
            {
                dgv.DataBindingComplete += (s, e) => CanChinhCotBang(dgv);
                dgv.SizeChanged += (s, e) => CanChinhCotBang(dgv);
            }
        }

        private void CanChinhCotBang(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
            }
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            int totalWidth = dgv.RowHeadersVisible ? dgv.RowHeadersWidth : 0;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.Visible) totalWidth += col.Width;
            }

            if (totalWidth < dgv.ClientSize.Width)
            {
                dgv.Columns[dgv.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private DataTable GetData(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private int ExecuteSql(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private void PhanQuyen(string role)
        {
            currentRole = role;
            tabControlMain.TabPages.Clear();

            if (string.IsNullOrEmpty(role))
            {
                tabControlMain.TabPages.Add(tabLogin);
                tabControlMain.TabPages.Add(tabRegister);
                lblUser.Text = "Chưa đăng nhập";
                btnDangXuat.Enabled = false;
                return;
            }

            lblUser.Text = $"Tài khoản: {currentUser} ({currentRole})";
            btnDangXuat.Enabled = true;

            tabControlMain.TabPages.Add(tabMain);
            tabControlMain.TabPages.Add(tabAddVehicle);
            tabControlMain.TabPages.Add(tabSearch);
            tabControlMain.TabPages.Add(tabCheckout);
            tabControlMain.TabPages.Add(tabIncident);

            if (role == "QuanLy")
            {
                tabControlMain.TabPages.Add(tabManagement);
                btnDeleteLuot.Enabled = true;
            }
            else
            {
                btnDeleteLuot.Enabled = false;
            }

            tabControlMain.TabPages.Add(tabStatistic);
            LoadDanhSachXe();
        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMain.SelectedTab == tabMain) LoadDanhSachXe();
            else if (tabControlMain.SelectedTab == tabAddVehicle) LoadAddVehicleData();
            else if (tabControlMain.SelectedTab == tabSearch) LoadSearchData();
            else if (tabControlMain.SelectedTab == tabIncident) LoadIncidentData();
            else if (tabControlMain.SelectedTab == tabManagement) LoadManagementData();
            else if (tabControlMain.SelectedTab == tabStatistic) LoadStatisticData();
        }
    }
}