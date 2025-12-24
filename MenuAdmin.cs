using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test2
{
    public partial class MenuAdmin : Form
    {
        DataTable DataTable = new DataTable();
        private int _productId;

        public MenuAdmin()
        {
            InitializeComponent();

            comboBox1.Items.Add("date");
            comboBox1.Items.Add("price");
            comboBox1.Items.Add("name");
            LoadDate();
            role(cmbRole);
        }

        public static class LL
        {
             public static string conn = "server=cfif31.ru; port=3306; username=ISPr25-21_NeshinaPV; password=ISPr25-21_NeshinaPV; database=ISPr25-21_NeshinaPV_DiplomTest1";

        }

        private void LoadDate()
        {
            using (var conn = new MySqlConnection(LL.conn))
            {
                var query = @"
            SELECT p.Name, p.Quantity, p.idProducts, p.date, p.Price, p.Time, p.Phone, r.name AS RoleName 
            FROM Products p 
            LEFT JOIN roles r ON p.Role = r.idroles";
                DataTable.Clear();
                new MySqlDataAdapter(query, conn).Fill(DataTable);
                Sorting(); // Теперь он будет работать с заполненной dataTable
            }
            Sorting();
        }

        private void MenuAdmin_Load(object sender, EventArgs e)
        {
           
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Sorting()
        {
            var view = new DataView(DataTable);
            string sort = "idProducts asc";
            string select = comboBox1.SelectedItem?.ToString();
            if (select == "date")
                sort = "Date asc";
            else if (select == "price")
                sort = "Price desc";
            view.Sort = sort;
            dataGridView1.DataSource = view;
        }

        private void role(ComboBox cb)
        {
            using (var conn = new MySqlConnection(LL.conn))
            {
                var dt = new DataTable();
                new MySqlDataAdapter("select idroles, name from roles", conn).Fill(dt);
                cb.DisplayMember = "name";      // То, что видит пользователь
                cb.ValueMember = "idroles";     // То, что получаете через SelectedValue
                cb.DataSource = dt;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (var conn = new MySqlConnection(LL.conn))
            {
                conn.Open();
                var cmd = new MySqlCommand(@"
                INSERT INTO Products (Name, Quantity, Price, date, Time, Phone, Role) 
                VALUES (@name, @qty, @price, @date, @time, @phone, @role)", conn);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date);
                cmd.Parameters.AddWithValue("@time", dtpTime.Value);
                cmd.Parameters.AddWithValue("@phone", long.Parse(txtPhone.Text));
                cmd.Parameters.AddWithValue("@role", cmbRole.SelectedValue);

                cmd.ExecuteNonQuery();
            }
            LoadDate();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            var id = (int)dataGridView1.CurrentRow.Cells["idProducts"].Value;
            if (MessageBox.Show("Удалить запись?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            using (var conn = new MySqlConnection(LL.conn))
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM Products WHERE idProducts = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            LoadDate(); // Обновляем таблицу
        }


        private void LoadData()
        {
            using (var conn = new MySqlConnection(LL.conn))
            {
                var cmd = new MySqlCommand("SELECT * FROM Products WHERE idProducts = @id", conn);
                cmd.Parameters.AddWithValue("@id", _productId);
                conn.Open();
                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtName.Text = reader["Name"].ToString();
                    txtQuantity.Text = reader["Quantity"].ToString();
                    txtPrice.Text = reader["Price"].ToString();
                    dtpDate.Value = reader.GetDateTime("date");
                    dtpTime.Value = reader.GetDateTime("Time");
                    txtPhone.Text = reader["Phone"].ToString();
                    cmbRole.SelectedValue = reader["Role"];
                }
                reader.Close();
            }
        }

      
        private void button2_Click(object sender, EventArgs e)
        {
            using (var conn = new MySqlConnection(LL.conn))
            {
                conn.Open();
                var cmd = new MySqlCommand(@"
                UPDATE Products 
                SET Name = @name, Quantity = @qty, Price = @price, date = @date, Time = @time, Phone = @phone, Role = @role 
                WHERE idProducts = @id", conn);

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date);
                cmd.Parameters.AddWithValue("@time", dtpTime.Value);
                cmd.Parameters.AddWithValue("@phone", long.Parse(txtPhone.Text));
                cmd.Parameters.AddWithValue("@role", cmbRole.SelectedValue);
                cmd.Parameters.AddWithValue("@id", _productId);

                cmd.ExecuteNonQuery();
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                _productId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["idProducts"].Value);
                // Опционально: заполнить поля формы для удобства (но не обязательно)
            }
        }
    }
}
