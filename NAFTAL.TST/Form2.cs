using Guna.UI2.WinForms;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NAFTAL.TST
{
    public partial class Form2 : Form
    {
        double priceSuper = 45.97;
        double priceGPL = 33.26;
        double PriceDiesel = 44.12;
        double selectedPrice = 0;
        //ll
        double currentLiters = 0;
        double targetLiters = 0;
        public Form2()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            string url = "https://www.naftal.dz/";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            string url = "https://www.facebook.com/naftal.dz/";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            selectedPrice = priceSuper;
            // استدعاء دالة الحساب لتحديث السعر فوراً إذا كان هناك عدد لترات مكتوب
            LITERS_TextChanged(null, null);
        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            selectedPrice = priceGPL;
            LITERS_TextChanged(null, null);
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtTOTALPRICE_TextChanged(object sender, EventArgs e)
        {

        }

        private void LITERS_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(LITERS.Text, out double liters))
            {
                double total = liters * selectedPrice;
                txtTOTALPRICE.Text = total.ToString("0.00") + " DA";
            }
            else
            {
                txtTOTALPRICE.Text = "0.00 DA";
            }
        }

        private void guna2GradientButton3_Click(object sender, EventArgs e)
        {
            selectedPrice = PriceDiesel;
            LITERS_TextChanged(null, null);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            guna2HtmlLabel1.Text = DateTime.Now.ToString("HH:mm:ss");
            if (currentLiters < targetLiters)
            {
                currentLiters += 0.1; // مقدار الزيادة
               
                LITERS.Text = currentLiters.ToString("0.00");

                // تحديث السعر الإجمالي تلقائياً
                if (double.TryParse(LITERS.Text, out double liters))
                {
                    double total = liters * selectedPrice;
                    txtTOTALPRICE.Text = total.ToString("0.00");
                }
            }
            else if (targetLiters > 0) // لضمان توقف الرسالة وعدم تكرارها
            {
                // عندما نصل للهدف، يمكننا إيقاف زيادة اللترات فقط
                // ملاحظة: لا تغلق التايمر بـ Stop إذا أردت للساعة أن تستمر في العمل!
                targetLiters = 0;
                guna2Panel1.Visible = true;
                guna2Panel1.BringToFront();
                GenerateQR(txtTOTALPRICE.Text);
                MessageBox.Show("تمت التعبئة!");
            }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton4_Click(object sender, EventArgs e)
        {
            if (double.TryParse(LITERS.Text, out targetLiters))
            {
                currentLiters = 0; // نصفر العداد للبدء من جديد        
                timer1.Start(); // تشغيل العداد
                                
                
            }
        }

        private void guna2GradientButton5_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Exclamation.Play();
            DialogResult dialog = MessageBox.Show("هل تريد حقاً الخروج من النظام؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
           
            LITERS.Clear();
            txtTOTALPRICE.Text = "0.00 DA";
            currentLiters = 0;
            targetLiters = 0;
            MessageBox.Show("تم الغاء العملية");
        }

        private void guna2GradientButton5_Click_1(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        { 
            
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {

        }
        private void GenerateQR(string amount)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            // النص الذي سيحتويه الكود (مثلاً رابط دفع أو تفاصيل العملية)
            string payload = "Pay: " + amount + " DA for NAFTAL Fuel Service";
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            // عرض الكود في الصورة
            guna2PictureBox3.Image = qrCode.GetGraphic(5);
        }
    }
}
