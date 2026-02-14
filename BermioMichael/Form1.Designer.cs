namespace BermioMichael
{
    partial class LOLOMO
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LOLOMO));
            this.FIRST = new System.Windows.Forms.Label();
            this.LAST = new System.Windows.Forms.Label();
            this.FirstName = new System.Windows.Forms.TextBox();
            this.PASA = new System.Windows.Forms.Button();
            this.LastName = new System.Windows.Forms.TextBox();
            this.TOL = new System.Windows.Forms.Label();
            this.TOLL = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // FIRST
            // 
            this.FIRST.AutoSize = true;
            this.FIRST.Location = new System.Drawing.Point(26, 116);
            this.FIRST.Name = "FIRST";
            this.FIRST.Padding = new System.Windows.Forms.Padding(10);
            this.FIRST.Size = new System.Drawing.Size(114, 35);
            this.FIRST.TabIndex = 0;
            this.FIRST.Text = "FIRST NAME ";
            this.FIRST.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.FIRST.Click += new System.EventHandler(this.label1_Click);
            // 
            // LAST
            // 
            this.LAST.AutoSize = true;
            this.LAST.Location = new System.Drawing.Point(33, 151);
            this.LAST.Name = "LAST";
            this.LAST.Padding = new System.Windows.Forms.Padding(10);
            this.LAST.Size = new System.Drawing.Size(107, 35);
            this.LAST.TabIndex = 1;
            this.LAST.Text = "LAST NAME";
            this.LAST.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.LAST.Click += new System.EventHandler(this.MAMAMO_Click);
            // 
            // FirstName
            // 
            this.FirstName.ForeColor = System.Drawing.SystemColors.MenuText;
            this.FirstName.Location = new System.Drawing.Point(183, 131);
            this.FirstName.Multiline = true;
            this.FirstName.Name = "FirstName";
            this.FirstName.Size = new System.Drawing.Size(90, 20);
            this.FirstName.TabIndex = 3;
            // 
            // PASA
            // 
            this.PASA.Location = new System.Drawing.Point(159, 207);
            this.PASA.Name = "PASA";
            this.PASA.Size = new System.Drawing.Size(149, 23);
            this.PASA.TabIndex = 4;
            this.PASA.Text = "PASA MO ";
            this.PASA.UseVisualStyleBackColor = true;
            this.PASA.Click += new System.EventHandler(this.button1_Click);
            // 
            // LastName
            // 
            this.LastName.ForeColor = System.Drawing.SystemColors.MenuText;
            this.LastName.Location = new System.Drawing.Point(183, 166);
            this.LastName.Multiline = true;
            this.LastName.Name = "LastName";
            this.LastName.Size = new System.Drawing.Size(90, 20);
            this.LastName.TabIndex = 5;
            // 
            // TOL
            // 
            this.TOL.AutoSize = true;
            this.TOL.Location = new System.Drawing.Point(299, 131);
            this.TOL.Name = "TOL";
            this.TOL.Size = new System.Drawing.Size(61, 15);
            this.TOL.TabIndex = 6;
            this.TOL.Text = "label1";
            // 
            // TOLL
            // 
            this.TOLL.AutoSize = true;
            this.TOLL.Location = new System.Drawing.Point(299, 166);
            this.TOLL.Name = "TOLL";
            this.TOLL.Size = new System.Drawing.Size(61, 15);
            this.TOLL.TabIndex = 7;
            this.TOLL.Text = "label2";
            // 
            // LOLOMO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(684, 361);
            this.Controls.Add(this.TOLL);
            this.Controls.Add(this.TOL);
            this.Controls.Add(this.LastName);
            this.Controls.Add(this.PASA);
            this.Controls.Add(this.FirstName);
            this.Controls.Add(this.LAST);
            this.Controls.Add(this.FIRST);
            this.Font = new System.Drawing.Font("Algerian", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximumSize = new System.Drawing.Size(700, 500);
            this.Name = "LOLOMO";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BULLSHITTTT";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label FIRST;
        private System.Windows.Forms.Label LAST;
        private System.Windows.Forms.TextBox FirstName;
        private System.Windows.Forms.TextBox LastName;
        public System.Windows.Forms.Button PASA;
        private System.Windows.Forms.Label TOL;
        private System.Windows.Forms.Label TOLL;
    }
}

