#nullable disable
namespace DeliveryManagement.GUI.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.brandArt = new DeliveryManagement.GUI.Widgets.BrandArtPanel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblClose = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTabLogin = new System.Windows.Forms.Label();
            this.lblTabRegister = new System.Windows.Forms.Label();
            this.pnlTabLine = new System.Windows.Forms.Panel();
            this.pnlTabIndicator = new System.Windows.Forms.Panel();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblGoRegister = new System.Windows.Forms.Label();
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblRegUsername = new System.Windows.Forms.Label();
            this.txtRegUsername = new System.Windows.Forms.TextBox();
            this.lblRegPassword = new System.Windows.Forms.Label();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.chkShowRegPassword = new System.Windows.Forms.CheckBox();
            this.lblStrength = new System.Windows.Forms.Label();
            this.lblRegError = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblGoLogin = new System.Windows.Forms.Label();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.pnlRight.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlRegister.SuspendLayout();
            this.SuspendLayout();
            //
            // brandArt (ảnh nền thương hiệu vẽ bằng GDI+)
            //
            this.brandArt.Dock = System.Windows.Forms.DockStyle.Left;
            this.brandArt.Name = "brandArt";
            this.brandArt.Size = new System.Drawing.Size(420, 680);
            this.brandArt.TabIndex = 0;
            //
            // pnlRight
            //
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.lblClose);
            this.pnlRight.Controls.Add(this.lblTitle);
            this.pnlRight.Controls.Add(this.lblSubtitle);
            this.pnlRight.Controls.Add(this.lblTabLogin);
            this.pnlRight.Controls.Add(this.lblTabRegister);
            this.pnlRight.Controls.Add(this.pnlTabIndicator);
            this.pnlRight.Controls.Add(this.pnlTabLine);
            this.pnlRight.Controls.Add(this.pnlLogin);
            this.pnlRight.Controls.Add(this.pnlRegister);
            this.pnlRight.Controls.Add(this.lblDbStatus);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(580, 680);
            this.pnlRight.TabIndex = 1;
            //
            // lblClose
            //
            this.lblClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblClose.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblClose.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblClose.Location = new System.Drawing.Point(534, 10);
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(36, 32);
            this.lblClose.TabIndex = 0;
            this.lblClose.Text = "✕";
            this.lblClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(48, 52);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(484, 46);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Đăng nhập";
            //
            // lblSubtitle
            //
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(50, 100);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(482, 24);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Chào mừng bạn quay lại Tốc Hành Express.";
            //
            // lblTabLogin
            //
            this.lblTabLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTabLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTabLogin.Location = new System.Drawing.Point(48, 142);
            this.lblTabLogin.Name = "lblTabLogin";
            this.lblTabLogin.Size = new System.Drawing.Size(130, 32);
            this.lblTabLogin.TabIndex = 3;
            this.lblTabLogin.Text = "Đăng nhập";
            this.lblTabLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTabRegister
            //
            this.lblTabRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTabRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTabRegister.Location = new System.Drawing.Point(182, 142);
            this.lblTabRegister.Name = "lblTabRegister";
            this.lblTabRegister.Size = new System.Drawing.Size(150, 32);
            this.lblTabRegister.TabIndex = 4;
            this.lblTabRegister.Text = "Đăng ký";
            this.lblTabRegister.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlTabLine / pnlTabIndicator
            //
            this.pnlTabLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTabLine.Location = new System.Drawing.Point(48, 175);
            this.pnlTabLine.Name = "pnlTabLine";
            this.pnlTabLine.Size = new System.Drawing.Size(484, 1);
            this.pnlTabLine.TabIndex = 5;
            this.pnlTabIndicator.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlTabIndicator.Location = new System.Drawing.Point(48, 174);
            this.pnlTabIndicator.Name = "pnlTabIndicator";
            this.pnlTabIndicator.Size = new System.Drawing.Size(130, 3);
            this.pnlTabIndicator.TabIndex = 6;
            //
            // pnlLogin
            //
            this.pnlLogin.Controls.Add(this.lblUsername);
            this.pnlLogin.Controls.Add(this.txtUsername);
            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.chkShowPassword);
            this.pnlLogin.Controls.Add(this.lblError);
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlLogin.Controls.Add(this.lblGoRegister);
            this.pnlLogin.Location = new System.Drawing.Point(48, 198);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(484, 444);
            this.pnlLogin.TabIndex = 7;
            //
            // login controls
            //
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUsername.Location = new System.Drawing.Point(0, 24);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(300, 20);
            this.lblUsername.Text = "Tên đăng nhập";
            this.txtUsername.Location = new System.Drawing.Point(0, 46);
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Nhập tên đăng nhập";
            this.txtUsername.Size = new System.Drawing.Size(484, 29);
            this.txtUsername.TabIndex = 0;
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPassword.Location = new System.Drawing.Point(0, 100);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(300, 20);
            this.lblPassword.Text = "Mật khẩu";
            this.txtPassword.Location = new System.Drawing.Point(0, 122);
            this.txtPassword.MaxLength = 100;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Nhập mật khẩu";
            this.txtPassword.Size = new System.Drawing.Size(484, 29);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkShowPassword.Location = new System.Drawing.Point(2, 166);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.TabIndex = 2;
            this.chkShowPassword.Text = "Hiện mật khẩu";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblError.Location = new System.Drawing.Point(0, 202);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(484, 40);
            this.btnLogin.Location = new System.Drawing.Point(0, 250);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(484, 50);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "ĐĂNG NHẬP";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.lblGoRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblGoRegister.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblGoRegister.Location = new System.Drawing.Point(0, 320);
            this.lblGoRegister.Name = "lblGoRegister";
            this.lblGoRegister.Size = new System.Drawing.Size(484, 26);
            this.lblGoRegister.Text = "Chưa có tài khoản? Đăng ký ngay";
            this.lblGoRegister.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlRegister
            //
            this.pnlRegister.Controls.Add(this.lblFullName);
            this.pnlRegister.Controls.Add(this.txtFullName);
            this.pnlRegister.Controls.Add(this.lblPhone);
            this.pnlRegister.Controls.Add(this.txtPhone);
            this.pnlRegister.Controls.Add(this.lblEmail);
            this.pnlRegister.Controls.Add(this.txtEmail);
            this.pnlRegister.Controls.Add(this.lblAddress);
            this.pnlRegister.Controls.Add(this.txtAddress);
            this.pnlRegister.Controls.Add(this.lblRegUsername);
            this.pnlRegister.Controls.Add(this.txtRegUsername);
            this.pnlRegister.Controls.Add(this.lblRegPassword);
            this.pnlRegister.Controls.Add(this.txtRegPassword);
            this.pnlRegister.Controls.Add(this.lblConfirm);
            this.pnlRegister.Controls.Add(this.txtConfirm);
            this.pnlRegister.Controls.Add(this.chkShowRegPassword);
            this.pnlRegister.Controls.Add(this.lblStrength);
            this.pnlRegister.Controls.Add(this.lblRegError);
            this.pnlRegister.Controls.Add(this.btnRegister);
            this.pnlRegister.Controls.Add(this.lblGoLogin);
            this.pnlRegister.Location = new System.Drawing.Point(48, 198);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Size = new System.Drawing.Size(484, 444);
            this.pnlRegister.TabIndex = 8;
            this.pnlRegister.Visible = false;
            //
            // register controls (mỗi hàng cao 62px)
            //
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFullName.Location = new System.Drawing.Point(0, 8);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(300, 20);
            this.lblFullName.Text = "Họ và tên *";
            this.txtFullName.Location = new System.Drawing.Point(0, 30);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "VD: Nguyễn Văn An";
            this.txtFullName.Size = new System.Drawing.Size(484, 29);
            this.txtFullName.TabIndex = 0;
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhone.Location = new System.Drawing.Point(0, 70);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(232, 20);
            this.lblPhone.Text = "Số điện thoại *";
            this.txtPhone.Location = new System.Drawing.Point(0, 92);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderText = "VD: 0912345678";
            this.txtPhone.Size = new System.Drawing.Size(232, 29);
            this.txtPhone.TabIndex = 1;
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblEmail.Location = new System.Drawing.Point(252, 70);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(232, 20);
            this.lblEmail.Text = "Email (không bắt buộc)";
            this.txtEmail.Location = new System.Drawing.Point(252, 92);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "ten@email.com";
            this.txtEmail.Size = new System.Drawing.Size(232, 29);
            this.txtEmail.TabIndex = 2;
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAddress.Location = new System.Drawing.Point(0, 132);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(300, 20);
            this.lblAddress.Text = "Địa chỉ *";
            this.txtAddress.Location = new System.Drawing.Point(0, 154);
            this.txtAddress.MaxLength = 255;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.PlaceholderText = "Số nhà, đường, quận/huyện, tỉnh/thành";
            this.txtAddress.Size = new System.Drawing.Size(484, 29);
            this.txtAddress.TabIndex = 3;
            this.lblRegUsername.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblRegUsername.Location = new System.Drawing.Point(0, 194);
            this.lblRegUsername.Name = "lblRegUsername";
            this.lblRegUsername.Size = new System.Drawing.Size(232, 20);
            this.lblRegUsername.Text = "Tên đăng nhập *";
            this.txtRegUsername.Location = new System.Drawing.Point(0, 216);
            this.txtRegUsername.MaxLength = 50;
            this.txtRegUsername.Name = "txtRegUsername";
            this.txtRegUsername.PlaceholderText = "Chữ, số, dấu . hoặc _";
            this.txtRegUsername.Size = new System.Drawing.Size(232, 29);
            this.txtRegUsername.TabIndex = 4;
            this.lblRegPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblRegPassword.Location = new System.Drawing.Point(252, 194);
            this.lblRegPassword.Name = "lblRegPassword";
            this.lblRegPassword.Size = new System.Drawing.Size(232, 20);
            this.lblRegPassword.Text = "Mật khẩu *";
            this.txtRegPassword.Location = new System.Drawing.Point(252, 216);
            this.txtRegPassword.MaxLength = 100;
            this.txtRegPassword.Name = "txtRegPassword";
            this.txtRegPassword.PlaceholderText = "Từ 8 ký tự, gồm chữ và số";
            this.txtRegPassword.Size = new System.Drawing.Size(232, 29);
            this.txtRegPassword.TabIndex = 5;
            this.txtRegPassword.UseSystemPasswordChar = true;
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblConfirm.Location = new System.Drawing.Point(0, 256);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(232, 20);
            this.lblConfirm.Text = "Nhập lại mật khẩu *";
            this.txtConfirm.Location = new System.Drawing.Point(0, 278);
            this.txtConfirm.MaxLength = 100;
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.PlaceholderText = "Nhập lại mật khẩu";
            this.txtConfirm.Size = new System.Drawing.Size(232, 29);
            this.txtConfirm.TabIndex = 6;
            this.txtConfirm.UseSystemPasswordChar = true;
            this.chkShowRegPassword.AutoSize = true;
            this.chkShowRegPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkShowRegPassword.Location = new System.Drawing.Point(254, 262);
            this.chkShowRegPassword.Name = "chkShowRegPassword";
            this.chkShowRegPassword.TabIndex = 7;
            this.chkShowRegPassword.Text = "Hiện mật khẩu";
            this.chkShowRegPassword.UseVisualStyleBackColor = true;
            this.lblStrength.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblStrength.Location = new System.Drawing.Point(252, 286);
            this.lblStrength.Name = "lblStrength";
            this.lblStrength.Size = new System.Drawing.Size(232, 22);
            this.lblRegError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblRegError.Location = new System.Drawing.Point(0, 316);
            this.lblRegError.Name = "lblRegError";
            this.lblRegError.Size = new System.Drawing.Size(484, 36);
            this.btnRegister.Location = new System.Drawing.Point(0, 356);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(484, 50);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "ĐĂNG KÝ TÀI KHOẢN";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.lblGoLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblGoLogin.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblGoLogin.Location = new System.Drawing.Point(0, 414);
            this.lblGoLogin.Name = "lblGoLogin";
            this.lblGoLogin.Size = new System.Drawing.Size(484, 26);
            this.lblGoLogin.Text = "Đã có tài khoản? Đăng nhập";
            this.lblGoLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDbStatus
            //
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDbStatus.Location = new System.Drawing.Point(48, 650);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Size = new System.Drawing.Size(484, 22);
            this.lblDbStatus.TabIndex = 9;
            this.lblDbStatus.Text = "Đang kiểm tra kết nối cơ sở dữ liệu...";
            //
            // errorProvider
            //
            this.errorProvider.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider.ContainerControl = this;
            //
            // LoginForm
            //
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.brandArt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tốc Hành Express";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.pnlRegister.ResumeLayout(false);
            this.pnlRegister.PerformLayout();
            this.ResumeLayout(false);
        }

        private DeliveryManagement.GUI.Widgets.BrandArtPanel brandArt;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTabLogin;
        private System.Windows.Forms.Label lblTabRegister;
        private System.Windows.Forms.Panel pnlTabLine;
        private System.Windows.Forms.Panel pnlTabIndicator;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblGoRegister;
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblRegUsername;
        private System.Windows.Forms.TextBox txtRegUsername;
        private System.Windows.Forms.Label lblRegPassword;
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.CheckBox chkShowRegPassword;
        private System.Windows.Forms.Label lblStrength;
        private System.Windows.Forms.Label lblRegError;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblGoLogin;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
