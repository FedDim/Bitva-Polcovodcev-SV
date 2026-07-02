namespace BitvaZaElladu_Proda
{
    partial class FormPodskazka
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.richTextTip = new System.Windows.Forms.RichTextBox();
            this.richTextCena = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // richTextTip
            // 
            this.richTextTip.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextTip.Location = new System.Drawing.Point(0, 0);
            this.richTextTip.Name = "richTextTip";
            this.richTextTip.Size = new System.Drawing.Size(86, 160);
            this.richTextTip.TabIndex = 0;
            this.richTextTip.Text = "";
            // 
            // richTextCena
            // 
            this.richTextCena.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextCena.Location = new System.Drawing.Point(81, 0);
            this.richTextCena.Name = "richTextCena";
            this.richTextCena.Size = new System.Drawing.Size(202, 160);
            this.richTextCena.TabIndex = 1;
            this.richTextCena.Text = "";
            // 
            // FormPodskazka
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.richTextCena);
            this.Controls.Add(this.richTextTip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPodskazka";
            this.Text = "Подсказка";
            this.Load += new System.EventHandler(this.FormPodskazka_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextTip;
        private System.Windows.Forms.RichTextBox richTextCena;
    }
}