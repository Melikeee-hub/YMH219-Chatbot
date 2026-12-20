namespace YMH219_Chatbot
{
    partial class Form1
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
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnTemizle = new Button();
            SuspendLayout();
            // 
            // rtbSohbet
            // 
            rtbSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.Location = new Point(12, 12);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(660, 390);
            rtbSohbet.TabIndex = 3;
            rtbSohbet.Text = "";
            // 
            // txtMesaj
            // 
            txtMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.Location = new Point(12, 416);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(460, 23);
            txtMesaj.TabIndex = 0;
            // 
            // btnGonder
            // 
            btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGonder.Location = new Point(482, 412);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(90, 32);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnTemizle.Location = new Point(582, 412);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(90, 32);
            btnTemizle.TabIndex = 2;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 456);
            Controls.Add(rtbSohbet);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Controls.Add(btnTemizle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            ResumeLayout(false);
            PerformLayout();
        }

        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnTemizle;
    }
}