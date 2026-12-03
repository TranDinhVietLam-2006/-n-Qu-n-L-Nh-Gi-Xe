namespace QuanLyNhaXe
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblUser = new System.Windows.Forms.Label();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.lblLoginUser = new System.Windows.Forms.Label();
            this.lblLoginPass = new System.Windows.Forms.Label();
            this.txtLoginUser = new System.Windows.Forms.TextBox();
            this.txtLoginPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGoRegister = new System.Windows.Forms.Button();
            this.tabRegister = new System.Windows.Forms.TabPage();
            this.lblRegMaNV = new System.Windows.Forms.Label();
            this.lblRegHoTen = new System.Windows.Forms.Label();
            this.lblRegUser = new System.Windows.Forms.Label();
            this.lblRegPass = new System.Windows.Forms.Label();
            this.txtRegMaNV = new System.Windows.Forms.TextBox();
            this.txtRegHoTen = new System.Windows.Forms.TextBox();
            this.txtRegUser = new System.Windows.Forms.TextBox();
            this.txtRegPass = new System.Windows.Forms.TextBox();
            this.btnRegSave = new System.Windows.Forms.Button();
            this.btnRegBack = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabPage();
            this.chkDangGui = new System.Windows.Forms.CheckBox();
            this.btnDeleteLuot = new System.Windows.Forms.Button();
            this.dgvXe = new System.Windows.Forms.DataGridView();
            this.tabAddVehicle = new System.Windows.Forms.TabPage();
            this.lblAddBienSo = new System.Windows.Forms.Label();
            this.lblAddChuXe = new System.Windows.Forms.Label();
            this.lblAddLoaiXe = new System.Windows.Forms.Label();
            this.lblAddMaVe = new System.Windows.Forms.Label();
            this.lblAddTang = new System.Windows.Forms.Label();
            this.txtAddBienSo = new System.Windows.Forms.TextBox();
            this.txtAddChuXe = new System.Windows.Forms.TextBox();
            this.cboAddLoaiXe = new System.Windows.Forms.ComboBox();
            this.cboAddMaVe = new System.Windows.Forms.ComboBox();
            this.cboAddTang = new System.Windows.Forms.ComboBox();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.tabSearch = new System.Windows.Forms.TabPage();
            this.lblSearchKey = new System.Windows.Forms.Label();
            this.txtSearchKey = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvSearch = new System.Windows.Forms.DataGridView();
            this.tabCheckout = new System.Windows.Forms.TabPage();
            this.lblOutMaVe = new System.Windows.Forms.Label();
            this.txtOutMaVe = new System.Windows.Forms.TextBox();
            this.btnOutCheck = new System.Windows.Forms.Button();
            this.lblOutInfo = new System.Windows.Forms.Label();
            this.chkOutQR = new System.Windows.Forms.CheckBox();
            this.chkOutReceipt = new System.Windows.Forms.CheckBox();
            this.btnOutConfirm = new System.Windows.Forms.Button();
            this.tabIncident = new System.Windows.Forms.TabPage();
            this.lblIncBienSo = new System.Windows.Forms.Label();
            this.lblIncMaVe = new System.Windows.Forms.Label();
            this.lblIncMoTa = new System.Windows.Forms.Label();
            this.lblIncPhiPhat = new System.Windows.Forms.Label();
            this.txtIncBienSo = new System.Windows.Forms.TextBox();
            this.txtIncMaVe = new System.Windows.Forms.TextBox();
            this.txtIncMoTa = new System.Windows.Forms.TextBox();
            this.txtIncPhiPhat = new System.Windows.Forms.TextBox();
            this.btnIncSave = new System.Windows.Forms.Button();
            this.dgvSuCo = new System.Windows.Forms.DataGridView();
            this.tabManagement = new System.Windows.Forms.TabPage();
            this.tabMgmtSub = new System.Windows.Forms.TabControl();
            this.tabMgmtGia = new System.Windows.Forms.TabPage();
            this.cboMgmtLoaiXe = new System.Windows.Forms.ComboBox();
            this.txtMgmtDonGia = new System.Windows.Forms.TextBox();
            this.btnMgmtCapNhatGia = new System.Windows.Forms.Button();
            this.dgvMgmtGia = new System.Windows.Forms.DataGridView();
            this.tabMgmtVe = new System.Windows.Forms.TabPage();
            this.txtMgmtMaVe = new System.Windows.Forms.TextBox();
            this.cboMgmtLoaiVe = new System.Windows.Forms.ComboBox();
            this.btnMgmtThemVe = new System.Windows.Forms.Button();
            this.btnMgmtKhoaVe = new System.Windows.Forms.Button();
            this.dgvMgmtVe = new System.Windows.Forms.DataGridView();
            this.tabMgmtNV = new System.Windows.Forms.TabPage();
            this.txtMgmtMaNV = new System.Windows.Forms.TextBox();
            this.txtMgmtHoTen = new System.Windows.Forms.TextBox();
            this.txtMgmtUser = new System.Windows.Forms.TextBox();
            this.txtMgmtPass = new System.Windows.Forms.TextBox();
            this.cboMgmtVaiTro = new System.Windows.Forms.ComboBox();
            this.btnMgmtThemNV = new System.Windows.Forms.Button();
            this.btnMgmtXoaNV = new System.Windows.Forms.Button();
            this.dgvMgmtNV = new System.Windows.Forms.DataGridView();
            this.tabMgmtCa = new System.Windows.Forms.TabPage();
            this.cboMgmtNVCa = new System.Windows.Forms.ComboBox();
            this.dtpMgmtNgayLam = new System.Windows.Forms.DateTimePicker();
            this.cboMgmtCaTruc = new System.Windows.Forms.ComboBox();
            this.btnMgmtPhanCa = new System.Windows.Forms.Button();
            this.dgvMgmtCa = new System.Windows.Forms.DataGridView();
            this.tabStatistic = new System.Windows.Forms.TabPage();
            this.lblStatTuNgay = new System.Windows.Forms.Label();
            this.lblStatDenNgay = new System.Windows.Forms.Label();
            this.dtpStatTuNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpStatDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnStatXem = new System.Windows.Forms.Button();
            this.lblStatTongHop = new System.Windows.Forms.Label();
            this.lblStatTang = new System.Windows.Forms.Label();
            this.dgvStatTang = new System.Windows.Forms.DataGridView();
            this.lblStatLuuLuong = new System.Windows.Forms.Label();
            this.dgvStatLuuLuong = new System.Windows.Forms.DataGridView();

            this.tabControlMain.SuspendLayout();
            this.tabLogin.SuspendLayout();
            this.tabRegister.SuspendLayout();
            this.tabMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXe)).BeginInit();
            this.tabAddVehicle.SuspendLayout();
            this.tabSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearch)).BeginInit();
            this.tabCheckout.SuspendLayout();
            this.tabIncident.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuCo)).BeginInit();
            this.tabManagement.SuspendLayout();
            this.tabMgmtSub.SuspendLayout();
            this.tabMgmtGia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtGia)).BeginInit();
            this.tabMgmtVe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtVe)).BeginInit();
            this.tabMgmtNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtNV)).BeginInit();
            this.tabMgmtCa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtCa)).BeginInit();
            this.tabStatistic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatTang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatLuuLuong)).BeginInit();
            this.SuspendLayout();

            // Header
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(15, 14);
            this.lblUser.Text = "Chưa đăng nhập";

            this.btnDangXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDangXuat.Enabled = false;
            this.btnDangXuat.Location = new System.Drawing.Point(780, 9);
            this.btnDangXuat.Size = new System.Drawing.Size(95, 26);
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);

            // TabControl chính
            this.tabControlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlMain.Controls.Add(this.tabLogin);
            this.tabControlMain.Controls.Add(this.tabRegister);
            this.tabControlMain.Controls.Add(this.tabMain);
            this.tabControlMain.Controls.Add(this.tabAddVehicle);
            this.tabControlMain.Controls.Add(this.tabSearch);
            this.tabControlMain.Controls.Add(this.tabCheckout);
            this.tabControlMain.Controls.Add(this.tabIncident);
            this.tabControlMain.Controls.Add(this.tabManagement);
            this.tabControlMain.Controls.Add(this.tabStatistic);
            this.tabControlMain.Location = new System.Drawing.Point(12, 42);
            this.tabControlMain.Size = new System.Drawing.Size(865, 480);
            this.tabControlMain.SelectedIndexChanged += new System.EventHandler(this.tabControlMain_SelectedIndexChanged);

            // 1. Tab Đăng nhập
            this.tabLogin.Text = "Đăng nhập";
            this.lblLoginUser.AutoSize = true;
            this.lblLoginUser.Location = new System.Drawing.Point(30, 35);
            this.lblLoginUser.Text = "Tên đăng nhập:";

            this.txtLoginUser.Location = new System.Drawing.Point(135, 32);
            this.txtLoginUser.Size = new System.Drawing.Size(200, 22);

            this.lblLoginPass.AutoSize = true;
            this.lblLoginPass.Location = new System.Drawing.Point(30, 75);
            this.lblLoginPass.Text = "Mật khẩu:";

            this.txtLoginPass.Location = new System.Drawing.Point(135, 72);
            this.txtLoginPass.PasswordChar = '*';
            this.txtLoginPass.Size = new System.Drawing.Size(200, 22);

            this.btnLogin.Location = new System.Drawing.Point(135, 115);
            this.btnLogin.Size = new System.Drawing.Size(95, 30);
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.btnGoRegister.Location = new System.Drawing.Point(240, 115);
            this.btnGoRegister.Size = new System.Drawing.Size(95, 30);
            this.btnGoRegister.Text = "Đăng ký";
            this.btnGoRegister.Click += new System.EventHandler(this.btnGoRegister_Click);

            this.tabLogin.Controls.Add(this.btnGoRegister);
            this.tabLogin.Controls.Add(this.btnLogin);
            this.tabLogin.Controls.Add(this.txtLoginPass);
            this.tabLogin.Controls.Add(this.txtLoginUser);
            this.tabLogin.Controls.Add(this.lblLoginPass);
            this.tabLogin.Controls.Add(this.lblLoginUser);

            // 2. Tab Đăng ký
            this.tabRegister.Text = "Đăng ký";
            this.lblRegMaNV.AutoSize = true;
            this.lblRegMaNV.Location = new System.Drawing.Point(30, 30);
            this.lblRegMaNV.Text = "Mã nhân viên:";

            this.txtRegMaNV.Location = new System.Drawing.Point(135, 27);
            this.txtRegMaNV.Size = new System.Drawing.Size(200, 22);

            this.lblRegHoTen.AutoSize = true;
            this.lblRegHoTen.Location = new System.Drawing.Point(30, 65);
            this.lblRegHoTen.Text = "Họ và tên:";

            this.txtRegHoTen.Location = new System.Drawing.Point(135, 62);
            this.txtRegHoTen.Size = new System.Drawing.Size(200, 22);

            this.lblRegUser.AutoSize = true;
            this.lblRegUser.Location = new System.Drawing.Point(30, 100);
            this.lblRegUser.Text = "Tên đăng nhập:";

            this.txtRegUser.Location = new System.Drawing.Point(135, 97);
            this.txtRegUser.Size = new System.Drawing.Size(200, 22);

            this.lblRegPass.AutoSize = true;
            this.lblRegPass.Location = new System.Drawing.Point(30, 135);
            this.lblRegPass.Text = "Mật khẩu:";

            this.txtRegPass.Location = new System.Drawing.Point(135, 132);
            this.txtRegPass.PasswordChar = '*';
            this.txtRegPass.Size = new System.Drawing.Size(200, 22);

            this.btnRegSave.Location = new System.Drawing.Point(135, 175);
            this.btnRegSave.Size = new System.Drawing.Size(95, 30);
            this.btnRegSave.Text = "Đăng ký";
            this.btnRegSave.Click += new System.EventHandler(this.btnRegSave_Click);

            this.btnRegBack.Location = new System.Drawing.Point(240, 175);
            this.btnRegBack.Size = new System.Drawing.Size(95, 30);
            this.btnRegBack.Text = "Quay lại";
            this.btnRegBack.Click += new System.EventHandler(this.btnRegBack_Click);

            this.tabRegister.Controls.Add(this.btnRegBack);
            this.tabRegister.Controls.Add(this.btnRegSave);
            this.tabRegister.Controls.Add(this.txtRegPass);
            this.tabRegister.Controls.Add(this.txtRegUser);
            this.tabRegister.Controls.Add(this.txtRegHoTen);
            this.tabRegister.Controls.Add(this.txtRegMaNV);
            this.tabRegister.Controls.Add(this.lblRegPass);
            this.tabRegister.Controls.Add(this.lblRegUser);
            this.tabRegister.Controls.Add(this.lblRegHoTen);
            this.tabRegister.Controls.Add(this.lblRegMaNV);

            // 3. Tab Danh sách xe
            this.tabMain.Text = "Danh sách xe";
            this.chkDangGui.AutoSize = true;
            this.chkDangGui.Checked = true;
            this.chkDangGui.Location = new System.Drawing.Point(15, 18);
            this.chkDangGui.Text = "Chỉ hiển thị xe đang gửi trong bãi";
            this.chkDangGui.CheckedChanged += new System.EventHandler(this.chkDangGui_CheckedChanged);

            this.btnDeleteLuot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteLuot.Location = new System.Drawing.Point(730, 13);
            this.btnDeleteLuot.Size = new System.Drawing.Size(110, 26);
            this.btnDeleteLuot.Text = "Xóa dòng chọn";
            this.btnDeleteLuot.Click += new System.EventHandler(this.btnDeleteLuot_Click);

            this.dgvXe.AllowUserToAddRows = false;
            this.dgvXe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvXe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvXe.Location = new System.Drawing.Point(15, 48);
            this.dgvXe.ReadOnly = true;
            this.dgvXe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvXe.Size = new System.Drawing.Size(825, 390);

            this.tabMain.Controls.Add(this.dgvXe);
            this.tabMain.Controls.Add(this.btnDeleteLuot);
            this.tabMain.Controls.Add(this.chkDangGui);

            // 4. Tab Nhận xe vào bãi
            this.tabAddVehicle.Text = "Nhận xe vào bãi";
            this.lblAddBienSo.AutoSize = true;
            this.lblAddBienSo.Location = new System.Drawing.Point(25, 25);
            this.lblAddBienSo.Text = "Biển số xe:";

            this.txtAddBienSo.Location = new System.Drawing.Point(125, 22);
            this.txtAddBienSo.Size = new System.Drawing.Size(220, 22);

            this.lblAddChuXe.AutoSize = true;
            this.lblAddChuXe.Location = new System.Drawing.Point(25, 60);
            this.lblAddChuXe.Text = "Tên chủ xe:";

            this.txtAddChuXe.Location = new System.Drawing.Point(125, 57);
            this.txtAddChuXe.Size = new System.Drawing.Size(220, 22);

            this.lblAddLoaiXe.AutoSize = true;
            this.lblAddLoaiXe.Location = new System.Drawing.Point(25, 95);
            this.lblAddLoaiXe.Text = "Loại xe:";

            this.cboAddLoaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAddLoaiXe.Location = new System.Drawing.Point(125, 92);
            this.cboAddLoaiXe.Size = new System.Drawing.Size(220, 24);

            this.lblAddMaVe.AutoSize = true;
            this.lblAddMaVe.Location = new System.Drawing.Point(25, 130);
            this.lblAddMaVe.Text = "Mã vé:";

            this.cboAddMaVe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAddMaVe.Location = new System.Drawing.Point(125, 127);
            this.cboAddMaVe.Size = new System.Drawing.Size(220, 24);

            this.lblAddTang.AutoSize = true;
            this.lblAddTang.Location = new System.Drawing.Point(25, 165);
            this.lblAddTang.Text = "Tầng gửi:";

            this.cboAddTang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAddTang.Location = new System.Drawing.Point(125, 162);
            this.cboAddTang.Size = new System.Drawing.Size(220, 24);

            this.btnAddSave.Location = new System.Drawing.Point(125, 205);
            this.btnAddSave.Size = new System.Drawing.Size(130, 30);
            this.btnAddSave.Text = "Lưu thông tin";
            this.btnAddSave.Click += new System.EventHandler(this.btnAddSave_Click);

            this.tabAddVehicle.Controls.Add(this.btnAddSave);
            this.tabAddVehicle.Controls.Add(this.cboAddTang);
            this.tabAddVehicle.Controls.Add(this.cboAddMaVe);
            this.tabAddVehicle.Controls.Add(this.cboAddLoaiXe);
            this.tabAddVehicle.Controls.Add(this.txtAddChuXe);
            this.tabAddVehicle.Controls.Add(this.txtAddBienSo);
            this.tabAddVehicle.Controls.Add(this.lblAddTang);
            this.tabAddVehicle.Controls.Add(this.lblAddMaVe);
            this.tabAddVehicle.Controls.Add(this.lblAddLoaiXe);
            this.tabAddVehicle.Controls.Add(this.lblAddChuXe);
            this.tabAddVehicle.Controls.Add(this.lblAddBienSo);

            // 5. Tab Tra cứu xe
            this.tabSearch.Text = "Tra cứu xe";
            this.lblSearchKey.AutoSize = true;
            this.lblSearchKey.Location = new System.Drawing.Point(15, 20);
            this.lblSearchKey.Text = "Biển số hoặc Tên chủ xe:";

            this.txtSearchKey.Location = new System.Drawing.Point(165, 17);
            this.txtSearchKey.Size = new System.Drawing.Size(260, 22);

            this.btnSearch.Location = new System.Drawing.Point(435, 15);
            this.btnSearch.Size = new System.Drawing.Size(100, 26);
            this.btnSearch.Text = "Tra cứu";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.dgvSearch.AllowUserToAddRows = false;
            this.dgvSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSearch.Location = new System.Drawing.Point(15, 52);
            this.dgvSearch.ReadOnly = true;
            this.dgvSearch.Size = new System.Drawing.Size(825, 385);

            this.tabSearch.Controls.Add(this.dgvSearch);
            this.tabSearch.Controls.Add(this.btnSearch);
            this.tabSearch.Controls.Add(this.txtSearchKey);
            this.tabSearch.Controls.Add(this.lblSearchKey);

            // 6. Tab Trả xe
            this.tabCheckout.Text = "Trả xe";
            this.lblOutMaVe.AutoSize = true;
            this.lblOutMaVe.Location = new System.Drawing.Point(25, 25);
            this.lblOutMaVe.Text = "Nhập mã vé:";

            this.txtOutMaVe.Location = new System.Drawing.Point(115, 22);
            this.txtOutMaVe.Size = new System.Drawing.Size(180, 22);

            this.btnOutCheck.Location = new System.Drawing.Point(305, 20);
            this.btnOutCheck.Size = new System.Drawing.Size(110, 26);
            this.btnOutCheck.Text = "Kiểm tra vé";
            this.btnOutCheck.Click += new System.EventHandler(this.btnOutCheck_Click);

            this.lblOutInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOutInfo.Location = new System.Drawing.Point(25, 60);
            this.lblOutInfo.Padding = new System.Windows.Forms.Padding(8);
            this.lblOutInfo.Size = new System.Drawing.Size(390, 115);
            this.lblOutInfo.Text = "Chưa có thông tin vé.";

            this.chkOutQR.AutoSize = true;
            this.chkOutQR.Location = new System.Drawing.Point(25, 190);
            this.chkOutQR.Text = "Thanh toán qua mã QR";

            this.chkOutReceipt.AutoSize = true;
            this.chkOutReceipt.Checked = true;
            this.chkOutReceipt.Location = new System.Drawing.Point(25, 218);
            this.chkOutReceipt.Text = "In biên lai thanh toán";

            this.btnOutConfirm.Location = new System.Drawing.Point(115, 255);
            this.btnOutConfirm.Size = new System.Drawing.Size(180, 32);
            this.btnOutConfirm.Text = "Xác nhận trả xe";
            this.btnOutConfirm.Click += new System.EventHandler(this.btnOutConfirm_Click);

            this.tabCheckout.Controls.Add(this.btnOutConfirm);
            this.tabCheckout.Controls.Add(this.chkOutReceipt);
            this.tabCheckout.Controls.Add(this.chkOutQR);
            this.tabCheckout.Controls.Add(this.lblOutInfo);
            this.tabCheckout.Controls.Add(this.btnOutCheck);
            this.tabCheckout.Controls.Add(this.txtOutMaVe);
            this.tabCheckout.Controls.Add(this.lblOutMaVe);

            // 7. Tab Xử lý sự cố
            this.tabIncident.Text = "Xử lý sự cố";
            this.lblIncBienSo.AutoSize = true;
            this.lblIncBienSo.Location = new System.Drawing.Point(20, 25);
            this.lblIncBienSo.Text = "Biển số xe:";

            this.txtIncBienSo.Location = new System.Drawing.Point(115, 22);
            this.txtIncBienSo.Size = new System.Drawing.Size(180, 22);

            this.lblIncMaVe.AutoSize = true;
            this.lblIncMaVe.Location = new System.Drawing.Point(20, 60);
            this.lblIncMaVe.Text = "Mã vé (nếu có):";

            this.txtIncMaVe.Location = new System.Drawing.Point(115, 57);
            this.txtIncMaVe.Size = new System.Drawing.Size(180, 22);

            this.lblIncMoTa.AutoSize = true;
            this.lblIncMoTa.Location = new System.Drawing.Point(20, 95);
            this.lblIncMoTa.Text = "Mô tả sự cố:";

            this.txtIncMoTa.Location = new System.Drawing.Point(115, 92);
            this.txtIncMoTa.Multiline = true;
            this.txtIncMoTa.Size = new System.Drawing.Size(180, 75);

            this.lblIncPhiPhat.AutoSize = true;
            this.lblIncPhiPhat.Location = new System.Drawing.Point(20, 180);
            this.lblIncPhiPhat.Text = "Phí phạt (VNĐ):";

            this.txtIncPhiPhat.Location = new System.Drawing.Point(115, 177);
            this.txtIncPhiPhat.Size = new System.Drawing.Size(180, 22);
            this.txtIncPhiPhat.Text = "50000";

            this.btnIncSave.Location = new System.Drawing.Point(115, 215);
            this.btnIncSave.Size = new System.Drawing.Size(180, 30);
            this.btnIncSave.Text = "Lưu biên bản sự cố";
            this.btnIncSave.Click += new System.EventHandler(this.btnIncSave_Click);

            this.dgvSuCo.AllowUserToAddRows = false;
            this.dgvSuCo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSuCo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuCo.Location = new System.Drawing.Point(315, 22);
            this.dgvSuCo.ReadOnly = true;
            this.dgvSuCo.Size = new System.Drawing.Size(525, 415);

            this.tabIncident.Controls.Add(this.dgvSuCo);
            this.tabIncident.Controls.Add(this.btnIncSave);
            this.tabIncident.Controls.Add(this.txtIncPhiPhat);
            this.tabIncident.Controls.Add(this.txtIncMoTa);
            this.tabIncident.Controls.Add(this.txtIncMaVe);
            this.tabIncident.Controls.Add(this.txtIncBienSo);
            this.tabIncident.Controls.Add(this.lblIncPhiPhat);
            this.tabIncident.Controls.Add(this.lblIncMoTa);
            this.tabIncident.Controls.Add(this.lblIncMaVe);
            this.tabIncident.Controls.Add(this.lblIncBienSo);

            // 8. Tab Quản lý bãi xe
            this.tabManagement.Text = "Quản lý bãi xe";
            this.tabMgmtSub.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMgmtSub.Controls.Add(this.tabMgmtGia);
            this.tabMgmtSub.Controls.Add(this.tabMgmtVe);
            this.tabMgmtSub.Controls.Add(this.tabMgmtNV);
            this.tabMgmtSub.Controls.Add(this.tabMgmtCa);
            this.tabMgmtSub.Location = new System.Drawing.Point(10, 10);
            this.tabMgmtSub.Size = new System.Drawing.Size(835, 430);

            // 8.1 Bảng giá
            this.tabMgmtGia.Text = "Bảng giá";
            this.cboMgmtLoaiXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMgmtLoaiXe.Items.AddRange(new object[] { "Xe máy", "Ô tô" });
            this.cboMgmtLoaiXe.Location = new System.Drawing.Point(15, 18);
            this.cboMgmtLoaiXe.SelectedIndex = 0;
            this.cboMgmtLoaiXe.Size = new System.Drawing.Size(130, 24);

            this.txtMgmtDonGia.Location = new System.Drawing.Point(155, 18);
            this.txtMgmtDonGia.Size = new System.Drawing.Size(130, 22);

            this.btnMgmtCapNhatGia.Location = new System.Drawing.Point(295, 16);
            this.btnMgmtCapNhatGia.Size = new System.Drawing.Size(110, 26);
            this.btnMgmtCapNhatGia.Text = "Cập nhật giá";
            this.btnMgmtCapNhatGia.Click += new System.EventHandler(this.btnMgmtCapNhatGia_Click);

            this.dgvMgmtGia.AllowUserToAddRows = false;
            this.dgvMgmtGia.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMgmtGia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMgmtGia.Location = new System.Drawing.Point(15, 55);
            this.dgvMgmtGia.ReadOnly = true;
            this.dgvMgmtGia.Size = new System.Drawing.Size(795, 335);

            this.tabMgmtGia.Controls.Add(this.dgvMgmtGia);
            this.tabMgmtGia.Controls.Add(this.btnMgmtCapNhatGia);
            this.tabMgmtGia.Controls.Add(this.txtMgmtDonGia);
            this.tabMgmtGia.Controls.Add(this.cboMgmtLoaiXe);

            // 8.2 Phôi vé xe
            this.tabMgmtVe.Text = "Quản lý vé xe";
            this.txtMgmtMaVe.Location = new System.Drawing.Point(15, 18);
            this.txtMgmtMaVe.Size = new System.Drawing.Size(120, 22);

            this.cboMgmtLoaiVe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMgmtLoaiVe.Items.AddRange(new object[] { "Vé lượt", "Vé tháng" });
            this.cboMgmtLoaiVe.Location = new System.Drawing.Point(145, 18);
            this.cboMgmtLoaiVe.SelectedIndex = 0;
            this.cboMgmtLoaiVe.Size = new System.Drawing.Size(120, 24);

            this.btnMgmtThemVe.Location = new System.Drawing.Point(275, 16);
            this.btnMgmtThemVe.Size = new System.Drawing.Size(100, 26);
            this.btnMgmtThemVe.Text = "Thêm vé";
            this.btnMgmtThemVe.Click += new System.EventHandler(this.btnMgmtThemVe_Click);

            this.btnMgmtKhoaVe.Location = new System.Drawing.Point(385, 16);
            this.btnMgmtKhoaVe.Size = new System.Drawing.Size(110, 26);
            this.btnMgmtKhoaVe.Text = "Khóa / Mất vé";
            this.btnMgmtKhoaVe.Click += new System.EventHandler(this.btnMgmtKhoaVe_Click);

            this.dgvMgmtVe.AllowUserToAddRows = false;
            this.dgvMgmtVe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMgmtVe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMgmtVe.Location = new System.Drawing.Point(15, 55);
            this.dgvMgmtVe.ReadOnly = true;
            this.dgvMgmtVe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMgmtVe.Size = new System.Drawing.Size(795, 335);

            this.tabMgmtVe.Controls.Add(this.dgvMgmtVe);
            this.tabMgmtVe.Controls.Add(this.btnMgmtKhoaVe);
            this.tabMgmtVe.Controls.Add(this.btnMgmtThemVe);
            this.tabMgmtVe.Controls.Add(this.cboMgmtLoaiVe);
            this.tabMgmtVe.Controls.Add(this.txtMgmtMaVe);

            // 8.3 Nhân viên
            this.tabMgmtNV.Text = "Nhân viên";
            this.txtMgmtMaNV.Location = new System.Drawing.Point(15, 18);
            this.txtMgmtMaNV.Size = new System.Drawing.Size(75, 22);

            this.txtMgmtHoTen.Location = new System.Drawing.Point(98, 18);
            this.txtMgmtHoTen.Size = new System.Drawing.Size(160, 22);

            this.txtMgmtUser.Location = new System.Drawing.Point(266, 18);
            this.txtMgmtUser.Size = new System.Drawing.Size(105, 22);

            this.txtMgmtPass.Location = new System.Drawing.Point(379, 18);
            this.txtMgmtPass.Size = new System.Drawing.Size(95, 22);

            this.cboMgmtVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMgmtVaiTro.Items.AddRange(new object[] { "NhanVien", "QuanLy" });
            this.cboMgmtVaiTro.Location = new System.Drawing.Point(482, 18);
            this.cboMgmtVaiTro.SelectedIndex = 0;
            this.cboMgmtVaiTro.Size = new System.Drawing.Size(95, 24);

            this.btnMgmtThemNV.Location = new System.Drawing.Point(585, 16);
            this.btnMgmtThemNV.Size = new System.Drawing.Size(75, 26);
            this.btnMgmtThemNV.Text = "Thêm";
            this.btnMgmtThemNV.Click += new System.EventHandler(this.btnMgmtThemNV_Click);

            this.btnMgmtXoaNV.Location = new System.Drawing.Point(668, 16);
            this.btnMgmtXoaNV.Size = new System.Drawing.Size(75, 26);
            this.btnMgmtXoaNV.Text = "Xóa";
            this.btnMgmtXoaNV.Click += new System.EventHandler(this.btnMgmtXoaNV_Click);

            this.dgvMgmtNV.AllowUserToAddRows = false;
            this.dgvMgmtNV.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMgmtNV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMgmtNV.Location = new System.Drawing.Point(15, 55);
            this.dgvMgmtNV.ReadOnly = true;
            this.dgvMgmtNV.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMgmtNV.Size = new System.Drawing.Size(795, 335);

            this.tabMgmtNV.Controls.Add(this.dgvMgmtNV);
            this.tabMgmtNV.Controls.Add(this.btnMgmtXoaNV);
            this.tabMgmtNV.Controls.Add(this.btnMgmtThemNV);
            this.tabMgmtNV.Controls.Add(this.cboMgmtVaiTro);
            this.tabMgmtNV.Controls.Add(this.txtMgmtPass);
            this.tabMgmtNV.Controls.Add(this.txtMgmtUser);
            this.tabMgmtNV.Controls.Add(this.txtMgmtHoTen);
            this.tabMgmtNV.Controls.Add(this.txtMgmtMaNV);

            // 8.4 Ca làm việc
            this.tabMgmtCa.Text = "Ca làm việc";
            this.cboMgmtNVCa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMgmtNVCa.Location = new System.Drawing.Point(15, 18);
            this.cboMgmtNVCa.Size = new System.Drawing.Size(180, 24);

            this.dtpMgmtNgayLam.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMgmtNgayLam.Location = new System.Drawing.Point(205, 18);
            this.dtpMgmtNgayLam.Size = new System.Drawing.Size(120, 22);

            this.cboMgmtCaTruc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMgmtCaTruc.Items.AddRange(new object[] { "Ca Sáng", "Ca Chiều", "Ca Đêm" });
            this.cboMgmtCaTruc.Location = new System.Drawing.Point(335, 18);
            this.cboMgmtCaTruc.SelectedIndex = 0;
            this.cboMgmtCaTruc.Size = new System.Drawing.Size(120, 24);

            this.btnMgmtPhanCa.Location = new System.Drawing.Point(465, 16);
            this.btnMgmtPhanCa.Size = new System.Drawing.Size(110, 26);
            this.btnMgmtPhanCa.Text = "Phân công ca";
            this.btnMgmtPhanCa.Click += new System.EventHandler(this.btnMgmtPhanCa_Click);

            this.dgvMgmtCa.AllowUserToAddRows = false;
            this.dgvMgmtCa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMgmtCa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMgmtCa.Location = new System.Drawing.Point(15, 55);
            this.dgvMgmtCa.ReadOnly = true;
            this.dgvMgmtCa.Size = new System.Drawing.Size(795, 335);

            this.tabMgmtCa.Controls.Add(this.dgvMgmtCa);
            this.tabMgmtCa.Controls.Add(this.btnMgmtPhanCa);
            this.tabMgmtCa.Controls.Add(this.cboMgmtCaTruc);
            this.tabMgmtCa.Controls.Add(this.dtpMgmtNgayLam);
            this.tabMgmtCa.Controls.Add(this.cboMgmtNVCa);

            this.tabManagement.Controls.Add(this.tabMgmtSub);

            // 9. Tab Thống kê
            this.tabStatistic.Text = "Thống kê";
            this.lblStatTuNgay.AutoSize = true;
            this.lblStatTuNgay.Location = new System.Drawing.Point(15, 18);
            this.lblStatTuNgay.Text = "Từ ngày:";

            this.dtpStatTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStatTuNgay.Location = new System.Drawing.Point(75, 15);
            this.dtpStatTuNgay.Size = new System.Drawing.Size(115, 22);

            this.lblStatDenNgay.AutoSize = true;
            this.lblStatDenNgay.Location = new System.Drawing.Point(205, 18);
            this.lblStatDenNgay.Text = "Đến ngày:";

            this.dtpStatDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStatDenNgay.Location = new System.Drawing.Point(270, 15);
            this.dtpStatDenNgay.Size = new System.Drawing.Size(115, 22);

            this.btnStatXem.Location = new System.Drawing.Point(400, 13);
            this.btnStatXem.Size = new System.Drawing.Size(110, 26);
            this.btnStatXem.Text = "Xem thống kê";
            this.btnStatXem.Click += new System.EventHandler(this.btnStatXem_Click);

            this.lblStatTongHop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatTongHop.Location = new System.Drawing.Point(15, 50);
            this.lblStatTongHop.Padding = new System.Windows.Forms.Padding(8);
            this.lblStatTongHop.Size = new System.Drawing.Size(340, 135);

            this.lblStatTang.AutoSize = true;
            this.lblStatTang.Location = new System.Drawing.Point(370, 50);
            this.lblStatTang.Text = "Tình trạng chỗ trống theo tầng:";

            this.dgvStatTang.AllowUserToAddRows = false;
            this.dgvStatTang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStatTang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatTang.Location = new System.Drawing.Point(370, 70);
            this.dgvStatTang.ReadOnly = true;
            this.dgvStatTang.Size = new System.Drawing.Size(470, 115);

            this.lblStatLuuLuong.AutoSize = true;
            this.lblStatLuuLuong.Location = new System.Drawing.Point(15, 198);
            this.lblStatLuuLuong.Text = "Lưu lượng xe ra vào trong khoảng thời gian chọn:";

            this.dgvStatLuuLuong.AllowUserToAddRows = false;
            this.dgvStatLuuLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStatLuuLuong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatLuuLuong.Location = new System.Drawing.Point(15, 218);
            this.dgvStatLuuLuong.ReadOnly = true;
            this.dgvStatLuuLuong.Size = new System.Drawing.Size(825, 220);

            this.tabStatistic.Controls.Add(this.dgvStatLuuLuong);
            this.tabStatistic.Controls.Add(this.lblStatLuuLuong);
            this.tabStatistic.Controls.Add(this.dgvStatTang);
            this.tabStatistic.Controls.Add(this.lblStatTang);
            this.tabStatistic.Controls.Add(this.lblStatTongHop);
            this.tabStatistic.Controls.Add(this.btnStatXem);
            this.tabStatistic.Controls.Add(this.dtpStatDenNgay);
            this.tabStatistic.Controls.Add(this.lblStatDenNgay);
            this.tabStatistic.Controls.Add(this.dtpStatTuNgay);
            this.tabStatistic.Controls.Add(this.lblStatTuNgay);

            // Form1
            this.ClientSize = new System.Drawing.Size(890, 535);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.lblUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(905, 575);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý nhà xe";

            this.tabControlMain.ResumeLayout(false);
            this.tabLogin.ResumeLayout(false);
            this.tabLogin.PerformLayout();
            this.tabRegister.ResumeLayout(false);
            this.tabRegister.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXe)).EndInit();
            this.tabAddVehicle.ResumeLayout(false);
            this.tabAddVehicle.PerformLayout();
            this.tabSearch.ResumeLayout(false);
            this.tabSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearch)).EndInit();
            this.tabCheckout.ResumeLayout(false);
            this.tabCheckout.PerformLayout();
            this.tabIncident.ResumeLayout(false);
            this.tabIncident.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuCo)).EndInit();
            this.tabManagement.ResumeLayout(false);
            this.tabMgmtSub.ResumeLayout(false);
            this.tabMgmtGia.ResumeLayout(false);
            this.tabMgmtGia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtGia)).EndInit();
            this.tabMgmtVe.ResumeLayout(false);
            this.tabMgmtVe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtVe)).EndInit();
            this.tabMgmtNV.ResumeLayout(false);
            this.tabMgmtNV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtNV)).EndInit();
            this.tabMgmtCa.ResumeLayout(false);
            this.tabMgmtCa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMgmtCa)).EndInit();
            this.tabStatistic.ResumeLayout(false);
            this.tabStatistic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatTang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatLuuLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.TabControl tabControlMain, tabMgmtSub;
        private System.Windows.Forms.TabPage tabLogin, tabRegister, tabMain, tabAddVehicle, tabSearch, tabCheckout, tabIncident, tabManagement, tabStatistic;
        private System.Windows.Forms.TabPage tabMgmtGia, tabMgmtVe, tabMgmtNV, tabMgmtCa;

        private System.Windows.Forms.Label lblLoginUser, lblLoginPass;
        private System.Windows.Forms.TextBox txtLoginUser, txtLoginPass;
        private System.Windows.Forms.Button btnLogin, btnGoRegister;

        private System.Windows.Forms.Label lblRegMaNV, lblRegHoTen, lblRegUser, lblRegPass;
        private System.Windows.Forms.TextBox txtRegMaNV, txtRegHoTen, txtRegUser, txtRegPass;
        private System.Windows.Forms.Button btnRegSave, btnRegBack;

        private System.Windows.Forms.CheckBox chkDangGui;
        private System.Windows.Forms.Button btnDeleteLuot;
        private System.Windows.Forms.DataGridView dgvXe;

        private System.Windows.Forms.Label lblAddBienSo, lblAddChuXe, lblAddLoaiXe, lblAddMaVe, lblAddTang;
        private System.Windows.Forms.TextBox txtAddBienSo, txtAddChuXe;
        private System.Windows.Forms.ComboBox cboAddLoaiXe, cboAddMaVe, cboAddTang;
        private System.Windows.Forms.Button btnAddSave;

        private System.Windows.Forms.Label lblSearchKey;
        private System.Windows.Forms.TextBox txtSearchKey;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvSearch;

        private System.Windows.Forms.Label lblOutMaVe, lblOutInfo;
        private System.Windows.Forms.TextBox txtOutMaVe;
        private System.Windows.Forms.Button btnOutCheck, btnOutConfirm;
        private System.Windows.Forms.CheckBox chkOutQR, chkOutReceipt;

        private System.Windows.Forms.Label lblIncBienSo, lblIncMaVe, lblIncMoTa, lblIncPhiPhat;
        private System.Windows.Forms.TextBox txtIncBienSo, txtIncMaVe, txtIncMoTa, txtIncPhiPhat;
        private System.Windows.Forms.Button btnIncSave;
        private System.Windows.Forms.DataGridView dgvSuCo;

        private System.Windows.Forms.ComboBox cboMgmtLoaiXe, cboMgmtLoaiVe, cboMgmtVaiTro, cboMgmtNVCa, cboMgmtCaTruc;
        private System.Windows.Forms.TextBox txtMgmtDonGia, txtMgmtMaVe, txtMgmtMaNV, txtMgmtHoTen, txtMgmtUser, txtMgmtPass;
        private System.Windows.Forms.Button btnMgmtCapNhatGia, btnMgmtThemVe, btnMgmtKhoaVe, btnMgmtThemNV, btnMgmtXoaNV, btnMgmtPhanCa;
        private System.Windows.Forms.DateTimePicker dtpMgmtNgayLam;
        private System.Windows.Forms.DataGridView dgvMgmtGia, dgvMgmtVe, dgvMgmtNV, dgvMgmtCa;

        private System.Windows.Forms.Label lblStatTuNgay, lblStatDenNgay, lblStatTongHop, lblStatTang, lblStatLuuLuong;
        private System.Windows.Forms.DateTimePicker dtpStatTuNgay, dtpStatDenNgay;
        private System.Windows.Forms.Button btnStatXem;
        private System.Windows.Forms.DataGridView dgvStatTang, dgvStatLuuLuong;
    }
}