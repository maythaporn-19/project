using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace jayBigApp
{
    public partial class Form1 : Form
    {
        private readonly string connString = "Data Source=db/database.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CheckAndCreateDatabase();
                LoadUserData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error โหลดฟอร์ม: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckAndCreateDatabase()
        {
            try
            {
                const string dbPath = "db/database.db";
                Directory.CreateDirectory(Path.GetDirectoryName(dbPath) ?? string.Empty);

                if (!File.Exists(dbPath))
                {
                    SQLiteConnection.CreateFile(dbPath);
                    using var conn = new SQLiteConnection(connString);
                    conn.Open();

                    const string createTableSQL = """
                        CREATE TABLE userData (
                            userId INTEGER PRIMARY KEY AUTOINCREMENT,
                            username TEXT NOT NULL,
                            password TEXT NOT NULL,
                            name TEXT,
                            lastname TEXT,
                            email TEXT UNIQUE
                        )
                        """;

                    const string sampleDataSQL = """
                        INSERT INTO userData (username, password, name, lastname, email) 
                        VALUES ('john', '123', 'John', 'Smith', 'john.smith@email.com')
                        """;

                    using var cmd = new SQLiteCommand(createTableSQL, conn);
                    cmd.ExecuteNonQuery();

                    using var cmd2 = new SQLiteCommand(sampleDataSQL, conn);
                    cmd2.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error สร้างฐานข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void addUserBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usernameTxtb.Text) || string.IsNullOrWhiteSpace(passwordTxtb.Text))
                {
                    MessageBox.Show("กรุณากรอก username และ password", "ข้อมูลไม่ครบ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                const string addSQL = """
                    INSERT INTO userData (username, password, name, lastname, email) 
                    VALUES (@username, @password, @name, @lastname, @email)
                    """;

                using var conn = new SQLiteConnection(connString);
                conn.Open();
                using var cmd = new SQLiteCommand(addSQL, conn);

                cmd.Parameters.AddWithValue("@username", usernameTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@password", passwordTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@name", nameTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@lastname", lastnameTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@email", emailTxtb.Text.Trim());

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("เพิ่มข้อมูลผู้ใช้เรียบร้อย", "สำเร็จ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextBoxes();
                    LoadUserData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error เพิ่มข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearTextBoxes()
        {
            try
            {
                usernameTxtb.Clear();
                passwordTxtb.Clear();
                nameTxtb.Clear();
                lastnameTxtb.Clear();
                emailTxtb.Clear();
                usernameTxtb.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ล้างข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUserData()
        {
            try
            {
                const string loadSQL = "SELECT * FROM userData ORDER BY userId";
                using var conn = new SQLiteConnection(connString);
                using var adapter = new SQLiteDataAdapter(loadSQL, conn);

                var table = new DataTable();
                adapter.Fill(table);
                userdataGridv.DataSource = table;

                HideSensitiveColumns();
                userdataGridv.RowHeadersVisible = false;
                AutoSizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error โหลดข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HideSensitiveColumns()
        {
            if (userdataGridv.Columns["password"] != null)
                userdataGridv.Columns["password"].Visible = false;
            if (userdataGridv.Columns["userId"] != null)
                userdataGridv.Columns["userId"].Visible = false;
        }

        private void AutoSizeColumns()
        {
            foreach (DataGridViewColumn col in userdataGridv.Columns)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }

        private void updateUserBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (userdataGridv.CurrentRow == null || string.IsNullOrWhiteSpace(usernameTxtb.Text))
                {
                    MessageBox.Show("กรุณาเลือกแถวในตารางและกรอกข้อมูลที่ต้องการแก้ไข", "เลือกข้อมูล",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int userId = Convert.ToInt32(userdataGridv.CurrentRow.Cells["userId"].Value);
                const string updateSQL = """
                    UPDATE userData SET username=@username, password=@password, 
                    name=@name, lastname=@lastname, email=@email 
                    WHERE userId=@userId
                    """;

                using var conn = new SQLiteConnection(connString);
                conn.Open();
                using var cmd = new SQLiteCommand(updateSQL, conn);

                cmd.Parameters.AddWithValue("@username", usernameTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@password", passwordTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@name", nameTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@lastname", lastnameTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@email", emailTxtb.Text.Trim());
                cmd.Parameters.AddWithValue("@userId", userId);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("อัปเดตข้อมูลผู้ใช้เรียบร้อย", "สำเร็จ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextBoxes();
                    LoadUserData();
                }
                else
                {
                    MessageBox.Show("ไม่พบข้อมูลที่จะอัปเดต", "ไม่พบข้อมูล",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error อัปเดตข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void userdataGridv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = userdataGridv.Rows[e.RowIndex];
                usernameTxtb.Text = row.Cells["username"].Value?.ToString() ?? "";
                passwordTxtb.Text = row.Cells["password"].Value?.ToString() ?? "";
                nameTxtb.Text = row.Cells["name"].Value?.ToString() ?? "";
                lastnameTxtb.Text = row.Cells["lastname"].Value?.ToString() ?? "";
                emailTxtb.Text = row.Cells["email"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error คลิกตาราง: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void removeUserBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (userdataGridv.CurrentRow == null)
                {
                    MessageBox.Show("กรุณาเลือกแถวที่ต้องการลบ", "เลือกข้อมูล",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("คุณแน่ใจหรือไม่ที่จะลบข้อมูลผู้ใช้นี้?",
                    "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                int userId = Convert.ToInt32(userdataGridv.CurrentRow.Cells["userId"].Value);
                const string deleteSQL = "DELETE FROM userData WHERE userId = @userId";

                using var conn = new SQLiteConnection(connString);
                conn.Open();
                using var cmd = new SQLiteCommand(deleteSQL, conn);
                cmd.Parameters.AddWithValue("@userId", userId);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("ลบข้อมูลผู้ใช้เรียบร้อย", "สำเร็จ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTextBoxes();
                    LoadUserData();
                }
                else
                {
                    MessageBox.Show("ไม่พบข้อมูลที่จะลบ", "ไม่พบข้อมูล",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ลบข้อมูล: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void searchUserBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = usernameTxtb.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    LoadUserData();
                    return;
                }

                const string searchSQL = """
                    SELECT * FROM userData 
                    WHERE username LIKE @search OR name LIKE @search OR email LIKE @search 
                    ORDER BY userId
                    """;

                using var conn = new SQLiteConnection(connString);
                using var adapter = new SQLiteDataAdapter(searchSQL, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@search", $"%{searchTerm}%");

                var table = new DataTable();
                adapter.Fill(table);
                userdataGridv.DataSource = table;

                HideSensitiveColumns();
                userdataGridv.RowHeadersVisible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ค้นหา: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void showalluserBtn_Click(object sender, EventArgs e)
        {
            try
            {
                ClearTextBoxes();
                LoadUserData();
                MessageBox.Show("แสดงข้อมูลผู้ใช้ทั้งหมดเรียบร้อย", "สำเร็จ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error แสดงข้อมูลทั้งหมด: {ex.Message}", "ข้อผิดพลาด",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void userdataGridv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
