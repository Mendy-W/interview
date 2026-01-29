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
    public partial class AddNewPersonForm : Form
    {
        public AddNewPersonForm()
        {
            InitializeComponent();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            string LName;
            string FName;
            string NickName;
            string Email;
            string Add1;
            string City;
            string State;
            string Zip;

            LName = LNametxb.Text;
            FName = FNametxb.Text;
            NickName = NickNametxb.Text;
            Email = emailtxb.Text;
            Add1 = Add1txb.Text;
            City = Citytxb.Text;
            State = Statetxb.Text;
            Zip = Ziptxb.Text;

            Db.AddNewPerson(LName, FName, NickName, Email, Add1, City, State, Zip);

            this.Close();
        }
    }
}
