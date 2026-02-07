using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication39
{
    public partial class Form1 : Form
    {
        Dictionary<string, int> _items = new Dictionary<string, int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        void Add()
        {
            try
            {
                string name = txtBoxName.Text;
                int code = Convert.ToInt32(txtBoxCode.Text);

                _items.Add(name, code);

                lstBoxItemDisplay.Items.Add("Item Name: " + name + " Item Code " + code);

                txtBoxName.Clear();
                txtBoxCode.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Occured: " + ex.Message);
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Add();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Add();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (lstBoxItemDisplay.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an item to remove.");
            }
            else 
            {
                lstBoxItemDisplay.Items.RemoveAt(lstBoxItemDisplay.SelectedIndex);
            }
        }

        private void clearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lstBoxItemDisplay.Items.Clear();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }
    }
}
