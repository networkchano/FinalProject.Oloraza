Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Private void btnAdd_Click(Object sender, EventArgs e)
{
String Name = txtName.Text;
Int age = Int.Parse(txtAge.Text);
String diagnosis = txtDiagnosis.Text;
Int roomNumber = Int.Parse(txtRoomNumber.Text);

Using (SqlConnection conn = New SqlConnection(connectionString))
{
conn.Open();
String query = "INSERT INTO Patients (Name, Age, Diagnosis, RoomNumber) VALUES (@Name, @Age, @Diagnosis, @RoomNumber)";
Using (SqlCommand cmd = New SqlCommand(query, conn))
{
cmd.Parameters.AddWithValue("@Name", Name);
cmd.Parameters.AddWithValue("@Age", age);
cmd.Parameters.AddWithValue("@Diagnosis", diagnosis);
cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);

cmd.ExecuteNonQuery(); // Execute the query To insert data
}
}

MessageBox.Show("Record added successfully!");
LoadData(); // Refresh the DataGridView
}

    End Sub
End Class
