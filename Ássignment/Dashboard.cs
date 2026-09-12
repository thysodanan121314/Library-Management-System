using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Ássignment
{
    public partial class Dashboard : Form
    {
        private string connectionString = @"Server=DESKTOP-IMOMHKM\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;";

        public Dashboard()
        {
            InitializeComponent();
            LoadBooksData(); // ហៅ Load ទិន្នន័យពេលបើក Dashboard
            LoadMemberData();
            LoadDashboardStatistics();
            panelDashboard.Visible = true;
            panelBook.Visible = false;
            panelMember.Visible = false;
            panelBorrowReturn.Visible = false;
            panelDashboard.BringToFront(); // នាំ Dashboard មកខាងលើគេ
        }

        public void LoadDashboardStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Total Books (រាប់ចំនួនសៀវភៅសរុប)
                    string queryBooks = "SELECT COUNT(*) FROM Books";
                    using (SqlCommand cmd = new SqlCommand(queryBooks, conn))
                    {
                        lblTotalBooks.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 2. Total Members (រាប់ចំនួនសមាជិកសរុប)
                    string queryMembers = "SELECT COUNT(*) FROM Members";
                    using (SqlCommand cmd = new SqlCommand(queryMembers, conn))
                    {
                        lblTotalMembers.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 3. Book Type (រាប់ចំនួនប្រភេទសៀវភៅផ្សេងៗគ្នា)
                    string queryBookType = "SELECT COUNT(DISTINCT BookType) FROM Books";
                    using (SqlCommand cmd = new SqlCommand(queryBookType, conn))
                    {
                        lblBookType.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 4. Currently Borrowed (រាប់ចំនួនសៀវភៅដែលកំពុងខ្ចីមិនទាន់សង status = 'Issued')
                    string queryBorrowed = "SELECT COUNT(*) FROM IssueBooks WHERE Status = 'Issued'";
                    using (SqlCommand cmd = new SqlCommand(queryBorrowed, conn))
                    {
                        lblCurrentlyBorrowed.Text = cmd.ExecuteScalar().ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        //Book Path
        public void LoadBooksData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT BookID, Title, Author, BookType, Quantity, Status FROM Books";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {  //DataTable dt — ជា object សម្រាប់ផ្ទុកទិន្នន័យក្នុង memory ដូចជាតារាង Excel មួយ (មានជួរដេក columns ដូច Database)
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // បង្កើត Column ដោយស្វ័យប្រវត្តិ តាម SQL Table
                        dgvBooks.AutoGenerateColumns = true;
                        dgvBooks.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      
        private void btnAddBook_Click_1(object sender, EventArgs e)
        {
            AddBookForm addBook = new AddBookForm();

            // បើក Form ជា Pop-up បើ Save រួចរាល់ វានឹង Reload DataGridView ដោយស្វ័យប្រវត្តិ
            if (addBook.ShowDialog() == DialogResult.OK)
            {
                LoadBooksData();
            }
        }

        private void btnDeleteBook_Click_1(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["BookID"].Value);
                string bookTitle = dgvBooks.SelectedRows[0].Cells["Title"].Value.ToString();

                DialogResult result = MessageBox.Show($"តើអ្នកពិតជាចង់លុបសៀវភៅ \"{bookTitle}\" នេះមែនទេ?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            string query = "DELETE FROM Books WHERE BookID = @BookID";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@BookID", bookId);
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("លុបទិន្នន័យបានជោគជ័យ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadBooksData(); // Refresh DataGridView ឡើងវិញ
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("សូមជ្រើសរើសសៀវភៅមួយក្នុងតារាងជាមុនសិន!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditBook_Click_1(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                // ទាញយកទិន្នន័យពី Row ដែលបាន Select
                int bookId = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["BookID"].Value);
                string title = dgvBooks.SelectedRows[0].Cells["Title"].Value.ToString();
                string author = dgvBooks.SelectedRows[0].Cells["Author"].Value.ToString();
                string bookType = dgvBooks.SelectedRows[0].Cells["BookType"].Value.ToString();
                int quantity = Convert.ToInt32(dgvBooks.SelectedRows[0].Cells["Quantity"].Value);
                string status = dgvBooks.SelectedRows[0].Cells["Status"].Value.ToString();

                // បើក Form Edit ដោយបោះទិន្នន័យទៅជាមួយ
                AddBookForm editForm = new AddBookForm(bookId, title, author, bookType, quantity, status);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadBooksData(); // Refresh DataGridView ក្រោយ UPDATE រួច
                }
            }
            else
            {
                MessageBox.Show("សូមជ្រើសរើសសៀវភៅមួយក្នុងតារាងដើម្បីកែប្រែ!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        


        
        //Member Path
        public void LoadMemberData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT MemberId, FullName, Gender, Phone, Email FROM Members";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {  //DataTable dt — ជា object សម្រាប់ផ្ទុកទិន្នន័យក្នុង memory ដូចជាតារាង Excel មួយ (មានជួរដេក columns ដូច Database)
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // បង្កើត Column ដោយស្វ័យប្រវត្តិ តាម SQL Table
                        dgvMembers.AutoGenerateColumns = true;
                        dgvMembers.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAddMember_Click_1(object sender, EventArgs e)
        {

            AddMemberForm addMember = new AddMemberForm();
            if (addMember.ShowDialog() == DialogResult.OK)
            {
                LoadMemberData();
            }
        }

        private void btnEditMember_Click_1(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                // ទាញយកទិន្នន័យពី Row ដែលបាន Select
                int memberId = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["MemberId"].Value);
                string fullName = dgvMembers.SelectedRows[0].Cells["FullName"].Value.ToString();
                string gender = dgvMembers.SelectedRows[0].Cells["Gender"].Value.ToString();
                string phone = dgvMembers.SelectedRows[0].Cells["Phone"].Value.ToString();
                string email = dgvMembers.SelectedRows[0].Cells["Email"].Value.ToString();

                // បើក Form Edit ដោយបោះទិន្នន័យទៅជាមួយ
                AddMemberForm editForm = new AddMemberForm(memberId, fullName, gender, phone, email);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadMemberData(); // Refresh DataGridView ក្រោយ UPDATE រួច
                }
            }
            else
            {
                MessageBox.Show("សូមជ្រើសរើសសៀវភៅមួយក្នុងតារាងដើម្បីកែប្រែ!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnDeleteMember_Click_1(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                int memberId = Convert.ToInt32(dgvMembers.SelectedRows[0].Cells["MemberId"].Value);
                string memberName = dgvMembers.SelectedRows[0].Cells["FullName"].Value.ToString();

                DialogResult result = MessageBox.Show($"តើអ្នកពិតជាចង់លុបសមាជិក \"{memberName}\" មែនទេ?",
                                                    "Confirm Delete",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            conn.Open();
                            string query = "DELETE FROM Members WHERE MemberId = @MemberId";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@MemberId", memberId);
                                cmd.ExecuteNonQuery();

                                MessageBox.Show("លុបទិន្នន័យបានជោគជ័យ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadMemberData(); // Refresh DataGridView
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error deleting member: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("សូមជ្រើសរើសសមាជិកម្នាក់ក្នុងតារាងជាមុនសិន!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }




        ///Borrow Path
        private void btnAddIssueBook_Click(object sender, EventArgs e)
        {
            BorrowForm_ newIssue = new BorrowForm_();
            newIssue.Show();
        }

        // Method Load ទិន្
        public void LoadBorrowData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT i.IssueID, m.FullName AS MemberName, b.Title AS BookTitle, 
                                    i.IssueDate, i.ReturnDate, i.ActualReturnDate, i.Status 
                             FROM IssueBooks i
                             JOIN Members m ON i.MemberID = m.MemberID
                             JOIN Books b ON i.BookID = b.BookID";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvBorrow.AutoGenerateColumns = true;
                        dgvBorrow.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading borrow data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            if (dgvBorrow.SelectedRows.Count > 0)
            {
                int issueId = Convert.ToInt32(dgvBorrow.SelectedRows[0].Cells["IssueID"].Value);
                string currentStatus = dgvBorrow.SelectedRows[0].Cells["Status"].Value.ToString();

                if (currentStatus == "Returned")
                {
                    MessageBox.Show("សៀវភៅនេះត្រូវបានសងរួចរាល់ហើយ!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show("តើអ្នកពិតជាចង់កំណត់សៀវភៅនេះថាបានសងរួចរាល់មែនទេ?", "Confirm Return", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlTransaction transaction = conn.BeginTransaction();

                        try
                        {
                            // Update Status ក្នុង IssueBooks ទៅជា Returned
                            string updateIssueQuery = @"UPDATE IssueBooks 
                                                SET Status = 'Returned', ActualReturnDate = GETDATE() 
                                                WHERE IssueID = @IssueID";
                            using (SqlCommand cmd = new SqlCommand(updateIssueQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@IssueID", issueId);
                                cmd.ExecuteNonQuery();
                            }

                            // Update Status របស់សៀវភៅក្នុង Books ទៅជា Available វិញ
                            string updateBookQuery = @"UPDATE Books 
                                               SET Status = 'Available' 
                                               WHERE BookID = (SELECT BookID FROM IssueBooks WHERE IssueID = @IssueID)";
                            using (SqlCommand cmd = new SqlCommand(updateBookQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@IssueID", issueId);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("ការសងសៀវភៅបានជោគជ័យ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadBorrowData(); // Refresh DataGridView
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("សូមជ្រើសរើសជួរទិន្នន័យនៃការខ្ចីក្នុងតារាងជាមុនសិន!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }






        //seracher filter clear For Book Management
        public void SearchAndFilterBooks()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // កូដ Query មូលដ្ឋាន
                    string query = "SELECT BookID, Title, Author, BookType, Quantity, Status FROM Books WHERE 1=1";

                    // បន្ថែមលក្ខខណ្ឌ Search ( Title ឬ Author )
                    if (!string.IsNullOrEmpty(txtSearchBook.Text.Trim()))
                    {
                        query += " AND (Title LIKE @search OR Author LIKE @search)";
                    }

                    // បន្ថែមលក្ខខណ្ឌ Filter តាម BookType
                    if (cmbFilterType.SelectedItem != null && cmbFilterType.SelectedItem.ToString() != "All")
                    {
                        query += " AND BookType = @bookType";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(txtSearchBook.Text.Trim()))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearchBook.Text.Trim() + "%");
                        }

                        if (cmbFilterType.SelectedItem != null && cmbFilterType.SelectedItem.ToString() != "All")
                        {
                            cmd.Parameters.AddWithValue("@bookType", cmbFilterType.SelectedItem.ToString());
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvBooks.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadBookTypesToCombo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DISTINCT BookType FROM Books";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        cmbFilterType.Items.Clear();
                        cmbFilterType.Items.Add("All"); // ជម្រើសសម្រាប់បង្ហាញទាំងអស់

                        while (reader.Read())
                        {
                            cmbFilterType.Items.Add(reader["BookType"].ToString());
                        }

                        cmbFilterType.SelectedIndex = 0; // ជ្រើសរើស "All" ជា Default
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading book types: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchBook_Click(object sender, EventArgs e)
        {
            SearchAndFilterBooks();
        }

        private void cmbFilterType_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            SearchAndFilterBooks();
        }

        private void btnClearBook_Click_1(object sender, EventArgs e)
        {
            txtSearchBook.Clear();
            if (cmbFilterType.Items.Count > 0)
            {
                cmbFilterType.SelectedIndex = 0; // ជ្រើសរើស "All" វិញ
            }
            LoadBooksData(); // Dynamic Reload តារាងដើម
        }






        //Serach and Filter for Borrow and return Management
        private void SearchBorrowData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL Join ដើម្បីទាញឈ្មោះ Member និង Title Book មកស្វែងរក
                    string query = @"SELECT ib.IssueID, 
                                    m.FullName AS MemberName, 
                                    b.Title AS BookTitle, 
                                    ib.IssueDate, 
                                    ib.ReturnDate, 
                                    ib.ActualReturnDate, 
                                    ib.Status 
                             FROM IssueBooks ib
                             INNER JOIN Members m ON ib.MemberID = m.MemberID
                             INNER JOIN Books b ON ib.BookID = b.BookID
                             WHERE m.FullName LIKE @search 
                                OR b.Title LIKE @search 
                                OR CAST(ib.IssueID AS VARCHAR) LIKE @search";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + txtSearchBorrow.Text.Trim() + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvBorrow.DataSource = dt; // បង្ហាញក្នុង DataGridView
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching borrow records: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchBorrow_Click_1(object sender, EventArgs e)
        {
            SearchBorrowData();
        }

        private void btnClearBorrow_Click_1(object sender, EventArgs e)
        {
            txtSearchBorrow.Clear();
        }

        //serach and filter for Member Management
        private void SearchMemberData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT MemberID, FullName, Gender, Phone, Email, CreatedDate 
                            FROM Members 
                            WHERE FullName LIKE @search 
                               OR Phone LIKE @search 
                               OR Email LIKE @search";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + txtSearchMember.Text.Trim() + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvMembers.DataSource = dt; // បង្ហាញទិន្នន័យក្នុង DataGridView របស់ Member
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearchMember_Click_1(object sender, EventArgs e)
        {
            SearchMemberData();
        }

        private void btnClearMember_Click_1(object sender, EventArgs e)
        {
            txtSearchMember.Clear();
            LoadMemberData(); // Re-load ទិន្នន័យ Member ដើមទាំងអស់មកវិញ
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to exit the application?",
        "Confirm Exit",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            // ប្រសិនបើ User ចុច Yes នោះប្រព័ន្ធនឹងបិទ 프로세សទាំងអស់ភ្លាមៗ
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }






        private void button11_Click(object sender, EventArgs e)
        {
            panelBorrowReturn.Visible = true;
            panelMember.Visible = false;
            panelBook.Visible = false;
            panelDashboard.Visible = false;
            panelBorrowReturn.BringToFront();

            LoadBorrowData();
        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            panelDashboard.Visible = true;
            panelBook.Visible = false;
            panelMember.Visible = false;
            panelBorrowReturn.Visible = false;
            panelDashboard.BringToFront(); // នាំ Dashboard មកខាងលើគេ
            //LoadDashboardStatistics();
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            panelMember.Visible = true;
            panelBook.Visible = false;
            panelDashboard.Visible = false;
            panelBorrowReturn.Visible = false;
            panelMember.BringToFront();
            LoadMemberData();
        }

        private void btnBook_Click_1(object sender, EventArgs e)
        {
            panelBook.Visible = true;
            panelMember.Visible = false;
            panelDashboard.Visible = false;
            panelBorrowReturn.Visible = false;
            panelBook.BringToFront();
            LoadBookTypesToCombo();  // ✅ បន្ថែម​ត្រង់​នេះ — បំពេញ ComboBox ជាមុន
            LoadBooksData();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}

