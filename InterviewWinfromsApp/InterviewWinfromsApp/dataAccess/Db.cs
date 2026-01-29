using InterviewWinfromsApp.model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace InterviewWinfromsApp.dataAccess
{
    internal class Db
    {
        private static string connectionString = "Server=localhost\\SQLEXPRESS;Database=interview;Trusted_Connection=True;TrustServerCertificate=True;";

        public static void AddNewPerson(string LName, string FName, string NickName, string email, string Add1, string City, string State, string Zip)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO people (LName, FName, NickName, email, Add1, City, State, Zip) VALUES (@LName, @FName, @NickName, @Email, @Add1, @City, @State, @Zip)", conn))
                    {
                        cmd.Parameters.AddWithValue("LName", (object?)LName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@FName", (object?)FName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@NickName", (object?)NickName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", (object?)email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Add1", (object?)Add1 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@City", (object?)City ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@State", (object?)State ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Zip", (object?)Zip ?? DBNull.Value);


                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public static void AddNewPerson(PersonJson nPerson)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO people (LName, FName, NickName, email, Add1, City, State, Zip) VALUES (@LName, @FName, @NickName, @Email, @Add1, @City, @State, @Zip)", conn))
                    {
                        cmd.Parameters.AddWithValue("LName", (object?)nPerson.LName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@FName", (object?)nPerson.FName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@NickName", (object?)nPerson.NickName ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Email", (object?)nPerson.email ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Add1", (object?)nPerson.Add1 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@City", (object?)nPerson.City ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@State", (object?)nPerson.State ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Zip", (object?)nPerson.Zip ?? DBNull.Value);


                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void AddPersonToGroup(int groupId, int personId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO groupPeople (groupId, personId) VALUES (@groupId, @personId)", conn))
                    {
                        cmd.Parameters.AddWithValue("@groupId", groupId);
                        cmd.Parameters.AddWithValue("@personId", personId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public static void DeletePersonFromGroup(int groupId, int personId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM groupPeople WHERE groupId = @groupId AND personId = @personId", conn))
                    {
                        cmd.Parameters.AddWithValue("@groupId", groupId);
                        cmd.Parameters.AddWithValue("@personId", personId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public static void DeleteGroup(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM groups WHERE groupId = @groupId", conn))
                    {
                        cmd.Parameters.AddWithValue("@groupId", id);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public static void CreateNewGroup(string groupName)
        {
            try
            {
                using(SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO groups (groupName) VALUES (@groupName)", conn))
                    {
                        cmd.Parameters.AddWithValue("@groupName", groupName);

                        conn.Open();
                        cmd.ExecuteNonQuery();                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static DataSet CreateDataSet()
        {
            try
            {
                DataSet ds = new DataSet();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {

                    DataTable people = new DataTable("people");
                    DataTable groups = new DataTable("groups");
                    DataTable groupPeople = new DataTable("groupPeople");
                    //for datagridview display purposes
                    DataTable groupPeopleJoinPeople = new DataTable("groupPeopleJoinPeople");

                    SqlDataAdapter p = new SqlDataAdapter("SELECT * FROM people", conn);
                    p.Fill(people);
                    ds.Tables.Add(people);

                    SqlDataAdapter g = new SqlDataAdapter("SELECT * FROM groups", conn);
                    g.Fill(groups);
                    ds.Tables.Add(groups);

                    SqlDataAdapter gp = new SqlDataAdapter("SELECT * FROM groupPeople", conn);
                    gp.Fill(groupPeople);
                    ds.Tables.Add(groupPeople);

                    SqlDataAdapter gpjp = new SqlDataAdapter("SELECT groupPeople.groupId, groupPeople.personId, people.LName, people.FName FROM groupPeople INNER JOIN people ON groupPeople.personId = people.personId", conn);
                    gpjp.Fill(groupPeopleJoinPeople);
                    ds.Tables.Add(groupPeopleJoinPeople);

                    ds.Relations.Add("groupsGroupPeople", ds.Tables["groups"].Columns["groupId"], ds.Tables["groupPeople"].Columns["groupId"]);
                    ds.Relations.Add("peopleGroupPeople", ds.Tables["people"].Columns["personId"], ds.Tables["groupPeople"].Columns["personId"]);
                    ds.Relations.Add("GroupPeopleJoined", ds.Tables["groups"].Columns["groupId"], ds.Tables["groupPeopleJoinPeople"].Columns["groupId"]);


                }
                return ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace);
                return null;
            }
        }
    }
}
