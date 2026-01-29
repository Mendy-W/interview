namespace InterviewWinfromsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            peopledgv = new DataGridView();
            groupsdgv = new DataGridView();
            groupBox1 = new GroupBox();
            uploadJsonFilebtn = new Button();
            createNewPersonbtn = new Button();
            Groups = new GroupBox();
            deleteGroupbtn = new Button();
            createGroupbtn = new Button();
            groupBox2 = new GroupBox();
            removePersonFromGroupbtn = new Button();
            addPersonToGroupbtn = new Button();
            groupPeopledgv = new DataGridView();
            peoplebs = new BindingSource(components);
            groupsbs = new BindingSource(components);
            groupPeoplebs = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)peopledgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)groupsdgv).BeginInit();
            groupBox1.SuspendLayout();
            Groups.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)groupPeopledgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)peoplebs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)groupsbs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)groupPeoplebs).BeginInit();
            SuspendLayout();
            // 
            // peopledgv
            // 
            peopledgv.AllowUserToAddRows = false;
            peopledgv.AllowUserToDeleteRows = false;
            peopledgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            peopledgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            peopledgv.Location = new Point(31, 58);
            peopledgv.MultiSelect = false;
            peopledgv.Name = "peopledgv";
            peopledgv.ReadOnly = true;
            peopledgv.RowHeadersWidth = 82;
            peopledgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            peopledgv.Size = new Size(1211, 284);
            peopledgv.TabIndex = 0;
            // 
            // groupsdgv
            // 
            groupsdgv.AllowUserToAddRows = false;
            groupsdgv.AllowUserToDeleteRows = false;
            groupsdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupsdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            groupsdgv.Location = new Point(24, 38);
            groupsdgv.MultiSelect = false;
            groupsdgv.Name = "groupsdgv";
            groupsdgv.ReadOnly = true;
            groupsdgv.RowHeadersWidth = 82;
            groupsdgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            groupsdgv.Size = new Size(570, 317);
            groupsdgv.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(uploadJsonFilebtn);
            groupBox1.Controls.Add(createNewPersonbtn);
            groupBox1.Controls.Add(peopledgv);
            groupBox1.Location = new Point(76, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1274, 471);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "People";
            // 
            // uploadJsonFilebtn
            // 
            uploadJsonFilebtn.Location = new Point(708, 395);
            uploadJsonFilebtn.Name = "uploadJsonFilebtn";
            uploadJsonFilebtn.Size = new Size(342, 43);
            uploadJsonFilebtn.TabIndex = 2;
            uploadJsonFilebtn.Text = "Upload People List (json)";
            uploadJsonFilebtn.UseVisualStyleBackColor = true;
            uploadJsonFilebtn.Click += uploadJsonFilebtn_Click;
            // 
            // createNewPersonbtn
            // 
            createNewPersonbtn.Location = new Point(61, 381);
            createNewPersonbtn.Name = "createNewPersonbtn";
            createNewPersonbtn.Size = new Size(237, 54);
            createNewPersonbtn.TabIndex = 1;
            createNewPersonbtn.Text = "New Person";
            createNewPersonbtn.UseVisualStyleBackColor = true;
            createNewPersonbtn.Click += createNewPersonbtn_Click;
            // 
            // Groups
            // 
            Groups.Controls.Add(deleteGroupbtn);
            Groups.Controls.Add(createGroupbtn);
            Groups.Controls.Add(groupsdgv);
            Groups.Location = new Point(83, 574);
            Groups.Name = "Groups";
            Groups.Size = new Size(626, 502);
            Groups.TabIndex = 3;
            Groups.TabStop = false;
            Groups.Text = "Groups";
            // 
            // deleteGroupbtn
            // 
            deleteGroupbtn.Location = new Point(355, 402);
            deleteGroupbtn.Name = "deleteGroupbtn";
            deleteGroupbtn.Size = new Size(191, 53);
            deleteGroupbtn.TabIndex = 3;
            deleteGroupbtn.Text = "Detele";
            deleteGroupbtn.UseVisualStyleBackColor = true;
            deleteGroupbtn.Click += deleteGroupbtn_Click;
            // 
            // createGroupbtn
            // 
            createGroupbtn.Location = new Point(74, 404);
            createGroupbtn.Name = "createGroupbtn";
            createGroupbtn.Size = new Size(192, 51);
            createGroupbtn.TabIndex = 2;
            createGroupbtn.Text = "New";
            createGroupbtn.UseVisualStyleBackColor = true;
            createGroupbtn.Click += createGroupbtn_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(removePersonFromGroupbtn);
            groupBox2.Controls.Add(addPersonToGroupbtn);
            groupBox2.Controls.Add(groupPeopledgv);
            groupBox2.Location = new Point(724, 574);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(626, 502);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "People In Group";
            // 
            // removePersonFromGroupbtn
            // 
            removePersonFromGroupbtn.Location = new Point(343, 404);
            removePersonFromGroupbtn.Name = "removePersonFromGroupbtn";
            removePersonFromGroupbtn.Size = new Size(192, 51);
            removePersonFromGroupbtn.TabIndex = 5;
            removePersonFromGroupbtn.Text = "Remove Person";
            removePersonFromGroupbtn.UseVisualStyleBackColor = true;
            removePersonFromGroupbtn.Click += removePersonFromGroupbtn_Click;
            // 
            // addPersonToGroupbtn
            // 
            addPersonToGroupbtn.Location = new Point(53, 403);
            addPersonToGroupbtn.Name = "addPersonToGroupbtn";
            addPersonToGroupbtn.Size = new Size(192, 51);
            addPersonToGroupbtn.TabIndex = 4;
            addPersonToGroupbtn.Text = "Add Person";
            addPersonToGroupbtn.UseVisualStyleBackColor = true;
            addPersonToGroupbtn.Click += addPersonToGroupbtn_Click;
            // 
            // groupPeopledgv
            // 
            groupPeopledgv.AllowUserToAddRows = false;
            groupPeopledgv.AllowUserToDeleteRows = false;
            groupPeopledgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupPeopledgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            groupPeopledgv.Location = new Point(24, 38);
            groupPeopledgv.MultiSelect = false;
            groupPeopledgv.Name = "groupPeopledgv";
            groupPeopledgv.ReadOnly = true;
            groupPeopledgv.RowHeadersWidth = 82;
            groupPeopledgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            groupPeopledgv.Size = new Size(570, 317);
            groupPeopledgv.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1444, 1200);
            Controls.Add(groupBox2);
            Controls.Add(Groups);
            Controls.Add(groupBox1);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)peopledgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)groupsdgv).EndInit();
            groupBox1.ResumeLayout(false);
            Groups.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)groupPeopledgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)peoplebs).EndInit();
            ((System.ComponentModel.ISupportInitialize)groupsbs).EndInit();
            ((System.ComponentModel.ISupportInitialize)groupPeoplebs).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView peopledgv;
        private DataGridView groupsdgv;
        private GroupBox groupBox1;
        private GroupBox Groups;
        private Button deleteGroupbtn;
        private Button createGroupbtn;
        private GroupBox groupBox2;
        private Button removePersonFromGroupbtn;
        private Button addPersonToGroupbtn;
        private DataGridView groupPeopledgv;
        private Button uploadJsonFilebtn;
        private Button createNewPersonbtn;
        private BindingSource peoplebs;
        private BindingSource groupsbs;
        private BindingSource groupPeoplebs;
    }
}
