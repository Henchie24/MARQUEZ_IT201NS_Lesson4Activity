using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MARQUEZ_IT201NS_Lesson4Activity
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        public void LoadPayslipItems(ListBox.ObjectCollection items)
        {
            priDisplayListbox.Items.Clear();

            foreach (var item in items)
            {
                priDisplayListbox.Items.Add(item);
            }
        }

        private void priDisplayListbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
