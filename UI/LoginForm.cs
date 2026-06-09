using FinalProject_G29.BL;

namespace FinalProject_G29.UI
{
    public partial class LoginForm : Form
    {
        private readonly UserBL _userBl = new();

        public LoginForm()
        {
            InitializeComponent();
            MinimumSize = new Size(900, 600);
            _pnlFormContainer.BackColor = Color.White;
            _pnlFormContainer.Margin = new Padding(10);
            _txtUsername.Focus();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Username is required.");
                _txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Password is required.");
                _txtPassword.Focus();
                return;
            }

            var user = _userBl.Login(username, password);
            if (user == null)
            {
                ShowError("Invalid username or password.");
                _txtPassword.Clear();
                _txtPassword.Focus();
                return;
            }

            AppSession.CurrentUser = user;
            _lblStatus.ForeColor = Color.FromArgb(76, 175, 80);
            _lblStatus.Text = "Login successful!";
            Dashboard dashboard = new();
            dashboard.Show();
            Hide();
        }

        private void ShowError(string message)
        {
            _lblStatus.ForeColor = Color.FromArgb(244, 67, 54);
            _lblStatus.Text = message;
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            _txtUsername.Clear();
            _txtPassword.Clear();
            _chkRememberMe.Checked = false;
            _lblStatus.Text = "";
            _txtUsername.Focus();
        }

        private void LnkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Use admin / password123 or admin@solarenergy.pk with your DB password.",
                "Login Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _txtPassword.KeyDown += (_, ev) =>
            {
                if (ev.KeyCode == Keys.Return)
                {
                    BtnLogin_Click(null, EventArgs.Empty);
                    ev.Handled = true;
                }
            };
            _txtUsername.KeyDown += (_, ev) =>
            {
                if (ev.KeyCode == Keys.Return)
                {
                    _txtPassword.Focus();
                    ev.Handled = true;
                }
            };
        }

        private void _pnlMainContainer_Paint(object sender, PaintEventArgs e) { }
    }
}
