using MySql.Data.MySqlClient;
using System.Data;
namespace thuc_hanh_8
{
    public partial class Form1 : Form
    {
        string connectionString = "Server=localhost;Database=quan_ly_sach;Uid=spring;Pwd=spring;";
        public Form1()
        {
            InitializeComponent();
        }
        private void FrmNhaXuatBan_Load(object sender, EventArgs e)
        {
            HienThiNXB();
        }

        private void HienThiNXB(string dieuKien = "")
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM nhaxuatban";
                if (!string.IsNullOrEmpty(dieuKien))
                    query += " WHERE tennxb LIKE @ten";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                if (!string.IsNullOrEmpty(dieuKien))
                    cmd.Parameters.AddWithValue("@ten", "%" + dieuKien + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvNXB.DataSource = dt;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO nhaxuatban (tenNXB, diachi) VALUES (@ten, @diachi)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@diachi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@ma", txtMa);
                cmd.ExecuteNonQuery();
                MessageBox.Show(" Thêm thành công!");
                HienThiNXB();
                XoaTrang();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa==null)
            {
                MessageBox.Show("Vui lòng chọn nhà xuất bản cần xóa!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM nhaxuatban WHERE nxb = @ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", txtMa);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa thành công!");
                HienThiNXB();
                XoaTrang();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
         

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE nhaxuatban SET tennxb = @ten, diachi = @diachi WHERE nxb = @ma";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ten", txtTen.Text);
                cmd.Parameters.AddWithValue("@diachi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@ma", txtMa);
                cmd.ExecuteNonQuery();
                MessageBox.Show(" Cập nhật thành công!");
                HienThiNXB();
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtTim.Clear();
            HienThiNXB();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            HienThiNXB(txtTim.Text);
        }

        private void dgvNXB_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int maNXB = Convert.ToInt32(dgvNXB.Rows[e.RowIndex].Cells["nxb"].Value);
                txtTen.Text = dgvNXB.Rows[e.RowIndex].Cells["tennxb"].Value.ToString();
                txtDiaChi.Text = dgvNXB.Rows[e.RowIndex].Cells["diachi"].Value.ToString();
            }
        }

        private void XoaTrang()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtDiaChi.Clear();
        }
    }
}
