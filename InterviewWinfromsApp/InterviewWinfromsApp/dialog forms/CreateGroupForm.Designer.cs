
namespace InterviewWinfromsApp.dialog_forms
{
    partial class CreateGroupForm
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
            label1 = new Label();
            groupNametxb = new TextBox();
            confirmNamebtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(49, 109);
            label1.Name = "label1";
            label1.Size = new Size(264, 42);
            label1.TabIndex = 0;
            label1.Text = "Enter Group Name:";
            // 
            // groupNametxb
            // 
            groupNametxb.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupNametxb.Location = new Point(328, 105);
            groupNametxb.Name = "groupNametxb";
            groupNametxb.Size = new Size(258, 46);
            groupNametxb.TabIndex = 1;
            // 
            // confirmNamebtn
            // 
            confirmNamebtn.Location = new Point(225, 216);
            confirmNamebtn.Name = "confirmNamebtn";
            confirmNamebtn.Size = new Size(191, 56);
            confirmNamebtn.TabIndex = 2;
            confirmNamebtn.Text = "Enter";
            confirmNamebtn.UseVisualStyleBackColor = true;
            confirmNamebtn.Click += this.confirmNamebtn_Click_1;
            // 
            // CreateGroupForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 360);
            Controls.Add(confirmNamebtn);
            Controls.Add(groupNametxb);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "CreateGroupForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox groupNametxb;
        private Button confirmNamebtn;
    }
}