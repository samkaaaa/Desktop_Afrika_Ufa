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
    public partial class TableSeatingDetail : Form {
        private HovSedhepDbContext dbContext = new HovSedhepDbContext();
        private Action refreshDisTable;
        private string TableName = "";
        public TableSeatingDetail(string tableName, Action refreshDisTable) {
            InitializeComponent();
            this.TableName = tableName;
            this.refreshDisTable = refreshDisTable;
        }

        private void btn_ok_Click(object sender, EventArgs e) {
            var selectedTable = dbContext.RestaurantTables.FirstOrDefault(rt => rt.Name == TableName);
            if (selectedTable == null) return;

            var transactions = dbContext.Transactions.FirstOrDefault(trans => trans.TableID == selectedTable.TableID && (trans.Status != "Completed" && trans.Status != "Cancelled"));
            if (transactions == null) return;

            transactions.Status = "Cancelled";
            dbContext.SaveChanges();
            refreshDisTable();
            this.Close();
        }

        private void TableSeatingDetail_Load(object sender, EventArgs e) {
            var selectedTable = dbContext.RestaurantTables.FirstOrDefault(rt => rt.Name == TableName);
            if (selectedTable == null) return;

            var customerInfo = dbContext.Transactions.FirstOrDefault(trans => trans.TableID == selectedTable.TableID && (trans.Status != "Completed" && trans.Status != "Cancelled"));
            if (customerInfo == null) return;

            Console.WriteLine(customerInfo.TransactionID);
        var employeeInfo = dbContext.Orders.FirstOrDefault(o => o.TransactionID == customerInfo.TransactionID);
            if (employeeInfo == null) return;


            dis_customer_name.Text = customerInfo.CustomerName;
            dis_pax_size.Text = "1";
            dis_waitress.Text = employeeInfo.Employees.Name;
        }

        private void btn_finish_table_Click(object sender, EventArgs e) {
            var selectedTable = dbContext.RestaurantTables.FirstOrDefault(rt => rt.Name == TableName);
            if (selectedTable == null) return;

            var transactions = dbContext.Transactions.FirstOrDefault(trans => trans.TableID == selectedTable.TableID && (trans.Status != "Completed" && trans.Status != "Cancelled"));
            if (transactions == null) return;
            transactions.Status = "Completed";
            dbContext.SaveChanges();
            refreshDisTable();
            this.Close();
        }
    }
}
