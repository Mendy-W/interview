using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using InterviewWinfromsApp.dataAccess;

namespace InterviewWinfromsApp.dialog_forms
{
    public partial class AddPersonToGroupForm : Form
    {
        private BindingSource _groupsbs;
        private BindingSource _peoplebs;
        public AddPersonToGroupForm(BindingSource groupsbs, BindingSource peoplebs)
        {
            _groupsbs = groupsbs;
            _peoplebs = peoplebs;
            InitializeComponent();
        }

        //danger someone may choose a name already in a group, creating primary key issues
        private void AddPersonToGroupForm_Load(object sender, EventArgs e)
        {
            peopledgv.DataSource = _peoplebs;
            peopledgv.Columns["personId"].Visible = false;
            peopledgv.Columns["NickName"].Visible = false;
            peopledgv.Columns["email"].Visible = false;
            peopledgv.Columns["Add1"].Visible = false;
            peopledgv.Columns["City"].Visible = false;
            peopledgv.Columns["State"].Visible = false;
            peopledgv.Columns["Zip"].Visible = false;
        }

        private void addPersonToGroupbtn_Click(object sender, EventArgs e)
        {
            int groupId = (int)(((DataRowView)_groupsbs.Current)["groupId"]);
            int personId = (int)(((DataRowView)_peoplebs.Current)["personId"]);
            Db.AddPersonToGroup(groupId, personId);
            this.Close();
        }
    }
}
