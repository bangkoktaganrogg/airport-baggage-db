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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AirportBaggage
{
    public partial class function : Form
    {
        public function()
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
        private void button1_Click(object sender, EventArgs e)
        {
            string nametable = "SELECT Фамилия, Имя, Отчество, Телефон, Паспорт from Пассажир join Багаж on Багаж.id_пассажир = Пассажир.id_пассажир where id_Багаж = ('" + textBox1.Text + "') ";
            Podkluchenie(nametable);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string nametable = "SELECT * FROM `Багаж` WHERE `Дата вылета` BETWEEN ('" + textBox1.Text + "') and ('" + textBox2.Text + "')  ";
            Podkluchenie(nametable);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string nametable = "SELECT Тип_упаковки, Вес, case when (Вес > 23) and (Тип_упаковки = 'чехол') then 5800 when (Вес > 23) and (Тип_упаковки = 'пленка') then 5300 when (Вес <= 23) and (Тип_упаковки = 'чехол') then 3400 else 2900 end as Стоимость from Данные join Багаж on Багаж.id_Багаж = Данные.id_Багаж where Багаж.id_Багаж = ('" + textBox1.Text + "') ";
            Podkluchenie(nametable);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string nametable = "SELECT * from Аэропорт where id_Аэропорт = ('" + textBox1.Text + "') ";
            Podkluchenie(nametable);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string nametable = "SELECT Фамилия, Имя, Отчество, Телефон, Паспорт from Пассажир join Багаж on Багаж.id_пассажир = Пассажир.id_пассажир where id_аэропорт_вылет = ('" + textBox1.Text + "') ";
            Podkluchenie(nametable);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string nametable = "SELECT Пассажир.id_пассажир, Фамилия, Имя, Отчество, Телефон, Паспорт from Пассажир join Багаж on Багаж.id_пассажир = Пассажир.id_пассажир where id_аэропорт_прилет = ('" + textBox1.Text + "') ";
            Podkluchenie(nametable);
        }
    }
}
