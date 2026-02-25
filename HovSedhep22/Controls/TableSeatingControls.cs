using HovSedhep22.Models;
using HovSedhep22.Popups;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HovSedhep22.Controls {
    public partial class TableSeatingControls : UserControl {
        private HovSedhepDbContext dbContext = new HovSedhepDbContext();
        private List<Button> RestTables = new List<Button>();

        public TableSeatingControls() {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e) {

        }

        private void TableSeatingControls_Load(object sender, EventArgs e) {
            RestTables.Clear();
            RestTables.Add(btn_a1);
            RestTables.Add(btn_a2);
            RestTables.Add(btn_a3);
            RestTables.Add(btn_a4);
            RestTables.Add(btn_b1);
            RestTables.Add(btn_b2);
            RestTables.Add(btn_c1);
            RestTables.Add(btn_c2);

            RestTables.ForEach(rt => {
                rt.Click += onButtonTableClicked;
            });

            loadTableData();
        }

        private void loadTableData () {
            var tables = dbContext.RestaurantTables
                .Select(t => new {
                    t.TableID,
                    tableName = t.Name,
                    isBooked = t.Transactions.Where(tr => tr.Status != "Completed" && tr.Status != "Cancelled").Any(),
                })
                .ToList();

            var restTableIx = 0;
            tables.ForEach(t => {
                RestTables[restTableIx].BackColor = SystemColors.Control;
                if (t.isBooked) {
                    RestTables[restTableIx].BackColor = Color.Yellow;
                }
                restTableIx++;
            });
        }

        private void onButtonTableClicked (object sender, EventArgs e) {
            var button = sender as Button;
            if (button.BackColor == SystemColors.Control) {
                var assignTablePopup = new AssignTable(button.Name.Split('_')[1].ToUpper(), loadTableData);
                assignTablePopup.ShowDialog();
            } else if (button.BackColor == Color.Yellow) {
                var tableSeating = new TableSeatingDetail(button.Name.Split('_')[1].ToUpper(), loadTableData);
                tableSeating.ShowDialog();
            }
        }

        private void btn_a1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
