using System;
using System.Windows.Forms;

namespace InventoryManagement
{
    public partial class LoginForm : Form
    {
        private readonly AuthService authService;

        public User AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            authService = new AuthService();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            ValidationResult validation = AuthValidator.ValidateSignIn(txtUsername.Text, txtPassword.Text);
            if (!validation.IsValid)
            {
                MessageBox.Show(validation.ErrorMessage, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AuthResult result = authService.Login(txtUsername.Text, txtPassword.Text);
                if (result.Success)
                {
                    AuthenticatedUser = result.User;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result.Message, "Sign In Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error during sign in: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGoToSignUp_Click(object sender, EventArgs e)
        {
            using (SignUpForm signUpForm = new SignUpForm())
            {
                this.Hide();
                DialogResult result = signUpForm.ShowDialog();
                this.Show();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(signUpForm.RegisteredUsername))
                {
                    txtUsername.Text = signUpForm.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
