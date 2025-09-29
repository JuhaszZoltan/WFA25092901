namespace WFA25092901
{
    partial class FrmOsztok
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
            lblUI001 = new Label();
            txtSzam = new TextBox();
            lsbxOsztok = new ListBox();
            btnOsztok = new Button();
            SuspendLayout();
            // 
            // lblUI001
            // 
            lblUI001.AutoSize = true;
            lblUI001.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblUI001.Location = new Point(12, 40);
            lblUI001.Name = "lblUI001";
            lblUI001.Size = new Size(55, 21);
            lblUI001.TabIndex = 0;
            lblUI001.Text = "Szám:";
            // 
            // txtSzam
            // 
            txtSzam.Location = new Point(87, 37);
            txtSzam.Name = "txtSzam";
            txtSzam.Size = new Size(85, 29);
            txtSzam.TabIndex = 1;
            txtSzam.TextAlign = HorizontalAlignment.Right;
            // 
            // lsbxOsztok
            // 
            lsbxOsztok.FormattingEnabled = true;
            lsbxOsztok.Location = new Point(12, 151);
            lsbxOsztok.Name = "lsbxOsztok";
            lsbxOsztok.Size = new Size(160, 298);
            lsbxOsztok.TabIndex = 0;
            lsbxOsztok.TabStop = false;
            // 
            // btnOsztok
            // 
            btnOsztok.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOsztok.Location = new Point(12, 91);
            btnOsztok.Name = "btnOsztok";
            btnOsztok.Size = new Size(160, 37);
            btnOsztok.TabIndex = 2;
            btnOsztok.Text = "Osztók";
            btnOsztok.UseVisualStyleBackColor = true;
            // 
            // FrmOsztok
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(184, 461);
            Controls.Add(btnOsztok);
            Controls.Add(lsbxOsztok);
            Controls.Add(txtSzam);
            Controls.Add(lblUI001);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmOsztok";
            Text = "Osztók";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUI001;
        private TextBox txtSzam;
        private ListBox lsbxOsztok;
        private Button btnOsztok;
    }
}
