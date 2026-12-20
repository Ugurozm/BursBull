using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BursBull
{
    public partial class Form5 : Form
    {
        
        public static List<string> Basvurular = new List<string>();

        public Form5()
        {
            InitializeComponent();

            
            listBox1.Items.Clear();
            foreach (string burs in Basvurular)
            {
                listBox1.Items.Add(burs);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}