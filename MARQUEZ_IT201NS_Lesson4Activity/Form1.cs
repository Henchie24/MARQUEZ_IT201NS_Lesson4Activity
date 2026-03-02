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
    public partial class Activity5 : Form
    {
        double basic_netincome;
        double hono_netincome;
        double other_netincome;

        double sss_contrib, pagibig_contrib, philhealth_contrib, tax_contrib;
        double sss_loan, pagibig_loan, salary_loan, faculty_sav_loan, salary_savings, other_deduction;

        double total_contrib, total_loan, total_deduction;
        double grossincome, netincome;

        double basic_numhrs, basic_rate;
        double hono_numhrs, hono_rate;
        double other_numhrs, other_rate;

        string picpath;

        public Activity5()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void grpIncomeSummary_Enter(object sender, EventArgs e)
        {

        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            double.TryParse(sss_contribTxtbox.Text, out sss_contrib);
            double.TryParse(pagibig_contribTxtbox.Text, out pagibig_contrib);
            double.TryParse(philhealth_contribTxtbox.Text, out philhealth_contrib);
            double.TryParse(tax_contribTxtbox.Text, out tax_contrib);

            double.TryParse(sss_loanTxtbox.Text, out sss_loan);
            double.TryParse(pagibig_loanTxtbox.Text, out pagibig_loan);
            double.TryParse(sal_loanTxtbox.Text, out salary_loan);
            double.TryParse(FS_loanTxtbox.Text, out faculty_sav_loan);
            double.TryParse(FS_depositTxtbox.Text, out salary_savings);
            double.TryParse(others_loanTxtbox.Text, out other_deduction);

            total_contrib = sss_contrib + pagibig_contrib + philhealth_contrib + tax_contrib;
            total_loan = sss_loan + pagibig_loan + salary_loan + faculty_sav_loan + salary_savings + other_deduction;
            total_deduction = total_contrib + total_loan;

            grossincome = basic_netincome + hono_netincome + other_netincome;

            netincome = grossincome - total_deduction;

            gross_incomeTxtbox.Text = grossincome.ToString("N");
            total_deducTxtbox.Text = total_deduction.ToString("N");
            net_incomeTxtbox.Text = netincome.ToString("N");
        }

        private void basic_rateTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void basic_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            double.TryParse(basic_numhrsTxtbox.Text, out basic_numhrs);
            double.TryParse(basic_rateTxtbox.Text, out basic_rate);

            basic_netincome = basic_numhrs * basic_rate;
            basic_netincomeTxtbox.Text = basic_netincome.ToString("N");
        }

        private void hono_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            double.TryParse(hono_numhrsTxtbox.Text, out hono_numhrs);
            double.TryParse(hono_rateTxtbox.Text, out hono_rate);

            hono_netincome = hono_numhrs * hono_rate;
            hono_netincomeTxtbox.Text = hono_netincome.ToString("N");
        }

        private void other_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            double.TryParse(other_numhrsTxtbox.Text, out other_numhrs);
            double.TryParse(other_rateTxtbox.Text, out other_rate);

            other_netincome = other_numhrs * other_rate;
            other_netincomeTxtbox.Text = other_netincome.ToString("N");
        }

        private void previewBtn_Click(object sender, EventArgs e)
        {
            payslip_viewListBox.Items.Clear();

            payslip_viewListBox.Items.Add("Employee Number: " + emp_nuTxtbox.Text);
            payslip_viewListBox.Items.Add("Firstname: " + firstnameTxtbox.Text);
            payslip_viewListBox.Items.Add("Middlename: " + MNameTxtbox.Text);
            payslip_viewListBox.Items.Add("Surname: " + surTxtbox.Text);
            payslip_viewListBox.Items.Add("Designation: " + desigTxtbox.Text);
            payslip_viewListBox.Items.Add("Department: " + DeptNameTxtbox.Text);
            payslip_viewListBox.Items.Add("Pay Date: " + paydateDatePicker.Text);

            payslip_viewListBox.Items.Add("-----------------------------------------");

            payslip_viewListBox.Items.Add("Basic Pay: ₱ " + basic_netincomeTxtbox.Text);
            payslip_viewListBox.Items.Add("Honorarium: ₱ " + hono_netincomeTxtbox.Text);
            payslip_viewListBox.Items.Add("Other Income: ₱ " + other_netincomeTxtbox.Text);

            payslip_viewListBox.Items.Add("-----------------------------------------");

            payslip_viewListBox.Items.Add("Total Deduction: ₱ " + total_deducTxtbox.Text);
            payslip_viewListBox.Items.Add("Gross Income: ₱ " + gross_incomeTxtbox.Text);
            payslip_viewListBox.Items.Add("Net Income: ₱ " + net_incomeTxtbox.Text);
        }

        private void browseBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox2.Image = Image.FromFile(openFileDialog.FileName);
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void printBtn_Click(object sender, EventArgs e)
        {
            Form3 print1 = new Form3();
            print1.LoadPayslipItems(payslip_viewListBox.Items);
            print1.Show();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
