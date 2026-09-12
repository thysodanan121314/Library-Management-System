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
    public partial class BorrowForm_ : Form
    {
        private string connectionString = @"Server=DESKTOP-IMOMHKM\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;";

        public BorrowForm_()
        {
            InitializeComponent();
            LoadMembersCombo();
            LoadBooksCombo();
        }

        private void LoadMembersCombo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT MemberID, FullName FROM Members", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbMember.DataSource = dt;
                cmbMember.DisplayMember = "FullName";
                cmbMember.ValueMember = "MemberID";
            }
        }

        private void LoadBooksCombo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // ជ្រើសរើសតែសៀវភៅណាដែល Available ប៉ុណ្ណោះ
                SqlDataAdapter da = new SqlDataAdapter("SELECT BookID, Title FROM Books WHERE Status = 'Available'", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbBook.DataSource = dt;
                cmbBook.DisplayMember = "Title";
                cmbBook.ValueMember = "BookID";
            }
        }

        private void btnSaveBorrow_Click(object sender, EventArgs e)
        {
            if (cmbMember.SelectedValue == null || cmbBook.SelectedValue == null)
            {
                MessageBox.Show("សូមជ្រើសរើស សមាជិក និង សៀវភៅ!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int memberId = Convert.ToInt32(cmbMember.SelectedValue);
            int bookId = Convert.ToInt32(cmbBook.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                //Transaction សំខាន់​ណាស់​ត្រង់​នេះ — វា​ធានា​ថា​ប្រតិបត្តិការ​ទាំង ២ (insert + update ខាង​ក្រោម) ត្រូវ​តែ​ជោគជ័យ​ទាំងអស់​ ឬ​ បរាជ័យ​ទាំងអស់​ (all-or-nothing)។ បើ​ចន្លោះ​ណា​មួយ​error នោះ​ទាំង​អស់​នឹង​ត្រូវ​បញ្ច្រាស​វិញ (rollback) ដើម្បី​ការពារ​ទិន្នន័យ​មិន​ត្រូវគ្នា (ឧ. insert ជោគជ័យ ប៉ុន្តែ update ស្ថានភាព​សៀវភៅ​បរាជ័យ → ទិន្នន័យ​នឹង​ខុស)។
                try
                {
                    // ១. បញ្ចូលកំណត់ត្រាខ្ចីក្នុង Table IssueBooks
                    string issueQuery = @"INSERT INTO IssueBooks (MemberID, BookID, IssueDate, ReturnDate, Status) 
                                         VALUES (@MemberID, @BookID, @IssueDate, @ReturnDate, 'Issued')";
                    using (SqlCommand cmd = new SqlCommand(issueQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", memberId);
                        cmd.Parameters.AddWithValue("@BookID", bookId);
                        cmd.Parameters.AddWithValue("@IssueDate", dtpIssue.Value);
                        cmd.Parameters.AddWithValue("@ReturnDate", dtpReturn.Value);
                        cmd.ExecuteNonQuery();
                    }

                    // ២. កែប្រែ Status សៀវភៅទៅជា 'Out of Stock' ក្នុង Table Books
                    string updateBookQuery = "UPDATE Books SET Status = 'Out of Stock' WHERE BookID = @BookID";
                    using (SqlCommand cmd = new SqlCommand(updateBookQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@BookID", bookId);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("ដំណើរការខ្ចីសៀវភៅបានជោគជ័យ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
