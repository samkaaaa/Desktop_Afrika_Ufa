namespace HovSedhep22.Popups {
    partial class TableSeatingDetail {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.btn_cancel_table = new System.Windows.Forms.Button();
            this.btn_finish_table = new System.Windows.Forms.Button();
            this.dis_customer_name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dis_pax_size = new System.Windows.Forms.TextBox();
            this.dis_waitress = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btn_cancel_table
            // 
            this.btn_cancel_table.Location = new System.Drawing.Point(16, 159);
            this.btn_cancel_table.Name = "btn_cancel_table";
            this.btn_cancel_table.Size = new System.Drawing.Size(100, 23);
            this.btn_cancel_table.TabIndex = 15;
            this.btn_cancel_table.Text = "Cancel Table";
            this.btn_cancel_table.UseVisualStyleBackColor = true;
            this.btn_cancel_table.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_finish_table
            // 
            this.btn_finish_table.Location = new System.Drawing.Point(294, 159);
            this.btn_finish_table.Name = "btn_finish_table";
            this.btn_finish_table.Size = new System.Drawing.Size(92, 23);
            this.btn_finish_table.TabIndex = 14;
            this.btn_finish_table.Text = "Finish Table";
            this.btn_finish_table.UseVisualStyleBackColor = true;
            this.btn_finish_table.Click += new System.EventHandler(this.btn_finish_table_Click);
            // 
            // dis_customer_name
            // 
            this.dis_customer_name.Location = new System.Drawing.Point(122, 53);
            this.dis_customer_name.Name = "dis_customer_name";
            this.dis_customer_name.ReadOnly = true;
            this.dis_customer_name.Size = new System.Drawing.Size(264, 20);
            this.dis_customer_name.TabIndex = 12;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Pax Size";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Customer Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Waitress";
            // 
            // dis_pax_size
            // 
            this.dis_pax_size.Location = new System.Drawing.Point(122, 84);
            this.dis_pax_size.Name = "dis_pax_size";
            this.dis_pax_size.ReadOnly = true;
            this.dis_pax_size.Size = new System.Drawing.Size(264, 20);
            this.dis_pax_size.TabIndex = 16;
            // 
            // dis_waitress
            // 
            this.dis_waitress.Location = new System.Drawing.Point(122, 19);
            this.dis_waitress.Name = "dis_waitress";
            this.dis_waitress.ReadOnly = true;
            this.dis_waitress.Size = new System.Drawing.Size(264, 20);
            this.dis_waitress.TabIndex = 17;
            // 
            // TableSeatingDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(402, 204);
            this.Controls.Add(this.dis_waitress);
            this.Controls.Add(this.dis_pax_size);
            this.Controls.Add(this.btn_cancel_table);
            this.Controls.Add(this.btn_finish_table);
            this.Controls.Add(this.dis_customer_name);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "TableSeatingDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TableSeatingDetail";
            this.Load += new System.EventHandler(this.TableSeatingDetail_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_cancel_table;
        private System.Windows.Forms.Button btn_finish_table;
        private System.Windows.Forms.TextBox dis_customer_name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox dis_pax_size;
        private System.Windows.Forms.TextBox dis_waitress;
    }
}