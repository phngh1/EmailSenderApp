namespace EmailSenderApp
{
    partial class frmEmailSender
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmailSender));
            btnSend = new Button();
            txtSenderEmail = new TextBox();
            txtSubject = new TextBox();
            txtTo = new TextBox();
            lbFrom = new Label();
            lbTo = new Label();
            lbSubject = new Label();
            rtbContent = new RichTextBox();
            btnAttachFiles = new Button();
            btnLogout = new Button();
            lbItemsCount = new Label();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 394);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(130, 44);
            btnSend.TabIndex = 0;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // txtSenderEmail
            // 
            txtSenderEmail.Location = new Point(110, 13);
            txtSenderEmail.Name = "txtSenderEmail";
            txtSenderEmail.ReadOnly = true;
            txtSenderEmail.Size = new Size(634, 27);
            txtSenderEmail.TabIndex = 1;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(110, 120);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(634, 27);
            txtSubject.TabIndex = 3;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(110, 66);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(634, 27);
            txtTo.TabIndex = 4;
            // 
            // lbFrom
            // 
            lbFrom.AutoSize = true;
            lbFrom.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbFrom.Location = new Point(10, 9);
            lbFrom.Name = "lbFrom";
            lbFrom.Size = new Size(65, 28);
            lbFrom.TabIndex = 5;
            lbFrom.Text = "From:";
            // 
            // lbTo
            // 
            lbTo.AutoSize = true;
            lbTo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbTo.Location = new Point(10, 62);
            lbTo.Name = "lbTo";
            lbTo.Size = new Size(39, 28);
            lbTo.TabIndex = 6;
            lbTo.Text = "To:";
            // 
            // lbSubject
            // 
            lbSubject.AutoSize = true;
            lbSubject.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbSubject.Location = new Point(10, 119);
            lbSubject.Name = "lbSubject";
            lbSubject.Size = new Size(87, 28);
            lbSubject.TabIndex = 7;
            lbSubject.Text = "Subject:";
            // 
            // rtbContent
            // 
            rtbContent.Location = new Point(110, 174);
            rtbContent.Name = "rtbContent";
            rtbContent.Size = new Size(634, 214);
            rtbContent.TabIndex = 8;
            rtbContent.Text = "";
            // 
            // btnAttachFiles
            // 
            btnAttachFiles.BackColor = Color.Transparent;
            btnAttachFiles.Cursor = Cursors.Hand;
            btnAttachFiles.FlatAppearance.BorderSize = 0;
            btnAttachFiles.FlatStyle = FlatStyle.Flat;
            btnAttachFiles.Image = (Image)resources.GetObject("btnAttachFiles.Image");
            btnAttachFiles.Location = new Point(148, 400);
            btnAttachFiles.Name = "btnAttachFiles";
            btnAttachFiles.Size = new Size(34, 38);
            btnAttachFiles.TabIndex = 9;
            btnAttachFiles.UseVisualStyleBackColor = false;
            btnAttachFiles.Click += btnAttachFiles_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(655, 400);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(118, 42);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // lbItemsCount
            // 
            lbItemsCount.AutoSize = true;
            lbItemsCount.Location = new Point(188, 409);
            lbItemsCount.Name = "lbItemsCount";
            lbItemsCount.Size = new Size(97, 20);
            lbItemsCount.TabIndex = 11;
            lbItemsCount.Text = "lbItemsCount";
            // 
            // frmEmailSender
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbItemsCount);
            Controls.Add(btnLogout);
            Controls.Add(btnAttachFiles);
            Controls.Add(rtbContent);
            Controls.Add(lbSubject);
            Controls.Add(lbTo);
            Controls.Add(lbFrom);
            Controls.Add(txtTo);
            Controls.Add(txtSubject);
            Controls.Add(txtSenderEmail);
            Controls.Add(btnSend);
            Name = "frmEmailSender";
            Text = "Email sender app";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private TextBox txtSenderEmail;
        private TextBox txtSubject;
        private TextBox txtTo;
        private Label lbFrom;
        private Label lbTo;
        private Label lbSubject;
        private RichTextBox rtbContent;
        private Button btnAttachFiles;
        private Button btnLogout;
        private Label lbItemsCount;
    }
}
