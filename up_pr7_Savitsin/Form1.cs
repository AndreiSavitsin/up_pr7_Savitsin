using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace up_pr7_Savitsin
{
    public partial class Form1 : Form
    {
        Random random = new Random();
        List<string> icons = new List<string>();

        Label firstClicked = null;
        Label secondClicked = null;

        int movesCount = 0;
        string playerName;
        string gameSize;

        int rows, cols;
        TableLayoutPanel gameTable;

        public Form1(string name, string size)
        {
            InitializeComponent();

            playerName = name;
            gameSize = size;

            string[] sizes = size.Split('x');
            rows = int.Parse(sizes[0]);
            cols = int.Parse(sizes[1]);

            CreateGameTable();
        }
        private void CreateGameTable()
        {
            gameTable = new TableLayoutPanel();
            gameTable.BackColor = Color.CornflowerBlue;
            gameTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
            gameTable.ColumnCount = cols;
            gameTable.RowCount = rows;
            gameTable.Dock = DockStyle.Fill;

            for (int i = 0; i < cols; i++)
            {
                gameTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
            }

            for (int i = 0; i < rows; i++)
            {
                gameTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
            }

            this.Controls.Add(gameTable);

            int totalCards = rows * cols;
            int pairsCount = totalCards / 2;
            icons.Clear();

            string[] symbols = { "!", "N", ",", "k", "b", "v", "w", "z", "A", "B", "C", "D", "E", "F", "G", "H",
                "I", "J", "K", "L", "M", "O", "P", "R", "S", "T", "U", "X", "Y", "@", "#", "$" };

            for (int i = 0; i < pairsCount; i++)
            {
                string sym = symbols[i % symbols.Length];
                icons.Add(sym);
                icons.Add(sym);
            }

            for (int i = 0; i < icons.Count; i++)
            {
                int j = random.Next(icons.Count);
                string temp = icons[i];
                icons[i] = icons[j];
                icons[j] = temp;
            }

            int index = 0;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    Label lbl = new Label();
                    lbl.Text = icons[index];
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Webdings", 24, FontStyle.Bold);
                    lbl.BackColor = Color.CornflowerBlue;
                    lbl.ForeColor = lbl.BackColor; 
                    lbl.Dock = DockStyle.Fill;
                    lbl.Click += label1_Click;

                    gameTable.Controls.Add(lbl, col, row);
                    index++;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled == true)
                return;

            Label clickedLabel = sender as Label;

            if (clickedLabel != null)
            {
                if (clickedLabel.ForeColor == Color.Black)
                    return;

                if (firstClicked == null)
                {
                    firstClicked = clickedLabel;
                    firstClicked.ForeColor = Color.Black;
                    return;
                }

                if (secondClicked == null && clickedLabel != firstClicked)
                {
                    secondClicked = clickedLabel;
                    secondClicked.ForeColor = Color.Black;

                    movesCount++;

                    CheckForWinner();

                    if (firstClicked.Text == secondClicked.Text)
                    {
                        firstClicked = null;
                        secondClicked = null;
                        return;
                    }

                    timer1.Start();
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            firstClicked.ForeColor = firstClicked.BackColor;
            secondClicked.ForeColor = secondClicked.BackColor;

            firstClicked = null;
            secondClicked = null;
        }
        private void CheckForWinner()
        {
            foreach (Control control in gameTable.Controls)
            {
                Label iconLabel = control as Label;

                if (iconLabel != null)
                {
                    if (iconLabel.ForeColor == iconLabel.BackColor)
                        return;
                }
            }

            MessageBox.Show("Вы подобрали все значки!", "Поздравляем!");

            string line = $"{playerName}|{movesCount}|{gameSize}";
            File.AppendAllText("records.txt", line + Environment.NewLine);

            Close();
        }
    }
}
