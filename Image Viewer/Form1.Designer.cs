namespace Image_Viewer
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.gbImageInfo = new System.Windows.Forms.GroupBox();
            this.lblRes = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.btnPink = new System.Windows.Forms.Button();
            this.btnBlue8k = new System.Windows.Forms.Button();
            this.btnBlue4k = new System.Windows.Forms.Button();
            this.btnRedAbstract = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gbImageInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.LightCyan;
            this.label1.Location = new System.Drawing.Point(-2, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(479, 80);
            this.label1.TabIndex = 2;
            this.label1.Text = "Image Viewer";
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.DarkCyan;
            this.btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpen.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpen.ForeColor = System.Drawing.Color.LightCyan;
            this.btnOpen.Location = new System.Drawing.Point(623, 43);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(181, 76);
            this.btnOpen.TabIndex = 3;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = false;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.DarkCyan;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.LightCyan;
            this.btnSave.Location = new System.Drawing.Point(1549, 43);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(181, 76);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.DarkCyan;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.LightCyan;
            this.btnClear.Location = new System.Drawing.Point(1095, 43);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(181, 76);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // gbImageInfo
            // 
            this.gbImageInfo.BackColor = System.Drawing.Color.Cyan;
            this.gbImageInfo.BackgroundImage = global::Image_Viewer.Properties.Resources.Soft_blue_and_turquoise_light_glow_on_dark_gradient_background;
            this.gbImageInfo.Controls.Add(this.lblRes);
            this.gbImageInfo.Controls.Add(this.lblSize);
            this.gbImageInfo.Controls.Add(this.lblName);
            this.gbImageInfo.Controls.Add(this.btnPink);
            this.gbImageInfo.Controls.Add(this.btnBlue8k);
            this.gbImageInfo.Controls.Add(this.btnBlue4k);
            this.gbImageInfo.Controls.Add(this.btnRedAbstract);
            this.gbImageInfo.Controls.Add(this.label6);
            this.gbImageInfo.Controls.Add(this.label5);
            this.gbImageInfo.Controls.Add(this.label4);
            this.gbImageInfo.Controls.Add(this.label3);
            this.gbImageInfo.Controls.Add(this.label2);
            this.gbImageInfo.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbImageInfo.ForeColor = System.Drawing.Color.Cyan;
            this.gbImageInfo.Location = new System.Drawing.Point(12, 162);
            this.gbImageInfo.Name = "gbImageInfo";
            this.gbImageInfo.Size = new System.Drawing.Size(528, 1061);
            this.gbImageInfo.TabIndex = 1;
            this.gbImageInfo.TabStop = false;
            this.gbImageInfo.Text = "Image Info";
            // 
            // lblRes
            // 
            this.lblRes.AutoSize = true;
            this.lblRes.BackColor = System.Drawing.Color.Transparent;
            this.lblRes.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRes.ForeColor = System.Drawing.Color.LightCyan;
            this.lblRes.Location = new System.Drawing.Point(147, 224);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(111, 44);
            this.lblRes.TabIndex = 12;
            this.lblRes.Text = "None";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.BackColor = System.Drawing.Color.Transparent;
            this.lblSize.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.ForeColor = System.Drawing.Color.LightCyan;
            this.lblSize.Location = new System.Drawing.Point(147, 155);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(111, 44);
            this.lblSize.TabIndex = 11;
            this.lblSize.Text = "None";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.LightCyan;
            this.lblName.Location = new System.Drawing.Point(147, 78);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(111, 44);
            this.lblName.TabIndex = 10;
            this.lblName.Text = "None";
            // 
            // btnPink
            // 
            this.btnPink.BackgroundImage = global::Image_Viewer.Properties.Resources.pink_light_blue_7680x4320_22187;
            this.btnPink.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPink.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPink.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPink.Location = new System.Drawing.Point(72, 854);
            this.btnPink.Name = "btnPink";
            this.btnPink.Size = new System.Drawing.Size(356, 135);
            this.btnPink.TabIndex = 6;
            this.btnPink.UseVisualStyleBackColor = true;
            this.btnPink.Click += new System.EventHandler(this.btnPink_Click);
            // 
            // btnBlue8k
            // 
            this.btnBlue8k.BackgroundImage = global::Image_Viewer.Properties.Resources.futuristic_blue_7680x4320_22185;
            this.btnBlue8k.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBlue8k.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBlue8k.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBlue8k.Location = new System.Drawing.Point(72, 695);
            this.btnBlue8k.Name = "btnBlue8k";
            this.btnBlue8k.Size = new System.Drawing.Size(356, 135);
            this.btnBlue8k.TabIndex = 7;
            this.btnBlue8k.UseVisualStyleBackColor = true;
            this.btnBlue8k.Click += new System.EventHandler(this.btnBlue8k_Click);
            // 
            // btnBlue4k
            // 
            this.btnBlue4k.BackgroundImage = global::Image_Viewer.Properties.Resources.futuristic_blue_3840x2160_22228;
            this.btnBlue4k.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBlue4k.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBlue4k.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBlue4k.Location = new System.Drawing.Point(72, 536);
            this.btnBlue4k.Name = "btnBlue4k";
            this.btnBlue4k.Size = new System.Drawing.Size(356, 135);
            this.btnBlue4k.TabIndex = 8;
            this.btnBlue4k.UseVisualStyleBackColor = true;
            this.btnBlue4k.Click += new System.EventHandler(this.btnBlue4k_Click);
            // 
            // btnRedAbstract
            // 
            this.btnRedAbstract.BackgroundImage = global::Image_Viewer.Properties.Resources.dark_red_abstract_5120x2880_27442;
            this.btnRedAbstract.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRedAbstract.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedAbstract.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRedAbstract.Location = new System.Drawing.Point(72, 377);
            this.btnRedAbstract.Name = "btnRedAbstract";
            this.btnRedAbstract.Size = new System.Drawing.Size(356, 135);
            this.btnRedAbstract.TabIndex = 9;
            this.btnRedAbstract.UseVisualStyleBackColor = true;
            this.btnRedAbstract.Click += new System.EventHandler(this.btnRedAbstract_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(-8, 310);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(143, 44);
            this.label6.TabIndex = 6;
            this.label6.Text = "Images";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Modern No. 20", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(-29, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(412, 29);
            this.label5.TabIndex = 9;
            this.label5.Text = "___________________";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 44);
            this.label4.TabIndex = 8;
            this.label4.Text = "Size:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 44);
            this.label3.TabIndex = 7;
            this.label3.Text = "Res:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 44);
            this.label2.TabIndex = 6;
            this.label2.Text = "Name:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(546, 179);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1446, 1044);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Image_Viewer.Properties.Resources.Abstract_dark_blue_geometric_background_with_glowing_cyan_diagonal_lines;
            this.ClientSize = new System.Drawing.Size(2073, 1446);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbImageInfo);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbImageInfo.ResumeLayout(false);
            this.gbImageInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnPink;
        private System.Windows.Forms.Button btnBlue8k;
        private System.Windows.Forms.Button btnBlue4k;
        private System.Windows.Forms.Button btnRedAbstract;
        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.GroupBox gbImageInfo;
    }
}

