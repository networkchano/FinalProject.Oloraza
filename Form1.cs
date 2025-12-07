using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
Imports System.Data.SqlClient
private string connStr = "server=localhost;user=root;database=HospitalDB;port=3306;password=root26;";



namespace HospitalPatientRecords
{
    public partial class Form1 : Form
    {
        private List<Patient> patients = new List<Patient>();

        public Form1()
        {
            InitializeComponent();
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.MultiSelect = false;
            dgvPatients.ReadOnly = true;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = patients;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO Patients (ID, Name, Age, Diagnosis, RoomNumber) " +
                                   "VALUES (@ID, @Name, @Age, @Diagnosis, @RoomNumber)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text));
                    cmd.Parameters.AddWithValue("@Diagnosis", txtDiagnosis.Text);
                    cmd.Parameters.AddWithValue("@RoomNumber", txtRoom.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Patient added successfully!");
                    RefreshGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = "UPDATE Patients SET Name=@Name, Age=@Age, Diagnosis=@Diagnosis, RoomNumber=@RoomNumber WHERE ID=@ID";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text));
                    cmd.Parameters.AddWithValue("@Diagnosis", txtDiagnosis.Text);
                    cmd.Parameters.AddWithValue("@RoomNumber", txtRoom.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Patient updated successfully!");
                    RefreshGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = "DELETE FROM Patients WHERE ID=@ID";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", int.Parse(txtID.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Patient deleted successfully!");
                    RefreshGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }


        private void dgvPatients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count > 0)
            {
                txtID.Text = dgvPatients.SelectedRows[0].Cells["ID"].Value.ToString();
                txtName.Text = dgvPatients.SelectedRows[0].Cells["Name"].Value.ToString();
                txtAge.Text = dgvPatients.SelectedRows[0].Cells["Age"].Value.ToString();
                txtDiagnosis.Text = dgvPatients.SelectedRows[0].Cells["Diagnosis"].Value.ToString();
                txtRoom.Text = dgvPatients.SelectedRows[0].Cells["RoomNumber"].Value.ToString();
            }
        }

            }
            private void RefreshGrid()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter("SELECT * FROM Patients", conn);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    adapter.Fill(dt);
                    dgvPatients.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                try
                {
                    // Your DB code
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
        }

    }
}
}
