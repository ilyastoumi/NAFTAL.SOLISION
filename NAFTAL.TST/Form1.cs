using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Media;
namespace NAFTAL.TST
{
    public partial class Form1 : Form
    {
        int attempts=3;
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
            if (guna2TextBox2.Text == mp)
            {

                Form2 form1 = new Form2();
                form1.Show();
                this.Hide();
            }
            else
            {
                
                attempts--; // إنقاص محاولة

                if (attempts > 0)
                {
                    System.Media.SystemSounds.Exclamation.Play();
                    MessageBox.Show("Incorrect! You have " + attempts + " attempts left.",
                                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    System.Media.SystemSounds.Hand.Play();
                    MessageBox.Show("Too many incorrect attempts! System locked for 30 seconds.",
                                    "System Security", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // تعطيل زر الدخول وحقل الكتابة
                    guna2Button1.Enabled = false;
                    guna2TextBox2.Enabled = false;

                    // تشغيل تايمر العقوبة (اضبط الـ Interval على 30000 مللي ثانية)
                    timer1.Start();

                }
            }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop(); 
            attempts = 3;  
            guna2Button1.Enabled = true; 
            guna2TextBox2.Enabled = true;
            MessageBox.Show("You can try again now.");
        }
    }
}
