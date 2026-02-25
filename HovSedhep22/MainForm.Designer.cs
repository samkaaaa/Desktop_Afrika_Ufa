namespace HovSedhep22 {
    partial class MainForm {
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
            this.btn_tbl_seating = new System.Windows.Forms.Button();
            this.btn_menu = new System.Windows.Forms.Button();
            this.btn_history = new System.Windows.Forms.Button();
            this.Container = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // btn_tbl_seating
            // 
            this.btn_tbl_seating.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tbl_seating.Location = new System.Drawing.Point(12, 61);
            this.btn_tbl_seating.Name = "btn_tbl_seating";
            this.btn_tbl_seating.Size = new System.Drawing.Size(103, 102);
            this.btn_tbl_seating.TabIndex = 0;
            this.btn_tbl_seating.Text = "TABLE SEATING";
            this.btn_tbl_seating.UseVisualStyleBackColor = true;
            this.btn_tbl_seating.Click += new System.EventHandler(this.btn_tbl_seating_Click);
            // 
            // btn_menu
            // 
            this.btn_menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_menu.Location = new System.Drawing.Point(12, 169);
            this.btn_menu.Name = "btn_menu";
            this.btn_menu.Size = new System.Drawing.Size(103, 102);
            this.btn_menu.TabIndex = 1;
            this.btn_menu.Text = "MENU";
            this.btn_menu.UseVisualStyleBackColor = true;
            this.btn_menu.Click += new System.EventHandler(this.btn_menu_Click);
            // 
            // btn_history
            // 
            this.btn_history.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_history.Location = new System.Drawing.Point(12, 277);
            this.btn_history.Name = "btn_history";
            this.btn_history.Size = new System.Drawing.Size(103, 102);
            this.btn_history.TabIndex = 2;
            this.btn_history.Text = "HISTORY";
            this.btn_history.UseVisualStyleBackColor = true;
            this.btn_history.Click += new System.EventHandler(this.btn_history_Click);
            // 
            // Container
            // 
            this.Container.Location = new System.Drawing.Point(134, 12);
            this.Container.Name = "Container";
            this.Container.Size = new System.Drawing.Size(840, 492);
            this.Container.TabIndex = 3;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(986, 516);
            this.Controls.Add(this.Container);
            this.Controls.Add(this.btn_history);
            this.Controls.Add(this.btn_menu);
            this.Controls.Add(this.btn_tbl_seating);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_tbl_seating;
        private System.Windows.Forms.Button btn_menu;
        private System.Windows.Forms.Button btn_history;
        private System.Windows.Forms.Panel Container;
    }
}

