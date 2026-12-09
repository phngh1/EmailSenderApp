using EmailSenderApp.EmailSenderApp;
using System.Net.Mail;

namespace EmailSenderApp
{
    public partial class frmLogin : Form
    {
        public string AuthenticatedEmail { get; private set; } = string.Empty;
        public string AuthenticatedAppPassword { get; private set; } = string.Empty;

        public frmLogin()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string appPassword = txtAppPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || !MailAddress.TryCreate(email, out _))
            {
                MessageBox.Show("Invalid email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrEmpty(appPassword))
            {
                MessageBox.Show("Invalid app password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAppPassword.Focus();
                return;
            }

            btnLogin.Enabled = false;

            var (success, errorMessage) = await Authentication.VerifyGmailAsync(email, appPassword);

            if (success)
            {
                AuthenticatedEmail = email;
                AuthenticatedAppPassword = appPassword.Replace(" ", string.Empty);
                this.Hide();

                frmEmailSender mailForm = new frmEmailSender(AuthenticatedEmail, AuthenticatedAppPassword);

                mailForm.Show();
                return;
            }
            btnLogin.Enabled = true;
        }
    }
}
