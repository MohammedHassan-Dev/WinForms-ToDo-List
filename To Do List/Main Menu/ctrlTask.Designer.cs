namespace To_Do_List.Main_Menu
{
    partial class ctrlTask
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtTitelTask = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lblTaskDate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtTitelTask
            // 
            this.txtTitelTask.BackColor = System.Drawing.Color.White;
            this.txtTitelTask.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitelTask.Location = new System.Drawing.Point(17, 16);
            this.txtTitelTask.Name = "txtTitelTask";
            this.txtTitelTask.Size = new System.Drawing.Size(549, 29);
            this.txtTitelTask.TabIndex = 4;
            // 
            // btnDelete
            // 
            this.btnDelete.Image = global::To_Do_List.Properties.Resources.delete__3_;
            this.btnDelete.Location = new System.Drawing.Point(640, 16);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(48, 45);
            this.btnDelete.TabIndex = 20;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Image = global::To_Do_List.Properties.Resources.compose;
            this.btnEdit.Location = new System.Drawing.Point(584, 16);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(50, 45);
            this.btnEdit.TabIndex = 19;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // lblTaskDate
            // 
            this.lblTaskDate.AutoSize = true;
            this.lblTaskDate.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblTaskDate.Location = new System.Drawing.Point(63, 59);
            this.lblTaskDate.Name = "lblTaskDate";
            this.lblTaskDate.Size = new System.Drawing.Size(44, 16);
            this.lblTaskDate.TabIndex = 21;
            this.lblTaskDate.Text = "label1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 20);
            this.label1.TabIndex = 22;
            this.label1.Text = "Date";
            // 
            // ctrlTask
            // 
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblTaskDate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.txtTitelTask);
            this.Name = "ctrlTask";
            this.Size = new System.Drawing.Size(705, 90);
            this.Load += new System.EventHandler(this.ctrlTask_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtTitelTask;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblTaskDate;
        private System.Windows.Forms.Label label1;
    }
}
