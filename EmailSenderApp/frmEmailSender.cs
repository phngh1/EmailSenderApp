using MailKit;
using MailKit.Security;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace EmailSenderApp
{
    public partial class frmEmailSender : Form
    {
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;

        private readonly string _senderEmail;
        private readonly string _appPassword;
        private readonly List<string> _attachmentPath = new List<string>();

        public frmEmailSender(string senderEmail = "", string appPassword = "")
        {
            InitializeComponent();
            _senderEmail = senderEmail;
            _appPassword = appPassword;

            txtSenderEmail.Text = _senderEmail;
            UpdateAttachmentCount();

            btnSend.Click += btnSend_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void UpdateAttachmentCount()
        {
            lbItemsCount.Text = $"{_attachmentPath.Count} files.";
        }

        private void btnAttachFiles_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog()
            {
                Title = "Choose files",
                Multiselect = true
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                foreach (string filepath in ofd.FileNames)
                {
                    if (!_attachmentPath.Contains(filepath))
                    {
                        _attachmentPath.Add(filepath);
                    }
                }
                UpdateAttachmentCount();
            }
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_senderEmail) || string.IsNullOrWhiteSpace(_appPassword))
            {
                MessageBox.Show("Mail and app password missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string receiver = txtTo.Text.Trim();
            if (string.IsNullOrEmpty(receiver))
            {
                MessageBox.Show("Invalid receiver email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTo.Focus();
                return;
            }

            btnSend.Enabled = false;
            btnLogout.Enabled = false;

            try
            {
                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(_senderEmail.Trim()));
                message.To.Add(MailboxAddress.Parse(receiver));
                message.Subject = txtSubject.Text.Trim();

                var builder = new BodyBuilder
                {
                    TextBody = rtbContent.Text
                };

                foreach (string filepath in _attachmentPath)
                {
                    if (!File.Exists(filepath))
                    {
                        MessageBox.Show($"File not found:\n{filepath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    await builder.Attachments.AddAsync(filepath);
                }

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_senderEmail.Trim(), _appPassword.Replace(" ", string.Empty));
                await client.SendAsync(new SendRequest(message));
                await client.DisconnectAsync(true);

                MessageBox.Show("Sent.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtTo.Clear();
                txtSubject.Clear();
                rtbContent.Clear();
                _attachmentPath.Clear();
                UpdateAttachmentCount();
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("Authentication error.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to send: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnLogout.Enabled = true;
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            this.Hide();
            using (var loginForm = new frmLogin()) {
                loginForm.ShowDialog();
            }
            this.Close();
        }
    }
}
