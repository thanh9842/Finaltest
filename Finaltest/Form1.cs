using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;


namespace Finaltest
{

    public partial class Form1 : Form
    {
        private string connString = @"Server=localhost;Database=Northwind;
                    User Id=sa;Password=sa123;TrustServerCertificate=True;";
        private DataTable dtEmployees;
        private int index = 0;
        private int count = 0;
        public Form1()
        {
            InitializeComponent();
            Name = "Form1";
            Text = "Form1";

            Load += Form1_Load;

            ResumeLayout(false);
            PerformLayout();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadEmployeeData();
        }
        // 載入員工主資料
        private void LoadEmployeeData()
        {
            using (SqlConnection cn = new SqlConnection(connString))
            {
                // 撈取需要的員工欄位（包含 Photo）
                string sql = @"SELECT EmployeeID, 
                                LastName, 
                                FirstName, 
                                Title, 
                                BirthDate, 
                                HireDate, 
                                Photo " +
                                "FROM Employees ORDER BY EmployeeID";
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                try
                {
                    da.Fill(dt);
                    dtEmployees = dt;
                    count = dtEmployees.Rows.Count;

                    if (count > 0)
                    {
                        index = 0;
                        ShowData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"資料載入失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        // 顯示目前指定的員工資料
        void ShowData()
        {
            if (dtEmployees == null || dtEmployees.Rows.Count == 0) return;

            DataRow row = dtEmployees.Rows[index];

            // 填入文字方塊
            txtEmployeeID.Text = row["EmployeeID"].ToString();
            txtLastName.Text = row["LastName"].ToString();
            txtFirstName.Text = row["FirstName"].ToString();
            txtTitle.Text = row["Title"].ToString();

            // 處理日期格式（只顯示年月日）
            txtBirth.Text = row["BirthDate"] != DBNull.Value ? Convert.ToDateTime(row["BirthDate"]).ToString("yyyy-MM-dd") : "";
            txtHD.Text = row["HireDate"] != DBNull.Value ? Convert.ToDateTime(row["HireDate"]).ToString("yyyy-MM-dd") : "";

            // 顯示筆數狀態
            lblShow.Text = $"記錄在第 {(index + 1)} 筆，共 {count} 筆";
            // 2. 處理照片顯示（解決 Northwind 內建 78 位元組 OLE 標頭問題）
            if (row["Photo"] != DBNull.Value)
            {
                byte[] photoBytes = (byte[])row["Photo"];
                try
                {
                    int offset = (photoBytes[0] == 21 && photoBytes[1] == 28) ? 78 : 0;
                    using (MemoryStream ms = new MemoryStream(photoBytes, offset, photoBytes.Length - offset))
                    {
                        picEmployee.Image = Image.FromStream(ms);
                    }
                }
                catch
                {
                    picEmployee.Image = null; // 解碼失敗則清空
                }
            }
            else
            {
                picEmployee.Image = null;
            }

            // 3. 連動載入目前員工負責的責任區
            int empId = Convert.ToInt32(row["EmployeeID"]);
            LoadEmployeeTerritories(empId);
        }
        // 載入該員工的責任區（連動下方橘色區塊）
        private void LoadEmployeeTerritories(int empId)
        {
            string sql = @"SELECT T.TerritoryID AS [責任區代碼],
                    T.TerritoryDescription AS [責任區名稱]
                   FROM EmployeeTerritories ET
                   INNER JOIN Territories T
                   ON ET.TerritoryID=T.TerritoryID
                   WHERE ET.EmployeeID=@EmpID";

            using (SqlConnection cn = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@EmpID", empId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvTerritories.DataSource = dt;
            }
        }
        #region
        private void btnFirst_Click(object sender, EventArgs e)// 按 [第一筆] 鈕 
        {
            index = 0; // 修正：第一筆直接設為 0
            ShowData();
        }

        private void btnPrev_Click(object sender, EventArgs e)// 按 [上一筆] 鈕 
        {
            index--;
            if (index < 0)
            {
                index = count - 1; // 循環回最後一筆
            }
            ShowData();
        }

        private void btnNext_Click(object sender, EventArgs e)// 按 [下一筆] 鈕 
        {
            index++;
            if (index >= count)
            {
                index = 0; // 循環回第一筆
            }
            ShowData();
        }

        private void btnLast_Click(object sender, EventArgs e)// 按 [最末筆] 鈕 
        {
            index = count - 1;
            ShowData();
        }

        #endregion

        // 1. 新增空白 
        private void btnNewBlank_Click(object sender, EventArgs e)
        {
            txtEmployeeID.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtTitle.Clear();
            txtBirth.Clear();
            txtHD.Clear();
            picEmployee.Image = null;
            lblShow.Text = "請輸入新員工資料...";
            txtLastName.Focus();
        }

        #region
        // 2. 新增存檔 
        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            string sql = @"INSERT INTO Employees (LastName, FirstName, Title, BirthDate, HireDate, Photo) 
                           VALUES (@LastName, @FirstName, @Title, @BirthDate, @HireDate, @Photo)";

            using (SqlConnection cn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text);

                // 處理日期格式防呆
                DateTime birthDate;
                if (DateTime.TryParse(txtBirth.Text, out birthDate)) cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                else cmd.Parameters.AddWithValue("@BirthDate", DBNull.Value);

                DateTime hireDate;
                if (DateTime.TryParse(txtHD.Text, out hireDate)) cmd.Parameters.AddWithValue("@HireDate", hireDate);
                else cmd.Parameters.AddWithValue("@HireDate", DBNull.Value);

                // 處理照片二進位制轉換
                if (picEmployee.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        picEmployee.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        cmd.Parameters.AddWithValue("@Photo", ms.ToArray());
                    }
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Photo", DBNull.Value);
                }

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("新員工資料新增成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeeData(); // 重新整理資料
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"新增失敗: {ex.Message}");
                }
            }
        }
        // 3. 更新現有資料 
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmployeeID.Text)) return;

            string sql = @"UPDATE Employees 
                           SET LastName = @LastName, FirstName = @FirstName, Title = @Title, 
                               BirthDate = @BirthDate, HireDate = @HireDate, Photo = @Photo 
                           WHERE EmployeeID = @EmployeeID";

            using (SqlConnection cn = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text);

                DateTime birthDate;
                if (DateTime.TryParse(txtBirth.Text, out birthDate)) cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                else cmd.Parameters.AddWithValue("@BirthDate", DBNull.Value);

                DateTime hireDate;
                if (DateTime.TryParse(txtHD.Text, out hireDate)) cmd.Parameters.AddWithValue("@HireDate", hireDate);
                else cmd.Parameters.AddWithValue("@HireDate", DBNull.Value);

                if (picEmployee.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        picEmployee.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        cmd.Parameters.AddWithValue("@Photo", ms.ToArray());
                    }
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Photo", DBNull.Value);
                }

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("員工資料更新成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeeData(); // 重新整理並停留在目前狀態
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"更新失敗: {ex.Message}");
                }
            }
        }
        #endregion

        #region --- 照片瀏覽與上傳按鈕 --- 

        // 點擊 [瀏覽...] 按鈕 
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "圖片檔案 (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picEmployee.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        // 點擊 [上傳] 按鈕：作業通常用來確認圖片已更新至視窗中（或直接呼叫更新/新增） 
        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (picEmployee.Image != null)
            {
                MessageBox.Show("照片已載入至預覽框，請點選「新增存檔」或「更新資料」寫入資料庫！", "提示");
            }
        }

        #endregion

        private void lblShow_Click(object sender, EventArgs e)
        {

        }

        private void dgvTerritories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
