using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using SD = System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirportBaggage
{
    public partial class airport : Form
    {
        public airport()
        {
            InitializeComponent();
        }
        public MySqlConnection conn = null;
        public MySqlDataAdapter adapter = null;
        public MySqlCommand cmd;
        public SD.DataSet dataSet = null;
        public MySqlCommandBuilder mysqlBuilder = null;
        void Podkluchenie(string queryString)
        {
            try
            {
                MySqlConnection conn = DBUtils.GetDBConnection();
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(queryString, conn);
                SD.DataTable dataTable = new SD.DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string script = "INSERT INTO `mydb`.`Аэропорт` (`id_Аэропорт`, `Страна`, `Город`) VALUES('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "')";
            Podkluchenie(script);
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            string nametable = "SELECT * FROM `mydb`.`Аэропорт`;";
            Podkluchenie(nametable);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Хотите ли вы изменить эту строку?", "Редактирование", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string script = "UPDATE `mydb`.`Аэропорт` SET `Страна` = '" + textBox2.Text + "', `Город` = '" + textBox3.Text + "' WHERE (`id_Аэропорт` = " + textBox1.Text + ")";
                Podkluchenie(script);
                string nametable = "SELECT * FROM `mydb`.`Аэропорт`;";
                Podkluchenie(nametable);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nametable = "SELECT * FROM `mydb`.`Аэропорт`;";
            Podkluchenie(nametable);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Хотите ли вы удалить эту строку?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string script = " DELETE FROM `Аэропорт` WHERE (`id_Аэропорт` = " + textBox1.Text + ")";
                Podkluchenie(script);
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                string nametable = "SELECT * FROM `mydb`.`Аэропорт`;";
                Podkluchenie(nametable);
            }
        }
    }
}
