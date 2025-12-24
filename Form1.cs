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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //string login = textBox1.Text;
            //string password = textBox2.Text;
            //using (var connection = new MySqlConnection("server=cfif31.ru; port = 3306; username = ISPr25-21_NeshinaPV; password = ISPr25-21_NeshinaPV; database = ISPr25-21_NeshinaPV_DiplomTest1"))
            //{
            //    connection.Open();
            //    string query = "SELECT * FROM Authorization WHERE Login = @login AND Password = @password";
            //    using (var command = new MySqlCommand(query, connection))
            //    {
            //        command.Parameters.AddWithValue("@login", login);
            //        command.Parameters.AddWithValue("@password", password);
            //        using (var reader = command.ExecuteReader())
            //        {
            //            if (reader.Read())
            //            {
            //                MenuAdmin menuAdmin = new MenuAdmin();
            //                menuAdmin.Show();
            //                this.Hide();
            //            }
            //            else
            //            {
            //                MessageBox.Show("Неверный логин или пароль.");
            //            }
            //        }
            //    }
            //}


            //string login = textBox1.Text;
            //string password = textBox2.Text;
            //using (var connection = new MySqlConnection("server=cfif31.ru; port=3306; username=ISPr25-21_NeshinaPV; password=ISPr25-21_NeshinaPV; database=ISPr25-21_NeshinaPV_DiplomTest1"))
            //{
            //    connection.Open();
            //    string query = "select * from Authorization where Login = @login and Password = @password";
            //    using (var cmd = new MySqlCommand(query, connection))
            //    {
            //        cmd.Parameters.AddWithValue("login", login);
            //        cmd.Parameters.AddWithValue("password", password);
            //        using (var reader = cmd.ExecuteReader())
            //        {
            //            if (reader.Read())
            //            {
            //                MenuAdmin menuAdmin = new MenuAdmin();
            //                menuAdmin.Show();


            //            }
            //            else {
            //                MessageBox.Show("iwsjiwj");

            //            }
            //        }
            //    }

            //}

            //string login = textBox1.Text;
            //string pass = textBox2.Text;
            //using (var connection = new MySqlConnection("server=cfif31.ru; port=3306; username=ISPr25-21_NeshinaPV; password=ISPr25-21_NeshinaPV; database=ISPr25-21_NeshinaPV_DiplomTest1"))
            //{
            //    connection.Open();
            //    string query = "select * from Authorization where @login = Login and @pass = Password";
            //    using (var cmd = new MySqlCommand(query, connection))
            //    {
            //        cmd.Parameters.AddWithValue("login", login); 
            //        cmd.Parameters.AddWithValue ("pass", pass);
            //        using (var reader = cmd.ExecuteReader()) {
            //            if (reader.Read())
            //            {
            //                MenuAdmin menuAdmin = new MenuAdmin();
            //                menuAdmin.Show();
            //                this.Hide();
            //            }
            //        }
            //    }
            //}


            //"server=cfif31.ru; port=3306; username=ISPr25-21_NeshinaPV; password=ISPr25-21_NeshinaPV; database=ISPr25-21_NeshinaPV_DiplomTest1"

            string login = textBox1.Text;   
            string password = textBox2.Text;
            using (var connection = new MySqlConnection("server=cfif31.ru; port=3306; username=ISPr25-21_NeshinaPV; password=ISPr25-21_NeshinaPV; database=ISPr25-21_NeshinaPV_DiplomTest1"))
            {
                connection.Open();
                string query = "select * from Authorization where @login=Login and @pass=Password";
                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("login", login);
                    cmd.Parameters.AddWithValue("pass", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MenuAdmin menuAdmin = new MenuAdmin();
                            menuAdmin.Show();
                        }
                    }
                }
            }
        }
    }
}
