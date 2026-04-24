using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        int qty;
        double price;
        double discount_amt;
        double discounted_amt;

        public Form1()
        {
            InitializeComponent();
        }

        private void quantityTextbox()
        {
            quantitytxtbox.Clear();
            quantitytxtbox.Focus();
        }

        private void quantity_price_Convert()
        {
            qty = Convert.ToInt32(quantitytxtbox.Text);
            price = Convert.ToDouble(pricetxtbox.Text);
        }

        private void computation_Formula_and_DisplayData()
        {
            discounted_amt = (qty * price) - discount_amt;
            discounttxtbox.Text = discount_amt.ToString("n");
            discountedtxtbox.Text = discounted_amt.ToString("n");
        }

        public void price_item_TextValue(string itemname, string priceValue)
        {
            itemnametxtbox.Text = itemname;
            pricetxtbox.Text = priceValue;
        }

        private void ProcessCalculation(double discountRate)
        {
            try
            {
                quantity_price_Convert();
                discount_amt = (qty * price) * discountRate;
                computation_Formula_and_DisplayData();
            }
            catch (Exception)
            {
                MessageBox.Show("Input is invalid");
                quantityTextbox();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            price_item_TextValue("Combo Meal A", "89.50");
            quantityTextbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name2lbl.Text, "101.50");
            quantityTextbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name3lbl.Text, "100.50");
            quantityTextbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name4lbl.Text, "111.50");
            quantityTextbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name5lbl.Text, "120.50");
            quantityTextbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name6lbl.Text, "90.50");
            quantityTextbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name7lbl.Text, "101.50");
            quantityTextbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name8lbl.Text, "123.50");
            quantityTextbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name9lbl.Text, "188.50");
            quantityTextbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name10lbl.Text, "680.50");
            quantityTextbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name11lbl.Text, "199.50");
            quantityTextbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name12lbl.Text, "99.50");
            quantityTextbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name13lbl.Text, "190.50");
            quantityTextbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name14lbl.Text, "121.50");
            quantityTextbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name15lbl.Text, "599.50");
            quantityTextbox();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name16lbl.Text, "91.50");
            quantityTextbox();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name17lbl.Text, "81.50");
            quantityTextbox();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name18lbl.Text, "71.50");
            quantityTextbox();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name19lbl.Text, "211.50");
            quantityTextbox();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            price_item_TextValue(name20lbl.Text, "576.50");
            quantityTextbox();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked) ProcessCalculation(0.30);
        }

        private void regularRbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (regularRbtn.Checked) ProcessCalculation(0.05);
        }

        private void EmployeeRdbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (EmployeeRdbtn.Checked) ProcessCalculation(0.15);
        }

        private void noTaxRdbtn_CheckedChanged(object sender, EventArgs e)
        {
            if (noTaxRdbtn.Checked) ProcessCalculation(0.00);
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}