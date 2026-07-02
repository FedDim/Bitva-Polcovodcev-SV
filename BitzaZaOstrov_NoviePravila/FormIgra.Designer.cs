namespace BitzaZaOstrov_NoviePravila
{
    partial class FormIgra
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormIgra));
            this.buttonODohode = new System.Windows.Forms.Button();
            this.buttonBrosok = new System.Windows.Forms.Button();
            this.buttonNoviHod = new System.Windows.Forms.Button();
            this.labelOD = new System.Windows.Forms.Label();
            this.pictureBrosok = new System.Windows.Forms.PictureBox();
            this.pictureFlag = new System.Windows.Forms.PictureBox();
            this.pictureIgra = new System.Windows.Forms.PictureBox();
            this.labelIgrok = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBrosok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureFlag)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureIgra)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonODohode
            // 
            this.buttonODohode.Location = new System.Drawing.Point(513, 271);
            this.buttonODohode.Name = "buttonODohode";
            this.buttonODohode.Size = new System.Drawing.Size(108, 23);
            this.buttonODohode.TabIndex = 13;
            this.buttonODohode.Text = "О Доходѣ ";
            this.buttonODohode.UseVisualStyleBackColor = true;
            this.buttonODohode.Click += new System.EventHandler(this.buttonODohode_Click);
            // 
            // buttonBrosok
            // 
            this.buttonBrosok.Location = new System.Drawing.Point(513, 219);
            this.buttonBrosok.Name = "buttonBrosok";
            this.buttonBrosok.Size = new System.Drawing.Size(108, 23);
            this.buttonBrosok.TabIndex = 12;
            this.buttonBrosok.Text = "Бросокъ Кубика";
            this.buttonBrosok.UseVisualStyleBackColor = true;
            this.buttonBrosok.Click += new System.EventHandler(this.buttonBrosok_Click);
            // 
            // buttonNoviHod
            // 
            this.buttonNoviHod.Location = new System.Drawing.Point(500, 302);
            this.buttonNoviHod.Name = "buttonNoviHod";
            this.buttonNoviHod.Size = new System.Drawing.Size(132, 72);
            this.buttonNoviHod.TabIndex = 11;
            this.buttonNoviHod.Text = "Следующій Ходъ";
            this.buttonNoviHod.UseVisualStyleBackColor = true;
            this.buttonNoviHod.Click += new System.EventHandler(this.buttonNoviHod_Click);
            // 
            // labelOD
            // 
            this.labelOD.AutoSize = true;
            this.labelOD.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOD.Location = new System.Drawing.Point(502, 245);
            this.labelOD.Name = "labelOD";
            this.labelOD.Size = new System.Drawing.Size(54, 24);
            this.labelOD.TabIndex = 10;
            this.labelOD.Text = "ОД 0";
            // 
            // pictureBrosok
            // 
            this.pictureBrosok.Image = global::BitzaZaOstrov_NoviePravila.Properties.Resources.Niet;
            this.pictureBrosok.Location = new System.Drawing.Point(506, 103);
            this.pictureBrosok.Name = "pictureBrosok";
            this.pictureBrosok.Size = new System.Drawing.Size(120, 110);
            this.pictureBrosok.TabIndex = 9;
            this.pictureBrosok.TabStop = false;
            // 
            // pictureFlag
            // 
            this.pictureFlag.Location = new System.Drawing.Point(500, 0);
            this.pictureFlag.Name = "pictureFlag";
            this.pictureFlag.Size = new System.Drawing.Size(132, 93);
            this.pictureFlag.TabIndex = 8;
            this.pictureFlag.TabStop = false;
            // 
            // pictureIgra
            // 
            this.pictureIgra.Image = global::BitzaZaOstrov_NoviePravila.Properties.Resources.BitvaZaOstrov_Igroki;
            this.pictureIgra.Location = new System.Drawing.Point(0, -1);
            this.pictureIgra.Name = "pictureIgra";
            this.pictureIgra.Size = new System.Drawing.Size(500, 375);
            this.pictureIgra.TabIndex = 7;
            this.pictureIgra.TabStop = false;
            this.pictureIgra.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureIgra_MouseDown);
            // 
            // labelIgrok
            // 
            this.labelIgrok.AutoSize = true;
            this.labelIgrok.BackColor = System.Drawing.Color.White;
            this.labelIgrok.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelIgrok.ForeColor = System.Drawing.Color.Yellow;
            this.labelIgrok.Location = new System.Drawing.Point(543, 84);
            this.labelIgrok.Name = "labelIgrok";
            this.labelIgrok.Size = new System.Drawing.Size(44, 16);
            this.labelIgrok.TabIndex = 14;
            this.labelIgrok.Text = "label1";
            // 
            // FormIgra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(632, 374);
            this.Controls.Add(this.labelIgrok);
            this.Controls.Add(this.buttonODohode);
            this.Controls.Add(this.buttonBrosok);
            this.Controls.Add(this.buttonNoviHod);
            this.Controls.Add(this.labelOD);
            this.Controls.Add(this.pictureBrosok);
            this.Controls.Add(this.pictureFlag);
            this.Controls.Add(this.pictureIgra);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormIgra";
            this.Text = "Битва Полководцевъ: Битва За Островъ";
            this.Load += new System.EventHandler(this.FormIgra_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBrosok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureFlag)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureIgra)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonODohode;
        private System.Windows.Forms.Button buttonBrosok;
        private System.Windows.Forms.Button buttonNoviHod;
        private System.Windows.Forms.Label labelOD;
        private System.Windows.Forms.PictureBox pictureBrosok;
        private System.Windows.Forms.PictureBox pictureFlag;
        private System.Windows.Forms.PictureBox pictureIgra;
        private System.Windows.Forms.Label labelIgrok;
    }
}

