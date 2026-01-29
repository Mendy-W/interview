using System.Data;
using InterviewWinfromsApp.dataAccess;
using InterviewWinfromsApp.dialog_forms;
using InterviewWinfromsApp.model;

namespace InterviewWinfromsApp
{
    public partial class MainForm : Form
    {

        private DataSet ds;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ds = Db.CreateDataSet();

            BindDataGridViews();



        }

        public void RefreshDataSet()
        {
            ds.Clear();
            ds = Db.CreateDataSet();
            BindDataGridViews();
        }

        private void BindDataGridViews()
        {
            peoplebs.DataSource = ds.Tables["people"];
            peopledgv.DataSource = peoplebs;
            peopledgv.Columns["personId"].Visible = false;

            groupsbs.DataSource = ds.Tables["groups"];
            groupsdgv.DataSource = groupsbs;
            groupsdgv.Columns["groupId"].Visible = false;

            groupPeoplebs.DataSource = groupsbs;
            groupPeoplebs.DataMember = "GroupPeopleJoined";
            groupPeopledgv.DataSource = groupPeoplebs;
            groupPeopledgv.Columns["groupId"].Visible = false;
            groupPeopledgv.Columns["personId"].Visible = false;

        }

        private void createGroupbtn_Click(object sender, EventArgs e)
        {
            CreateGroupForm f = new CreateGroupForm(ds);
            f.ShowDialog();
            RefreshDataSet();
        }

        private void deleteGroupbtn_Click(object sender, EventArgs e)
        {
            if ((DataRowView)groupsbs.Current == null)
            {
                return;
            }
            int groupId = (int)(((DataRowView)groupsbs.Current)["groupId"]);
            Db.DeleteGroup(groupId);
            RefreshDataSet();
        }

        private void removePersonFromGroupbtn_Click(object sender, EventArgs e)
        {
            if ((DataRowView)groupPeoplebs.Current == null)
            {
                return;
            }
            int groupId = (int)(((DataRowView)groupPeoplebs.Current)["groupId"]);
            int personId = (int)(((DataRowView)groupPeoplebs.Current)["personId"]);
            Db.DeletePersonFromGroup(groupId, personId);
            RefreshDataSet();
        }

        private void addPersonToGroupbtn_Click(object sender, EventArgs e)
        {
            AddPersonToGroupForm f = new AddPersonToGroupForm(groupsbs, peoplebs);
            f.ShowDialog();
            RefreshDataSet();
        }

        private void uploadJsonFilebtn_Click(object sender, EventArgs e)
        {
            string filePath = "";

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    filePath = ofd.FileName;
                }
            }
            if (string.IsNullOrWhiteSpace(filePath)) return;

            string jsonText = File.ReadAllText(filePath);

            Class1.AddNewPeople(jsonText);
            RefreshDataSet();
        }

        private void createNewPersonbtn_Click(object sender, EventArgs e)
        {
            AddNewPersonForm f = new AddNewPersonForm();
            f.ShowDialog();
            RefreshDataSet();
        }
    }
}
