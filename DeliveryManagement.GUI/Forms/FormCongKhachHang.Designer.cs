#nullable disable
namespace DeliveryManagement.GUI.Forms
{
    partial class CustomerPortalForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlUserBox = new System.Windows.Forms.Panel();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlBrandBox = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlUserBox.SuspendLayout();
            this.pnlBrandBox.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader  (control thêm sau được dock trước: logo bên trái, tài khoản bên phải, menu lấp phần còn lại)
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.flowNav);
            this.pnlHeader.Controls.Add(this.pnlUserBox);
            this.pnlHeader.Controls.Add(this.pnlBrandBox);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1240, 72);
            this.pnlHeader.TabIndex = 1;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlHeader_Paint);
            //
            // pnlBrandBox
            //
            this.pnlBrandBox.Controls.Add(this.lblLogo);
            this.pnlBrandBox.Controls.Add(this.lblBrand);
            this.pnlBrandBox.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrandBox.Name = "pnlBrandBox";
            this.pnlBrandBox.Size = new System.Drawing.Size(290, 72);
            this.pnlBrandBox.TabIndex = 0;
            //
            // lblLogo
            //
            this.lblLogo.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Emoji", 16F);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
            this.lblLogo.Location = new System.Drawing.Point(24, 14);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(44, 44);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "⚡";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBrand
            //
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblBrand.Location = new System.Drawing.Point(78, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(210, 72);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "TỐC HÀNH EXPRESS";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlUserBox
            //
            this.pnlUserBox.Controls.Add(this.lblAvatar);
            this.pnlUserBox.Controls.Add(this.lblUserName);
            this.pnlUserBox.Controls.Add(this.lblUserRole);
            this.pnlUserBox.Controls.Add(this.btnLogout);
            this.pnlUserBox.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlUserBox.Name = "pnlUserBox";
            this.pnlUserBox.Size = new System.Drawing.Size(380, 72);
            this.pnlUserBox.TabIndex = 1;
            //
            // lblAvatar
            //
            this.lblAvatar.BackColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.lblAvatar.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblAvatar.ForeColor = System.Drawing.Color.White;
            this.lblAvatar.Location = new System.Drawing.Point(14, 14);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(44, 44);
            this.lblAvatar.TabIndex = 0;
            this.lblAvatar.Text = "K";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblUserName
            //
            this.lblUserName.AutoEllipsis = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblUserName.Location = new System.Drawing.Point(66, 15);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(180, 22);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Khách hàng";
            //
            // lblUserRole
            //
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblUserRole.Location = new System.Drawing.Point(66, 38);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(180, 20);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "Khách hàng";
            //
            // btnLogout
            //
            this.btnLogout.Location = new System.Drawing.Point(256, 18);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(104, 36);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = true;
            //
            // flowNav
            //
            this.flowNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNav.Name = "flowNav";
            this.flowNav.TabIndex = 2;
            this.flowNav.WrapContents = false;
            //
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24);
            this.pnlContent.TabIndex = 0;
            //
            // CustomerPortalForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1240, 780);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "CustomerPortalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tốc Hành Express";
            this.pnlHeader.ResumeLayout(false);
            this.pnlUserBox.ResumeLayout(false);
            this.pnlBrandBox.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.FlowLayoutPanel flowNav;
        private System.Windows.Forms.Panel pnlUserBox;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlBrandBox;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Panel pnlContent;
    }
}
