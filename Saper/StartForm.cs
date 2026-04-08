using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Saper
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }
        private void txt_TextChanged(object sender, EventArgs e) =>
    btnNew.Enabled = txtName.Text.Length > 0 && txtWidth.Text.Length > 0 &&
                     txtHeight.Text.Length > 0 && txtRate.Text.Length > 0;

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                int w = int.Parse(txtWidth.Text), h = int.Parse(txtHeight.Text), r = int.Parse(txtRate.Text);
                if (w < 1 || h < 1 || r < 0 || r > 100) throw new Exception();
                new GameForm(this, txtName.Text, w, h, r).Show();
                Hide();
            }
            catch { MessageBox.Show("Ошибка ввода!\nШирина/Высота > 0, Шанс 0-100"); }
        }

    }

}
