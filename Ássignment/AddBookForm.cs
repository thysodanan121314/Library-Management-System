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
    public partial class AddBookForm : Form
    {
        private string connectionString = @"Server=DESKTOP-IMOMHKM\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;";
        public AddBookForm()
        {
            InitializeComponent();
        }
        public AddBookForm(int bookId, string title, string author, string bookType, int quantity, string status)
        {
            InitializeComponent();

            editBookId = bookId;
            isEditMode = true;

            // បញ្ចូលទិន្នន័យចាស់ចូល Controls
            txtTitle.Text = title;
            txtAuthor.Text = author;
            cmbBookType.SelectedItem = bookType;
            numQty.Value = quantity;
            cmbStatus.SelectedItem = status;

            btnSaveBook.Text = "UPDATE"; // ប្តូរអក្សរលើប៊ូតុង
            this.Text = "Edit Book";
        }
        private int editBookId = 0;
        private bool isEditMode = false; //ជា flag (ទង់សញ្ញា) ប្រាប់ថា Form កំពុងស្ថិតក្នុងម៉ូដ Edit ឬអត់ (default = false, មានន័យថា Add)

        // Constructor សម្រាប់កែប្រែ (Edit)
        private void btnSaveBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()) || string.IsNullOrEmpty(txtAuthor.Text.Trim()))
            {
                MessageBox.Show("សូមបញ្ចូល Title និង Author ឱ្យបានគ្រប់!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        query = @"UPDATE Books 
                          SET Title = @Title, Author = @Author, BookType = @BookType, Quantity = @Quantity, Status = @Status 
                          WHERE BookID = @BookID";
                    }
                    else
                    {
                        // កូដ INSERT ថ្មី
                        query = @"INSERT INTO Books (Title, Author, BookType, Quantity, Status) 
                          VALUES (@Title, @Author, @BookType, @Quantity, @Status)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                        cmd.Parameters.AddWithValue("@Author", txtAuthor.Text.Trim());
                        cmd.Parameters.AddWithValue("@BookType", cmbBookType.SelectedItem?.ToString() ?? "General");
                        cmd.Parameters.AddWithValue("@Quantity", (int)numQty.Value);
                        cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem?.ToString() ?? "Available");

                        if (isEditMode)
                        {
                            cmd.Parameters.AddWithValue("@BookID", editBookId);
                        }

                        cmd.ExecuteNonQuery();

                        string msg = isEditMode ? "កែប្រែទិន្នន័យជោគជ័យ!" : "បន្ថែមសៀវភៅថ្មីជោគជ័យ!";
                        MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
