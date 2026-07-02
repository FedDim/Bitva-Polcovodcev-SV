namespace BitzaZaOstrov_NoviePravila
{
    partial class FormODohode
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
            this.richTextOblasti = new System.Windows.Forms.RichTextBox();
            this.richTextIZ = new System.Windows.Forms.RichTextBox();
            this.richTextVOD = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // richTextOblasti
            // 
            this.richTextOblasti.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextOblasti.Location = new System.Drawing.Point(0, 0);
            this.richTextOblasti.Name = "richTextOblasti";
            this.richTextOblasti.ReadOnly = true;
            this.richTextOblasti.Size = new System.Drawing.Size(138, 204);
            this.richTextOblasti.TabIndex = 0;
            this.richTextOblasti.Text = "Области";
            // 
            // richTextIZ
            // 
            this.richTextIZ.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextIZ.Location = new System.Drawing.Point(124, 0);
            this.richTextIZ.Name = "richTextIZ";
            this.richTextIZ.ReadOnly = true;
            this.richTextIZ.Size = new System.Drawing.Size(138, 204);
            this.richTextIZ.TabIndex = 1;
            this.richTextIZ.Text = "Провинцій изъ";
            // 
            // richTextVOD
            // 
            this.richTextVOD.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextVOD.Location = new System.Drawing.Point(258, 0);
            this.richTextVOD.Name = "richTextVOD";
            this.richTextVOD.ReadOnly = true;
            this.richTextVOD.Size = new System.Drawing.Size(138, 204);
            this.richTextVOD.TabIndex = 2;
            this.richTextVOD.Text = "Въ ОД";
            // 
            // FormODohode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(398, 204);
            this.Controls.Add(this.richTextVOD);
            this.Controls.Add(this.richTextIZ);
            this.Controls.Add(this.richTextOblasti);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormODohode";
            this.Text = "FormODohode";
            this.Load += new System.EventHandler(this.FormODohode_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextOblasti;
        private System.Windows.Forms.RichTextBox richTextIZ;
        private System.Windows.Forms.RichTextBox richTextVOD;
    }
}