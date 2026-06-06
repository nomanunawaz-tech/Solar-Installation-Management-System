namespace FinalProject_G29.UI
{
    /// <summary>
    /// Modern login form with clean UI and user authentication flow.
    /// </summary>
    public partial class LoginForm : Form
    {
        private const string DemoUsername = "admin";
        private const string DemoPassword = "password123";

        public LoginForm()
        {
            InitializeComponent();
            ApplyStyleEnhancements();
        }

        /// <summary>
        /// Applies additional visual enhancements to the form.
        /// </summary>
        private void ApplyStyleEnhancements()
        {
            // Set minimum size
            MinimumSize = new Size(900, 600);

            // Add shadow effect to form container
            _pnlFormContainer.BackColor = Color.White;
            _pnlFormContainer.Margin = new Padding(10);

            // Focus on username field by default
            _txtUsername.Focus();
        }

        /// <summary>
        /// Handles the login button click event.
        /// Validates credentials and opens the main dashboard on success.
        /// </summary>
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (ValidateCredentials())
            {
                _lblStatus.ForeColor = Color.FromArgb(76, 175, 80); // Green
                _lblStatus.Text = "Login successful!";

                // Simulate brief delay for visual feedback
                Task.Run(async () =>
                {
                    await Task.Delay(500);
                    Invoke(() =>
                    {
                        OpenMainDashboard();
                    });
                });
            }
        }

        /// <summary>
        /// Validates the entered credentials.
        /// </summary>
        private bool ValidateCredentials()
        {
            // Trim input
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text.Trim();

            // Check if fields are empty
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Username is required.");
                _txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Password is required.");
                _txtPassword.Focus();
                return false;
            }

            // Validate credentials (demo credentials)
            if (username != DemoUsername || password != DemoPassword)
            {
                ShowError("Invalid username or password.");
                _txtPassword.Clear();
                _txtPassword.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Displays an error message to the user.
        /// </summary>
        private void ShowError(string message)
        {
            _lblStatus.ForeColor = Color.FromArgb(244, 67, 54); // Red
            _lblStatus.Text = message;
        }

        /// <summary>
        /// Opens the main dashboard and closes the login form.
        /// </summary>
        private void OpenMainDashboard()
        {
            Dashboard dashboard = new();
            dashboard.Show();
            Hide();
        }

        /// <summary>
        /// Clears all input fields.
        /// </summary>
        private void BtnClear_Click(object? sender, EventArgs e)
        {
            _txtUsername.Clear();
            _txtPassword.Clear();
            _chkRememberMe.Checked = false;
            _lblStatus.Text = "";
            _txtUsername.Focus();
        }

        /// <summary>
        /// Handles the forgot password link click.
        /// </summary>
        private void LnkForgotPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "For demonstration purposes, use:\nUsername: admin\nPassword: password123",
                "Demo Credentials",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        /// <summary>
        /// Enables login on Enter key press in password field.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            _txtPassword.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Return)
                {
                    BtnLogin_Click(null, EventArgs.Empty);
                    e.Handled = true;
                }
            };

            _txtUsername.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Return)
                {
                    _txtPassword.Focus();
                    e.Handled = true;
                }
            };
        }

        private void _pnlMainContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
