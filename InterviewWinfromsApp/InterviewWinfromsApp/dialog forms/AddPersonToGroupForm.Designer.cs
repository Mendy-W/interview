

namespace InterviewWinfromsApp.dialog_forms
{
    partial class AddPersonToGroupForm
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
            groupBox1 = new GroupBox();
            peopledgv = new DataGridView();
            label1 = new Label();
            addPersonToGroupbtn = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)peopledgv).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(peopledgv);
            groupBox1.Location = new Point(92, 126);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(692, 403);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "People";
            // 
            // peopledgv
            // 
            peopledgv.AllowUserToAddRows = false;
            peopledgv.AllowUserToDeleteRows = false;
            peopledgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            peopledgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            peopledgv.Location = new Point(34, 54);
            peopledgv.MultiSelect = false;
            peopledgv.Name = "peopledgv";
            peopledgv.ReadOnly = true;
            peopledgv.RowHeadersWidth = 82;
            peopledgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            peopledgv.Size = new Size(624, 284);
            peopledgv.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(98, 62);
            label1.Name = "label1";
            label1.Size = new Size(652, 47);
            label1.TabIndex = 1;
            label1.Text = "Please Select A Person To Add To The Group";
            // 
            // addPersonToGroupbtn
            // 
            addPersonToGroupbtn.Location = new Point(345, 560);
            addPersonToGroupbtn.Name = "addPersonToGroupbtn";
            addPersonToGroupbtn.Size = new Size(189, 68);
            addPersonToGroupbtn.TabIndex = 2;
            addPersonToGroupbtn.Text = "Add";
            addPersonToGroupbtn.UseVisualStyleBackColor = true;
            addPersonToGroupbtn.Click += this.addPersonToGroupbtn_Click;
            // 
            // AddPersonToGroupForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 682);
            Controls.Add(addPersonToGroupbtn);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "AddPersonToGroupForm";
            Load += AddPersonToGroupForm_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)peopledgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }




        #endregion

        private GroupBox groupBox1;
        private DataGridView peopledgv;
        private Label label1;
        private Button addPersonToGroupbtn;
    }
}