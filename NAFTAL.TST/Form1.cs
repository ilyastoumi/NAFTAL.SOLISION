using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NAFTAL.TST
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_IconRightClick(object sender, EventArgs e)
        {
            string Temp = guna2TextBox2.Text;
            if (guna2TextBox2.PasswordChar != '\0')
            {
                guna2TextBox2.PasswordChar = '\0';
                guna2TextBox2.Text = "";
                guna2TextBox2.Text = Temp;//اعد النص بعد التغيير
                guna2TextBox2.IconRight = Properties.Resources.hide;
            }
            else
            {
                guna2TextBox2.PasswordChar = '●';
                guna2TextBox2.IconRight = Properties.Resources.eye;
            }

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string mp = "123";
            if (guna2TextBox2.Text != mp)
            {
                MessageBox.Show("Mot de passe incorrect");
            }
            else
            {
                Form2 form1 = new Form2();
                form1.Show();
                this.Hide();
                {
                }
            }
        }
    }
}
