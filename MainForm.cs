using System;
using System.Data;
using System.Windows.Forms;

namespace Lab25_Variant1
{
    public class MainForm : Form
    {
        private DataTable table;
        private DataGridView grid;
        private TextBox flightBox, fromBox, toBox, priceBox, seatsBox, searchBox;
        private TextBox reportBox;

        public MainForm()
        {
            Text = "Лабораторна робота 25. Авіаквитки";
            Width = 920;
            Height = 620;
            table = new DataTable("Tickets");
            table.Columns.Add("Рейс");
            table.Columns.Add("Звідки");
            table.Columns.Add("Куди");
            table.Columns.Add("Ціна", typeof(decimal));
            table.Columns.Add("Місць", typeof(int));
            grid = new DataGridView();
            grid.DataSource = table;
            grid.SetBounds(20, 170, 540, 360);
            flightBox = AddInput("Рейс", "PS101", 20);
            fromBox = AddInput("Звідки", "Київ", 50);
            toBox = AddInput("Куди", "Варшава", 80);
            priceBox = AddInput("Ціна", "4200", 110);
            seatsBox = AddInput("Місць", "3", 140);
            Button add = new Button();
            add.Text = "Додати";
            add.SetBounds(300, 20, 120, 32);
            add.Click += Add_Click;
            searchBox = new TextBox();
            searchBox.Text = "Варшава";
            searchBox.SetBounds(600, 40, 250, 24);
            Button search = new Button();
            search.Text = "Пошук";
            search.SetBounds(600, 70, 120, 32);
            search.Click += Search_Click;
            Button report1 = new Button();
            report1.Text = "Звіт продажів";
            report1.SetBounds(600, 115, 150, 32);
            report1.Click += delegate { MakeSalesReport(); };
            Button report2 = new Button();
            report2.Text = "Звіт напрямків";
            report2.SetBounds(760, 115, 150, 32);
            report2.Click += delegate { MakeRouteReport(); };
            reportBox = new TextBox();
            reportBox.Multiline = true;
            reportBox.ScrollBars = ScrollBars.Vertical;
            reportBox.SetBounds(600, 170, 290, 360);
            Controls.Add(grid); Controls.Add(add); Controls.Add(searchBox); Controls.Add(search);
            Controls.Add(report1); Controls.Add(report2); Controls.Add(reportBox);
            Seed();
        }

        private TextBox AddInput(string label, string value, int top)
        {
            Label l = new Label();
            l.Text = label;
            l.SetBounds(20, top + 3, 70, 22);
            TextBox box = new TextBox();
            box.Text = value;
            box.SetBounds(90, top, 180, 24);
            Controls.Add(l); Controls.Add(box);
            return box;
        }

        private void Seed()
        {
            table.Rows.Add("PS101", "Київ", "Варшава", 4200m, 3);
            table.Rows.Add("PS205", "Львів", "Прага", 3900m, 2);
        }

        private void Add_Click(object sender, EventArgs e)
        {
            table.Rows.Add(flightBox.Text, fromBox.Text, toBox.Text, decimal.Parse(priceBox.Text), int.Parse(seatsBox.Text));
        }

        private void Search_Click(object sender, EventArgs e)
        {
            string term = searchBox.Text.ToLower();
            reportBox.Text = "Пошук за напрямком: " + term + Environment.NewLine;
            foreach (DataRow row in table.Rows)
                if (row["Куди"].ToString().ToLower().Contains(term))
                    reportBox.AppendText(row["Рейс"] + ": " + row["Звідки"] + " -> " + row["Куди"] + Environment.NewLine);
        }

        private void MakeSalesReport()
        {
            decimal total = 0;
            int seats = 0;
            foreach (DataRow row in table.Rows)
            {
                total += (decimal)row["Ціна"] * (int)row["Місць"];
                seats += (int)row["Місць"];
            }
            reportBox.Text = "Звіт 1. Продажі" + Environment.NewLine +
                "Продано місць: " + seats + Environment.NewLine +
                "Сума: " + total + " грн";
        }

        private void MakeRouteReport()
        {
            reportBox.Text = "Звіт 2. Рейси за напрямками" + Environment.NewLine;
            foreach (DataRow row in table.Rows)
                reportBox.AppendText(row["Рейс"] + " - " + row["Звідки"] + " -> " + row["Куди"] + Environment.NewLine);
        }
    }
}