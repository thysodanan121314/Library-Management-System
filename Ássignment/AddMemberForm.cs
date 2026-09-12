using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ássignment
{

    public partial class AddMemberForm : Form
    {
        private string connectionString = @"Server=DESKTOP-IMOMHKM\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;";
        public AddMemberForm()
        {
            InitializeComponent();
        }
        public AddMemberForm(int memberId, string fullName, string gender, string phone, string email)
        {
            InitializeComponent();

            editMemberId = memberId;
            isEditMode = true;

            // បញ្ចូលទិន្នន័យចាស់ចូល Controls
            txtName.Text = fullName;
            cmbGender.SelectedItem = gender;
            txtPhone.Text = phone;
            txtEmail.Text = email;

            btnSaveMember.Text = "UPDATE"; // ប្តូរអក្សរលើប៊ូតុង
            this.Text = "Edit Member";

        }
        private int editMemberId = 0;
        private bool isEditMode = false; //ជា flag (ទង់សញ្ញា) ប្រាប់ថា Form កំពុងស្ថិតក្នុងម៉ូដ Edit ឬអត់ (default = false, មានន័យថា Add)

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text.Trim()) || string.IsNullOrEmpty(txtPhone.Text.Trim()))
            {
                MessageBox.Show("សូមបញ្ចូល Name និង Phone ឱ្យបានគ្រប់!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "";

                    if (isEditMode)
                    {
                        // កូដ UPDATE
                        query = @"UPDATE Members 
                          SET FullName = @FullName, Gender = @Gender, Phone = @Phone, Email = @Email 
                          WHERE MemberID = @MemberID";
                    }
                    else
                    {
                        // កូដ INSERT ថ្មី
                        query = @"INSERT INTO Members (FullName, Gender, Phone, Email) 
                          VALUES (@FullName, @Gender, @Phone, @Email)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem?.ToString() ?? "Male");
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                        if (isEditMode)
                        {
                            cmd.Parameters.AddWithValue("@MemberID", editMemberId);
                        }

                        cmd.ExecuteNonQuery();
                        //pstring boolean iseditMode = true;
                        string msg = isEditMode ? "កែប្រែទិន្នន័យជោគជ័យ!" : "បន្ថែមសៀវភៅថ្មីជោគជ័យ!";
                        MessageBox.Show( msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
