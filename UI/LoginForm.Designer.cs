namespace FinalProject_G29.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            _pnlMainContainer = new Panel();
            _pnlFormContainer = new Panel();
            _lblTitle = new Label();
            _lblSubtitle = new Label();
            _lblUsername = new Label();
            _txtUsername = new TextBox();
            _lblPassword = new Label();
            _txtPassword = new TextBox();
            _chkRememberMe = new CheckBox();
            _lnkForgotPassword = new LinkLabel();
            _btnLogin = new Button();
            _btnClear = new Button();
            _lblStatus = new Label();
            _pnlMainContainer.SuspendLayout();
            _pnlFormContainer.SuspendLayout();
            SuspendLayout();
            // 
            // _pnlMainContainer
            // 
            _pnlMainContainer.BackColor = Color.FromArgb(240, 244, 248);
            _pnlMainContainer.Controls.Add(_pnlFormContainer);
            _pnlMainContainer.Dock = DockStyle.Fill;
            _pnlMainContainer.Location = new Point(0, 0);
            _pnlMainContainer.Margin = new Padding(4, 4, 4, 4);
            _pnlMainContainer.Name = "_pnlMainContainer";
            _pnlMainContainer.Size = new Size(1350, 900);
            _pnlMainContainer.TabIndex = 0;
            _pnlMainContainer.Paint += _pnlMainContainer_Paint;
            // 
            // _pnlFormContainer
            // 
            _pnlFormContainer.BackColor = Color.White;
            _pnlFormContainer.Controls.Add(_lblTitle);
            _pnlFormContainer.Controls.Add(_lblSubtitle);
            _pnlFormContainer.Controls.Add(_lblUsername);
            _pnlFormContainer.Controls.Add(_txtUsername);
            _pnlFormContainer.Controls.Add(_lblPassword);
            _pnlFormContainer.Controls.Add(_txtPassword);
            _pnlFormContainer.Controls.Add(_chkRememberMe);
            _pnlFormContainer.Controls.Add(_lnkForgotPassword);
            _pnlFormContainer.Controls.Add(_btnLogin);
            _pnlFormContainer.Controls.Add(_btnClear);
            _pnlFormContainer.Controls.Add(_lblStatus);
            _pnlFormContainer.Location = new Point(450, 150);
            _pnlFormContainer.Margin = new Padding(4, 4, 4, 4);
            _pnlFormContainer.Name = "_pnlFormContainer";
            _pnlFormContainer.Padding = new Padding(45, 45, 45, 45);
            _pnlFormContainer.Size = new Size(450, 600);
            _pnlFormContainer.TabIndex = 0;
            // 
            // _lblTitle
            // 
            _lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(33, 150, 243);
            _lblTitle.Location = new Point(45, 45);
            _lblTitle.Margin = new Padding(4, 0, 4, 0);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(360, 60);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "Welcome";
            _lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // _lblSubtitle
            // 
            _lblSubtitle.Font = new Font("Segoe UI", 10F);
            _lblSubtitle.ForeColor = Color.FromArgb(117, 117, 117);
            _lblSubtitle.Location = new Point(45, 105);
            _lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            _lblSubtitle.Name = "_lblSubtitle";
            _lblSubtitle.Size = new Size(360, 30);
            _lblSubtitle.TabIndex = 1;
            _lblSubtitle.Text = "Sign in to your account";
            _lblSubtitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // _lblUsername
            // 
            _lblUsername.AutoSize = true;
            _lblUsername.Font = new Font("Segoe UI", 9F);
            _lblUsername.ForeColor = Color.FromArgb(66, 66, 66);
            _lblUsername.Location = new Point(45, 150);
            _lblUsername.Margin = new Padding(4, 0, 4, 0);
            _lblUsername.Name = "_lblUsername";
            _lblUsername.Size = new Size(91, 25);
            _lblUsername.TabIndex = 2;
            _lblUsername.Text = "Username";
            // 
            // _txtUsername
            // 
            _txtUsername.BackColor = Color.FromArgb(245, 245, 245);
            _txtUsername.BorderStyle = BorderStyle.FixedSingle;
            _txtUsername.Font = new Font("Segoe UI", 10F);
            _txtUsername.ForeColor = Color.FromArgb(33, 33, 33);
            _txtUsername.Location = new Point(45, 177);
            _txtUsername.Margin = new Padding(4, 4, 4, 4);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.PlaceholderText = "Enter your username";
            _txtUsername.Size = new Size(359, 34);
            _txtUsername.TabIndex = 3;
            // 
            // _lblPassword
            // 
            _lblPassword.AutoSize = true;
            _lblPassword.Font = new Font("Segoe UI", 9F);
            _lblPassword.ForeColor = Color.FromArgb(66, 66, 66);
            _lblPassword.Location = new Point(45, 232);
            _lblPassword.Margin = new Padding(4, 0, 4, 0);
            _lblPassword.Name = "_lblPassword";
            _lblPassword.Size = new Size(87, 25);
            _lblPassword.TabIndex = 4;
            _lblPassword.Text = "Password";
            // 
            // _txtPassword
            // 
            _txtPassword.BackColor = Color.FromArgb(245, 245, 245);
            _txtPassword.BorderStyle = BorderStyle.FixedSingle;
            _txtPassword.Font = new Font("Segoe UI", 10F);
            _txtPassword.ForeColor = Color.FromArgb(33, 33, 33);
            _txtPassword.Location = new Point(45, 260);
            _txtPassword.Margin = new Padding(4, 4, 4, 4);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.PlaceholderText = "Enter your password";
            _txtPassword.Size = new Size(359, 34);
            _txtPassword.TabIndex = 5;
            _txtPassword.UseSystemPasswordChar = true;
            // 
            // _chkRememberMe
            // 
            _chkRememberMe.AutoSize = true;
            _chkRememberMe.Font = new Font("Segoe UI", 9F);
            _chkRememberMe.ForeColor = Color.FromArgb(66, 66, 66);
            _chkRememberMe.Location = new Point(45, 315);
            _chkRememberMe.Margin = new Padding(4, 4, 4, 4);
            _chkRememberMe.Name = "_chkRememberMe";
            _chkRememberMe.Size = new Size(154, 29);
            _chkRememberMe.TabIndex = 0;
            _chkRememberMe.Text = "Remember me";
            _chkRememberMe.UseVisualStyleBackColor = true;
            // 
            // _lnkForgotPassword
            // 
            _lnkForgotPassword.AutoSize = true;
            _lnkForgotPassword.Font = new Font("Segoe UI", 9F);
            _lnkForgotPassword.LinkColor = Color.FromArgb(33, 150, 243);
            _lnkForgotPassword.Location = new Point(248, 315);
            _lnkForgotPassword.Margin = new Padding(4, 0, 4, 0);
            _lnkForgotPassword.Name = "_lnkForgotPassword";
            _lnkForgotPassword.Size = new Size(156, 25);
            _lnkForgotPassword.TabIndex = 1;
            _lnkForgotPassword.TabStop = true;
            _lnkForgotPassword.Text = "Forgot password?";
            _lnkForgotPassword.VisitedLinkColor = Color.FromArgb(33, 150, 243);
            _lnkForgotPassword.LinkClicked += LnkForgotPassword_LinkClicked;
            // 
            // _btnLogin
            // 
            _btnLogin.BackColor = Color.FromArgb(33, 150, 243);
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.FlatStyle = FlatStyle.Flat;
            _btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnLogin.ForeColor = Color.White;
            _btnLogin.Location = new Point(45, 368);
            _btnLogin.Margin = new Padding(4, 4, 4, 4);
            _btnLogin.Name = "_btnLogin";
            _btnLogin.Size = new Size(360, 57);
            _btnLogin.TabIndex = 2;
            _btnLogin.Text = "Sign In";
            _btnLogin.UseVisualStyleBackColor = false;
            _btnLogin.Click += BtnLogin_Click;
            // 
            // _btnClear
            // 
            _btnClear.BackColor = Color.FromArgb(245, 245, 245);
            _btnClear.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            _btnClear.FlatStyle = FlatStyle.Flat;
            _btnClear.Font = new Font("Segoe UI", 10F);
            _btnClear.ForeColor = Color.FromArgb(66, 66, 66);
            _btnClear.Location = new Point(45, 435);
            _btnClear.Margin = new Padding(4, 4, 4, 4);
            _btnClear.Name = "_btnClear";
            _btnClear.Size = new Size(360, 57);
            _btnClear.TabIndex = 3;
            _btnClear.Text = "Clear";
            _btnClear.UseVisualStyleBackColor = false;
            _btnClear.Click += BtnClear_Click;
            // 
            // _lblStatus
            // 
            _lblStatus.Font = new Font("Segoe UI", 9F);
            _lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
            _lblStatus.Location = new Point(45, 502);
            _lblStatus.Margin = new Padding(4, 0, 4, 0);
            _lblStatus.Name = "_lblStatus";
            _lblStatus.Size = new Size(360, 75);
            _lblStatus.TabIndex = 6;
            _lblStatus.TextAlign = ContentAlignment.TopCenter;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1350, 900);
            Controls.Add(_pnlMainContainer);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Final Project - Login";
            _pnlMainContainer.ResumeLayout(false);
            _pnlFormContainer.ResumeLayout(false);
            _pnlFormContainer.PerformLayout();
            ResumeLayout(false);
        }

        private Panel _pnlMainContainer;
        private Panel _pnlFormContainer;
        private Label _lblTitle;
        private Label _lblSubtitle;
        private Label _lblUsername;
        private TextBox _txtUsername;
        private Label _lblPassword;
        private TextBox _txtPassword;
        private CheckBox _chkRememberMe;
        private Button _btnLogin;
        private Button _btnClear;
        private LinkLabel _lnkForgotPassword;
        private Label _lblStatus;
    }
}
