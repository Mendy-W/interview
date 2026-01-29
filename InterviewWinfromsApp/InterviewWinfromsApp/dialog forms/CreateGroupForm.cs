using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using InterviewWinfromsApp.dataAccess;

namespace InterviewWinfromsApp.dialog_forms
{
    public partial class CreateGroupForm : Form
    {
        private DataSet _ds;
        public CreateGroupForm(DataSet ds)
        {
            this._ds = ds;
            InitializeComponent();
        }

        private void confirmNamebtn_Click_1(object sender, EventArgs e)
        {
            string groupName = groupNametxb.Text;
            if (groupName.Length == 0)
            {
                MessageBox.Show("Please Enter a Group Name");
                return;
            }
            Db.CreateNewGroup(groupName);
            this.Close();
        }
    }
}
