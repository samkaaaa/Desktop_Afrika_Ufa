using HovSedhep22.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HovSedhep22 {

    public partial class MainForm : Form {
        private int currentMenuIndex = 0;
        private List<UserControl> MenuContents = new List<UserControl>();
        private List<Button> MenuButton = new List<Button>();

        public MainForm() {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e) {
            MenuContents.Add(new TableSeatingControls());
            MenuContents.Add(new MenuControls());
            MenuContents.Add(new HistoryControls());

            MenuButton.Add(btn_tbl_seating);
            MenuButton.Add(btn_menu);
            MenuButton.Add(btn_history);
        
            updateMenuContent();
        }


        private void updateMenuContent () {
            Container.Controls.Clear();
            Container.Controls.Add(MenuContents[currentMenuIndex]);

            var i = 0;
            MenuButton.ForEach(button => {
                button.BackColor = SystemColors.Control;
                if (i == currentMenuIndex) {
                    button.BackColor = Color.CornflowerBlue;
                }
                i++;
            });
        }

        private void btn_tbl_seating_Click(object sender, EventArgs e) {
            currentMenuIndex = 0;
            updateMenuContent();
        }

        private void btn_menu_Click(object sender, EventArgs e) {
            currentMenuIndex = 1;
            updateMenuContent();
        }

        private void btn_history_Click(object sender, EventArgs e) {
            currentMenuIndex = 2;
            updateMenuContent();
        }
    }
}
