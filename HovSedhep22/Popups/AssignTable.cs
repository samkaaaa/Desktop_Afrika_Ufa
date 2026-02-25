using HovSedhep22.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HovSedhep22.Popups {
    public partial class AssignTable : Form {
        private HovSedhepDbContext dbContext = new HovSedhepDbContext();
        private Action refreshDisTable;
        private string TableName = "";
        public AssignTable(string tableName, Action refreshDisTable) {
            InitializeComponent();
            TableName = tableName;
            this.refreshDisTable = refreshDisTable;
        }

        private void btn_cancel_Click(object sender, EventArgs e) {
            this.Close();
        }

        class ComboBoxItem {
            public string Text { get; set; }
            public int Value { get; set; }
            public override string ToString() {
                return Text.ToString();
            }
        }

        private void AssignTable_Load(object sender, EventArgs e) {
            var employees = dbContext.Employees.Where(emp => emp.Role == "Waitress")
                .Select(emp => new {
                    emp.Name,
                    emp.EmployeeID
                }).ToList();

            inp_waitress.Items.Clear();
            employees.ForEach(emp => {
                inp_waitress.Items.Add(new ComboBoxItem { Text = emp.Name, Value = emp.EmployeeID});
            });
        }

        private void btn_ok_Click(object sender, EventArgs e) {
            var paxSize = inp_pax_size.Value;
            var selectedTable = dbContext.RestaurantTables
                .FirstOrDefault(rt => rt.Name == TableName);

            if (paxSize < 1) {
                MessageBox.Show("Pax size is to small, the minimum is 1", "Warning");
                return;
            }

            if (paxSize > 6) {
                MessageBox.Show("Pax size is to big, the maximum is 6", "Warning");
                return;
            }

            if (inp_waitress.SelectedIndex == -1 || string.IsNullOrWhiteSpace(inp_customer_name.Text)) {
                MessageBox.Show("Please fill all the field", "Warning");
                return;
            }

            if (selectedTable != null) { 
                if (selectedTable.Capacity < paxSize) {
                    MessageBox.Show("The table capacity is to small for the pax size", "Warning");
                    return;
                }

                var newTransaction = new Transactions {
                    TableID = selectedTable.TableID,
                    CustomerName = inp_customer_name.Text,
                    TransactionDate = DateTime.Now,
                    Status = "Ongoing",
                };

                newTransaction.Orders.Add(new Orders {
                    Transactions = newTransaction,
                    EmployeeID = (inp_waitress.SelectedItem as ComboBoxItem).Value,
                    OrderTime = DateTime.Now
                });

                dbContext.Transactions.Add(newTransaction);              
                dbContext.SaveChanges();
                refreshDisTable();
                this.Close();
            }
        }
    }
}
