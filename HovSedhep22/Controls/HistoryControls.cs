using HovSedhep22.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace HovSedhep22.Controls
{
    public partial class HistoryControls : UserControl
    {
        private HovSedhepDbContext db = new HovSedhepDbContext();

        public HistoryControls()
        {
            InitializeComponent();
        }

        private void HistoryControls_Load(object sender, EventArgs e)
        {
            var namaTable = db.RestaurantTables.Select(t => t.Name).ToList();
            namaTable.Insert(0, "");
            inp_table_name.DataSource = namaTable;
            btn_seaarch.Click += (s, ev) => TampilkanData();
            TampilkanData();
        }

        private void TampilkanData()
        {
            var tgl = inp_date.Value.Date;
            var pilihMeja = inp_table_name.SelectedItem?.ToString();

            var dataTranaksi = db.Transactions
                .Where(t => DbFunctions.TruncateTime(t.TransactionDate) == tgl)
                .Where(t => string.IsNullOrEmpty(pilihMeja) || t.RestaurantTables.Name == pilihMeja)
                .Select(t => new {
                    t.TransactionID,
                    Meja = t.RestaurantTables.Name,
                    t.CustomerName,
                    t.TransactionDate,
                    t.Status
                }).ToList();

            dgv_transaction.DataSource = dataTranaksi;

            var idTransaksi = dataTranaksi.Select(t => t.TransactionID).ToList();
            var dataOrder = db.Orders
                .Where(o => idTransaksi.Contains(o.TransactionID))
                .Select(o => new {
                    o.OrderID,
                    o.TransactionID,
                    Pelayan = o.Employees.Name,
                    o.OrderTime
                }).ToList();

            dgv_order.DataSource = dataOrder;

            var idOrder = dataOrder.Select(o => o.OrderID).ToList();
            var dataDetail = db.OrderDetails
                .Where(od => idOrder.Contains(od.OrderID))
                .Select(od => new {
                    od.OrderDetailID,
                    od.OrderID,
                    Menu = od.MenuItems.Name,
                    od.Quantity,
                    od.Price
                }).ToList();

            dgv_order_detail.DataSource = dataDetail;
        }

        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void inp_date_ValueChanged(object sender, EventArgs e) { }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}