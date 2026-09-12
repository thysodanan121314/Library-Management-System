using System;
using System.Data;
using System.Data.SqlClient;  //library for connect into SQL Server
using System.Windows.Forms;  //library for GUI

namespace Ássignment
{
    public partial class Login : Form
    {
        //private string connectionString = @"Server=localhost;Database=LibraryDB;Trusted_Connection=True;";
        //Address that connect to SQL Server, you can change it to your own server name and database name
        private string connectionString = @"Server=DESKTOP-IMOMHKM\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;";
        //Server= the name of Server of Sql Server (DESKTOP-IMOMHKM\SQLEXPRESS01)
        //Database= The name of Database (LibraryDB)
        //Trusted_Connection=True — ប្រើ Windows Authentication (មិនចាំបាច់វាយ username/password សម្រាប់ SQL Server ខ្លួនឯង ព្រោះប្រើគណនី Windows ដែលកំពុង login)


        public Login()
        {
            InitializeComponent();
            //ជា Constructor ដែលហៅ InitializeComponent() ដើម្បីបង្កើត UI controls (Button, TextBox...) ទាំងអស់ដែលបានរចនានៅក្នុង Designer។
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            //ការភ្ជាប់ និងសាកសួរ Database
            {//using — បើកការភ្ជាប់ (connection) ហើយបិទដោយស្វ័យប្រវត្តិពេលកូដចប់ដំណើរការ (ការពារ memory leak)
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(1) FROM Users WHERE Username = @Username AND Password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {//Why we use parameterized query instead of directly writing the query with user input?
                        //នេះជាវិធីការពារពី SQL Injection (ការវាយប្រហារដោយបញ្ចូល SQL code ព្យាបាទតាមរយៈ input field) ។ ជំនួសឱ្យសរសេរ query ដោយផ្ទាល់ (ដែលងាយប្រថុយប្រថាន) យើងប្រើ parameter ដើម្បីធានាថាតម្លៃដែលបញ្ចូលមកត្រូវបានចាត់ទុកជាទិន្នន័យធម្មតា មិនមែនជាផ្នែកនៃ SQL command ទេ។
                        // កែសម្រួលលុបសញ្ញា ' ចេញពី Parameter
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count == 1)
                        {
                            MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Dashboard dashboard = new Dashboard();
                            dashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            // បន្ថែមសារប្រាប់ពេល Login បរាជ័យ
                            MessageBox.Show("Wrong Password or Username", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // បន្ថែម catch block ដើម្បីចាប់ Error ពេលមានបញ្ហា Connection
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}