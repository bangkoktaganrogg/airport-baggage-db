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
    public partial class info_luggage : Form
    {
        public info_luggage()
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

            string nametable = "SELECT *, case when (Вес > 23) and (Тип_упаковки = 'чехол') then 5800 when (Вес > 23) and (Тип_упаковки = 'пленка') then 5300 when (Вес <= 23) and (Тип_упаковки = 'чехол') then 3400 else 2900 end as Стоимость from `mydb`.`Данные`";
            Podkluchenie(nametable);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string script = "INSERT INTO `mydb`.`Данные` (`id_Багаж`, `Тип_упаковки`, `Вес`) VALUES('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "')";
            Podkluchenie(script);
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            string nametable = "SELECT * FROM `mydb`.`Данные`;";
            Podkluchenie(nametable);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Хотите ли вы изменить эту строку?", "Редактирование", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string script = "UPDATE `mydb`.`Данные` SET `Тип_упаковки`= '" + textBox2.Text + "', `Вес` = '" + textBox3.Text + "' WHERE (`id_Багаж` = " + textBox1.Text + ")";
                Podkluchenie(script);
                string nametable = "SELECT * FROM `mydb`.`Данные`;";
                Podkluchenie(nametable);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Хотите ли вы удалить эту строку?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string script = " DELETE FROM `Данные` WHERE (`id_Багаж` = " + textBox1.Text + ")";
                Podkluchenie(script);
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                string nametable = "SELECT * FROM `mydb`.`Данные`;";
                Podkluchenie(nametable);
            }
        }
    }
}
