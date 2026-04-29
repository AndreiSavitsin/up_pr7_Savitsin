using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace up_pr7_Savitsin
{
    public partial class Form2 : Form
    {
        string fileName = "records.txt";
        public Form2()
        {
            InitializeComponent();

            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].Name = "Имя";
            dataGridView1.Columns[1].Name = "Ходы";
            dataGridView1.Columns[2].Name = "Размер поля";

            this.Controls.Add(dataGridView1);

            LoadRecords();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            string size = (string)comboBoxSize.SelectedItem;

            if (name != "" && size != "")
            {
                Form1 form1 = new Form1(name, size);
                form1.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Нельзя оставлять поля пустыми", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecords()
        {
            dataGridView1.Rows.Clear();

            if (File.Exists(fileName))
            {
                List<string[]> records = new List<string[]>();
                string[] lines = File.ReadAllLines(fileName);

                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 3)
                    {
                        records.Add(parts);
                    }
                }

                foreach (string[] rec in records)
                {
                    dataGridView1.Rows.Add(rec[0], rec[1], rec[2]);
                }
            }
        }
    }
}
