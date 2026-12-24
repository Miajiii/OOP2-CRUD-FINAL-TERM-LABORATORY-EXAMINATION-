using System;
using System.Windows.Forms;

namespace InventoryManagement
{
    public partial class SignUpForm : Form
    {
        private readonly AuthService authService;

        public string RegisteredUsername { get; private set; }

        public SignUpForm()
        {
            InitializeComponent();
            authService = new AuthService();
            cmbRole.SelectedIndex = 0;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = !show;
            txtConfirmPassword.UseSystemPasswordChar = !show;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            ValidationResult validation = AuthValidator.ValidateSignUp(
                txtFullName.Text,
                txtUsername.Text,
                txtPassword.Text,
                txtConfirmPassword.Text
            );

            if (!validation.IsValid)
            {
                MessageBox.Show(validation.ErrorMessage, "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string role = cmbRole.SelectedItem != null ? cmbRole.SelectedItem.ToString() : "Staff";
                AuthResult result = authService.Register(txtFullName.Text, txtUsername.Text, txtPassword.Text, role);

                if (result.Success)
                {
                    RegisteredUsername = result.User.Username;
                    MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error during registration: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
