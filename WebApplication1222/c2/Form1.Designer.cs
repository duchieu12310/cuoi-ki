namespace c2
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvThoiTiet = new System.Windows.Forms.DataGridView();
            this.txtGio = new System.Windows.Forms.TextBox();
            this.txtMaKhuVuc = new System.Windows.Forms.TextBox();
            this.txtNhietDo = new System.Windows.Forms.TextBox();
            this.txtDoAm = new System.Windows.Forms.TextBox();
            this.HienThi = new System.Windows.Forms.Button();
            this.Them = new System.Windows.Forms.Button();
            this.Xoa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThoiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "label2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(418, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(417, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "label4";
            // 
            // dgvThoiTiet
            // 
            this.dgvThoiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThoiTiet.Location = new System.Drawing.Point(0, 166);
            this.dgvThoiTiet.Name = "dgvThoiTiet";
            this.dgvThoiTiet.RowHeadersWidth = 51;
            this.dgvThoiTiet.RowTemplate.Height = 24;
            this.dgvThoiTiet.Size = new System.Drawing.Size(810, 186);
            this.dgvThoiTiet.TabIndex = 4;
            this.dgvThoiTiet.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvThoiTiet_CellContentClick);
            // 
            // txtGio
            // 
            this.txtGio.Location = new System.Drawing.Point(142, 28);
            this.txtGio.Name = "txtGio";
            this.txtGio.Size = new System.Drawing.Size(240, 22);
            this.txtGio.TabIndex = 5;
            this.txtGio.TextChanged += new System.EventHandler(this.txtGio_TextChanged);
            // 
            // txtMaKhuVuc
            // 
            this.txtMaKhuVuc.Location = new System.Drawing.Point(136, 83);
            this.txtMaKhuVuc.Name = "txtMaKhuVuc";
            this.txtMaKhuVuc.Size = new System.Drawing.Size(245, 22);
            this.txtMaKhuVuc.TabIndex = 6;
            this.txtMaKhuVuc.TextChanged += new System.EventHandler(this.txtMaKhuVuc_TextChanged);
            // 
            // txtNhietDo
            // 
            this.txtNhietDo.Location = new System.Drawing.Point(500, 33);
            this.txtNhietDo.Name = "txtNhietDo";
            this.txtNhietDo.Size = new System.Drawing.Size(245, 22);
            this.txtNhietDo.TabIndex = 7;
            // 
            // txtDoAm
            // 
            this.txtDoAm.Location = new System.Drawing.Point(502, 83);
            this.txtDoAm.Name = "txtDoAm";
            this.txtDoAm.Size = new System.Drawing.Size(243, 22);
            this.txtDoAm.TabIndex = 8;
            this.txtDoAm.TextChanged += new System.EventHandler(this.txtDoAm_TextChanged);
            // 
            // HienThi
            // 
            this.HienThi.Location = new System.Drawing.Point(111, 388);
            this.HienThi.Name = "HienThi";
            this.HienThi.Size = new System.Drawing.Size(123, 26);
            this.HienThi.TabIndex = 9;
            this.HienThi.Text = "button1";
            this.HienThi.UseVisualStyleBackColor = true;
            this.HienThi.Click += new System.EventHandler(this.HienThi_Click);
            // 
            // Them
            // 
            this.Them.Location = new System.Drawing.Point(291, 388);
            this.Them.Name = "Them";
            this.Them.Size = new System.Drawing.Size(118, 25);
            this.Them.TabIndex = 10;
            this.Them.Text = "button2";
            this.Them.UseVisualStyleBackColor = true;
            this.Them.Click += new System.EventHandler(this.Them_Click);
            // 
            // Xoa
            // 
            this.Xoa.Location = new System.Drawing.Point(527, 389);
            this.Xoa.Name = "Xoa";
            this.Xoa.Size = new System.Drawing.Size(143, 24);
            this.Xoa.TabIndex = 11;
            this.Xoa.Text = "button3";
            this.Xoa.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Xoa);
            this.Controls.Add(this.Them);
            this.Controls.Add(this.HienThi);
            this.Controls.Add(this.txtDoAm);
            this.Controls.Add(this.txtNhietDo);
            this.Controls.Add(this.txtMaKhuVuc);
            this.Controls.Add(this.txtGio);
            this.Controls.Add(this.dgvThoiTiet);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThoiTiet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvThoiTiet;
        private System.Windows.Forms.TextBox txtGio;
        private System.Windows.Forms.TextBox txtMaKhuVuc;
        private System.Windows.Forms.TextBox txtNhietDo;
        private System.Windows.Forms.TextBox txtDoAm;
        private System.Windows.Forms.Button HienThi;
        private System.Windows.Forms.Button Them;
        private System.Windows.Forms.Button Xoa;
    }
}

