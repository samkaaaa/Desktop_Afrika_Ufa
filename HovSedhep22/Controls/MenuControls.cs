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

namespace HovSedhep22.Controls {
    public partial class MenuControls : UserControl {
        private HovSedhepDbContext dbContext = new HovSedhepDbContext();
        public MenuControls() {
            InitializeComponent();
        }

        class ComboBoxItem {
            public string Text { get; set; }
            public int Value { get; set; }
            public override string ToString() {
                return Text.ToString();
            }
        }

        private void loadMenu () {
            var menu = dbContext.MenuItems.Select(m => new {
                MenuId = m.MenuItemID,
                Category = m.Categories.Name,
                m.Name,
                m.Price,
                m.Description,
            }).ToList();

            dgv_menu.DataSource = menu;
            dgv_menu.Refresh();
        }

        private void MenuControls_Load(object sender, EventArgs e) {
            loadMenu();
            var categories = dbContext.Categories.Select(c => new {
                c.Name,
                c.CategoryID
            }).ToList();

            inp_category.Items.Clear();
            inp_category.Items.Add(new ComboBoxItem { Text = "All", Value = -1 });
            categories.ForEach(category => {
                inp_category.Items.Add(new ComboBoxItem { Text = category.Name, Value = category.CategoryID });
            });
        }

        private void inp_category_SelectedIndexChanged(object sender, EventArgs e) {
            var selectedCatId = (inp_category.SelectedItem as ComboBoxItem).Value;

            if (selectedCatId == -1) {
                loadMenu();
                return;
            }

            var menu = dbContext.MenuItems
                .Where(m => m.CategoryID == selectedCatId)
                .Select(m => new {
                    MenuId = m.MenuItemID,
                    Category = m.Categories.Name,
                    m.Name,
                    m.Price,
                    m.Description
                }).ToList();

            dgv_menu.DataSource = menu;
            dgv_menu.Refresh();
        }

        private void btn_search_Click(object sender, EventArgs e) {
            var searchMenuName = inp_name.Text;

            if (string.IsNullOrWhiteSpace(searchMenuName)) {
                loadMenu();
                return;
            }

            var menu = dbContext.MenuItems
                .Where(m => m.Name.Contains(searchMenuName))
                .Select(m => new {
                    MenuId = m.MenuItemID,
                    Category = m.Categories.Name,
                    m.Name,
                    m.Price,
                    m.Description
                }).ToList();

            dgv_menu.DataSource = menu;
            dgv_menu.Refresh();
        }
    }
}
