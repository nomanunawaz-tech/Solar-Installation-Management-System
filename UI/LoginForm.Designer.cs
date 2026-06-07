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
            components = new System.ComponentModel.Container();
            
            // Main panel with gradient effect
            _pnlMainContainer = new Panel();
            _pnlFormContainer = new Panel();
            
            // Title and subtitle
            _lblTitle = new Label();
            _lblSubtitle = new Label();
            
            // Username
            _lblUsername = new Label();
            _txtUsername = new TextBox();
            
            // Password
            _lblPassword = new Label();
            _txtPassword = new TextBox();
            
            // Remember me checkbox
            _chkRememberMe = new CheckBox();
            
            // Buttons
            _btnLogin = new Button();
            _btnClear = new Button();
            _lnkForgotPassword = new LinkLabel();
            
            // Status label
            _lblStatus = new Label();

            // Suspend layout
            ((System.ComponentModel.ISupportInitialize)_pnlMainContainer).BeginInit();
            SuspendLayout();

            // Main container setup
            _pnlMainContainer.Dock = DockStyle.Fill;
            _pnlMainContainer.BackColor = Color.FromArgb(240, 244, 248);
            _pnlMainContainer.Location = new Point(0, 0);
            _pnlMainContainer.Name = "_pnlMainContainer";
            _pnlMainContainer.Size = new Size(900, 600);
            Controls.Add(_pnlMainContainer);

            // Form container - centered white box
            _pnlFormContainer.BackColor = Color.White;
            _pnlFormContainer.BorderStyle = BorderStyle.None;
            _pnlFormContainer.Location = new Point(300, 100);
            _pnlFormContainer.Name = "_pnlFormContainer";
            _pnlFormContainer.Size = new Size(300, 400);
            _pnlFormContainer.Padding = new Padding(30);
            _pnlMainContainer.Controls.Add(_pnlFormContainer);

            // Title
            _lblTitle.AutoSize = false;
            _lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(33, 150, 243);
            _lblTitle.Location = new Point(30, 30);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(240, 40);
            _lblTitle.Text = "Welcome";
            _lblTitle.TextAlign = ContentAlignment.TopCenter;
            _pnlFormContainer.Controls.Add(_lblTitle);

            // Subtitle
            _lblSubtitle.AutoSize = false;
            _lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            _lblSubtitle.ForeColor = Color.FromArgb(117, 117, 117);
            _lblSubtitle.Location = new Point(30, 70);
            _lblSubtitle.Name = "_lblSubtitle";
            _lblSubtitle.Size = new Size(240, 20);
            _lblSubtitle.Text = "Sign in to your account";
            _lblSubtitle.TextAlign = ContentAlignment.TopCenter;
            _pnlFormContainer.Controls.Add(_lblSubtitle);

            // Username label
            _lblUsername.AutoSize = true;
            _lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            _lblUsername.ForeColor = Color.FromArgb(66, 66, 66);
            _lblUsername.Location = new Point(30, 100);
            _lblUsername.Name = "_lblUsername";
            _lblUsername.Size = new Size(67, 15);
            _lblUsername.Text = "Username";
            _pnlFormContainer.Controls.Add(_lblUsername);

            // Username textbox
            _txtUsername.BackColor = Color.FromArgb(245, 245, 245);
            _txtUsername.BorderStyle = BorderStyle.FixedSingle;
            _txtUsername.Font = new Font("Segoe UI", 10F);
            _txtUsername.ForeColor = Color.FromArgb(33, 33, 33);
            _txtUsername.Location = new Point(30, 118);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.Size = new Size(240, 28);
            _txtUsername.Padding = new Padding(8);
            _txtUsername.PlaceholderText = "Enter your username";
            _pnlFormContainer.Controls.Add(_txtUsername);

            // Password label
            _lblPassword.AutoSize = true;
            _lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            _lblPassword.ForeColor = Color.FromArgb(66, 66, 66);
            _lblPassword.Location = new Point(30, 155);
            _lblPassword.Name = "_lblPassword";
            _lblPassword.Size = new Size(61, 15);
            _lblPassword.Text = "Password";
            _pnlFormContainer.Controls.Add(_lblPassword);

            // Password textbox
            _txtPassword.BackColor = Color.FromArgb(245, 245, 245);
            _txtPassword.BorderStyle = BorderStyle.FixedSingle;
            _txtPassword.Font = new Font("Segoe UI", 10F);
            _txtPassword.ForeColor = Color.FromArgb(33, 33, 33);
            _txtPassword.Location = new Point(30, 173);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.Size = new Size(240, 28);
            _txtPassword.UseSystemPasswordChar = true;
            _txtPassword.PlaceholderText = "Enter your password";
            _pnlFormContainer.Controls.Add(_txtPassword);

            // Remember me checkbox
            _chkRememberMe.AutoSize = true;
            _chkRememberMe.Font = new Font("Segoe UI", 9F);
            _chkRememberMe.ForeColor = Color.FromArgb(66, 66, 66);
            _chkRememberMe.Location = new Point(30, 210);
            _chkRememberMe.Name = "_chkRememberMe";
            _chkRememberMe.Size = new Size(101, 19);
            _chkRememberMe.TabIndex = 0;
            _chkRememberMe.Text = "Remember me";
            _chkRememberMe.UseVisualStyleBackColor = true;
            _pnlFormContainer.Controls.Add(_chkRememberMe);

            // Forgot password link
            _lnkForgotPassword.AutoSize = true;
            _lnkForgotPassword.Font = new Font("Segoe UI", 9F);
            _lnkForgotPassword.Location = new Point(165, 210);
            _lnkForgotPassword.Name = "_lnkForgotPassword";
            _lnkForgotPassword.Size = new Size(105, 15);
            _lnkForgotPassword.TabIndex = 1;
            _lnkForgotPassword.TabStop = true;
            _lnkForgotPassword.Text = "Forgot password?";
            _lnkForgotPassword.LinkColor = Color.FromArgb(33, 150, 243);
            _lnkForgotPassword.VisitedLinkColor = Color.FromArgb(33, 150, 243);
            _lnkForgotPassword.LinkClicked += LnkForgotPassword_LinkClicked;
            _pnlFormContainer.Controls.Add(_lnkForgotPassword);

            // Login button
            _btnLogin.BackColor = Color.FromArgb(33, 150, 243);
            _btnLogin.FlatStyle = FlatStyle.Flat;
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnLogin.ForeColor = Color.White;
            _btnLogin.Location = new Point(30, 245);
            _btnLogin.Name = "_btnLogin";
            _btnLogin.Size = new Size(240, 38);
            _btnLogin.TabIndex = 2;
            _btnLogin.Text = "Sign In";
            _btnLogin.UseVisualStyleBackColor = false;
            _btnLogin.Click += BtnLogin_Click;
            _pnlFormContainer.Controls.Add(_btnLogin);

            // Clear button
            _btnClear.BackColor = Color.FromArgb(245, 245, 245);
            _btnClear.FlatStyle = FlatStyle.Flat;
            _btnClear.FlatAppearance.BorderSize = 1;
            _btnClear.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            _btnClear.Font = new Font("Segoe UI", 10F);
            _btnClear.ForeColor = Color.FromArgb(66, 66, 66);
            _btnClear.Location = new Point(30, 290);
            _btnClear.Name = "_btnClear";
            _btnClear.Size = new Size(240, 38);
            _btnClear.TabIndex = 3;
            _btnClear.Text = "Clear";
            _btnClear.UseVisualStyleBackColor = false;
            _btnClear.Click += BtnClear_Click;
            _pnlFormContainer.Controls.Add(_btnClear);

            // Status label
            _lblStatus.AutoSize = false;
            _lblStatus.Font = new Font("Segoe UI", 9F);
            _lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
            _lblStatus.Location = new Point(30, 335);
            _lblStatus.Name = "_lblStatus";
            _lblStatus.Size = new Size(240, 50);
            _lblStatus.Text = "";
            _lblStatus.TextAlign = ContentAlignment.TopCenter;
            _pnlFormContainer.Controls.Add(_lblStatus);

            // Form properties
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 600);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Final Project - Login";
            Icon = null;
            
            ((System.ComponentModel.ISupportInitialize)_pnlMainContainer).EndInit();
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
