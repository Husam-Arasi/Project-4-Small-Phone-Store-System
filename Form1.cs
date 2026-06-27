using PhoneStore.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneStore
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        void PhoneSpecifications(Image img, string processor, string dim, string cam, string screen, string battery, string charge, string weight, string network )
        {
            pictureBox1.Image = img;

            labProcesssor.Text = processor;
            labDimention.Text = dim;
            labCameras.Text = cam;
            labScreen.Text = screen;
            labBattery.Text = battery;
            labSpeed_Charge.Text = charge;
            labWeight.Text = weight;
            labNewWork.Text = network;
        


        }


        void ChooseRamAndRom(RadioButton radio, List<string> options)
        {
            if (!radio.Checked) return;

            cbRom_Ram.Items.Clear();

            foreach (string  item in options)
            {
                cbRom_Ram.Items.Add(item);
            }

            if (cbRom_Ram.Items.Count > 0)
                cbRom_Ram.SelectedIndex = 0;
        }

        void ChooseColor(RadioButton radio, List<string> colors)
        {
            if (!radio.Checked) return;

            cbColor.Items.Clear();

            foreach (string  color in colors)
            {
                cbColor.Items.Add(color);
            }

            if (cbColor.Items.Count > 0)
                cbColor.SelectedIndex = 0;
        }



        

        double GetTaxes(double price)
        {
            return price * 0.05;
        }

        
       double GetDeliveryCost(double price)
        {
            return price * 0.01;
        }

        double CalculateTotalPrice(double price)
        {
            double taxes = GetTaxes(price);
            double delivery = GetDeliveryCost(price);

            return price + taxes + delivery;
        }

        void GetPhonePrice(int Price)
        {
           
            double taxes = GetTaxes(Price);
            double delivery = GetDeliveryCost(Price);
            double total = CalculateTotalPrice(Price);

          
            labDevice_Price.Tag = Price;

          
            labDevice_Price.Text =  "$" + Price.ToString();
            labTaxes.Text = "$" + taxes.ToString("0.00");
            labDelevery_Cost.Text = "$" + delivery.ToString("0.00");
            labTotalPrice.Text = "$" +  total.ToString("0.00");
        }

        void SelectGalaxyType()
        {
            if (rbGalaxy_s24_Ultra.Checked)
            {
                PhoneSpecifications(
                    Resources.Galaxy_s24_Ultra_Gold,
                    "Snapdragon 8 Gen 3",
                    "162.3 * 79 * 8.6 mm",
                    "200MP + 12MP + 10MP \n+ 50MP",
                    "6.8 Dynamic AMOLED, 120Hz",
                    "5000 mAh",
                    "45W",
                    "233 g",
                    "5G"
                 
                );

                GetPhonePrice(1200);



                ChooseColor(rbGalaxy_s24_Ultra, new List<string> { "Golden" });
                ChooseRamAndRom(rbGalaxy_s24_Ultra, new List<string> {  "512GB / 12GB", });





            }
            else if (rbGalaxy_s24_Plus.Checked)
            {
                PhoneSpecifications(
                    Resources.Galxy_24_Plus_,
                    "Snapdragon 8 Gen 3",
                    "158.5 * 75.9 * 7.7 mm",
                    "50MP + 12MP + 10MP",
                    "6.7 Dynamic AMOLED, 120Hz",
                    "4900 mAh",
                    "45W",
                    "196 g",
                    "5G"
                    
                );

                GetPhonePrice(1000);

                ChooseColor(rbGalaxy_s24_Plus, new List<string> { "Light Purple" });
                ChooseRamAndRom(rbGalaxy_s24_Plus, new List<string> { "256GB / 8GB" });

            }
            else if (rbGalaxy_s24_FE.Checked)
            {
                PhoneSpecifications(
                    Resources.Galaxy_s24ef_Balck,
                    "Exynos 2400e",
                    "162 * 77.3 * 8 mm",
                    "50MP + 12MP + 8MP",
                    "6.7 Dynamic AMOLED, 120Hz",
                    "4700 mAh",
                    "25W",
                    "213 g",
                    "5G"
                   
                );
                 GetPhonePrice(650);

                ChooseColor(rbGalaxy_s24_FE, new List<string> { "Black" });
                ChooseRamAndRom(rbGalaxy_s24_FE, new List<string> { "512GB / 8GB", });
            }
            else if (rbGalaxy_A56.Checked)
            {
                PhoneSpecifications(
                    Resources.A56_Pink,
                    "Exynos 1380e",
                    "161.7 * 78 * 8.2 mm",
                    "50MP + 8MP + 5MP",
                    "6.6 Dynamic AMOLED, 120Hz",
                    "5000 mAh",
                    "25W",
                    "209 g",
                    "5G"
                    
                );

                GetPhonePrice(450);
                ChooseColor(rbGalaxy_A56, new List<string> { "Pink" });
                ChooseRamAndRom(rbGalaxy_A56, new List<string> { "128GB / 6GB", });
            }
            else if (rbGalaxy_A35.Checked)
            {
                PhoneSpecifications(
                    Resources.Galaxy_A35_White_,
                    "Exynos 1380",
                    "161.7 * 78 * 8.2 mm",
                    "50MP + 8MP + 5MP",
                    "6.6 Dynamic AMOLED, 120Hz",
                    "5000 mAh",
                    "25W",
                    "209 g",
                    "5G"
                    
                );
                GetPhonePrice(380);
                ChooseColor(rbGalaxy_A35, new List<string> { "Sky Blue" });
                ChooseRamAndRom(rbGalaxy_A35, new List<string> { "256GB / 6GB", });
            }
            else if (rbGalaxy_M34.Checked)
            {
                PhoneSpecifications(
                    Resources.Galaxy_M34,
                    "Exynos 1280",
                    "165.5 * 77.2 * 8.8 mm",
                    "50MP + 8MP + 2MP",
                    "6.5 PLS LCD, 120Hz",
                    "6000 mAh",
                    "25W",
                    "208 g",
                    "5G"
                    
                );
                GetPhonePrice(300);
                ChooseColor(rbGalaxy_M34, new List<string> { "Off-White" });
                ChooseRamAndRom(rbGalaxy_M34, new List<string> { "128GB / 4GB", });
            }
            else if (rbGalaxyZFilp5.Checked)
            {
                PhoneSpecifications(
                    Resources.Z_Filp_5_Green,
                    "Snapdragon 8 Gen 2",
                    "165.1 * 71.9 * 6.9 mm",
                    "12MP + 12MP",
                    "6.7 Foldable AMOLED 2X,\n 120Hz",
                    "3700 mAh",
                    "25W",
                    "187 g",
                    "5G"
                   
                );
                GetPhonePrice(900);
                ChooseColor(rbGalaxyZFilp5, new List<string> { "Light Green" });
                ChooseRamAndRom(rbGalaxyZFilp5, new List<string> { "512GB / 8GB", });
            }
        }




        void SelectIphoneType()
        {
            if (rbiphone_17promax.Checked)
            {
                PhoneSpecifications(
                    Resources.iphone_17_pro_max_,
                    "Apple A19 Pro ",
                    "163 * 77.6 * 8.3 mm",
                    "48MP + 12MP + 12MP",
                    "6.9 OLED, 120Hz",
                    "4500 mAh",
                    "USB-C Fast Charging",
                    "230 g",
                    "5G"
                    
                );

                GetPhonePrice(1300);
                ChooseColor(rbiphone_17promax, new List<string> { "Orange" });
                ChooseRamAndRom(rbiphone_17promax, new List<string> { "1T GB / 12GB", });

            }
            else if (rbiphone_17pro.Checked)
            {
                PhoneSpecifications(
                    Resources.iphone_17_pro,
                    "Apple A19 Pro ",
                    "149.6 * 71.5 * 8.3 mm",
                    "48MP + 12MP + 12MP",
                    "6.3 OLED, 120Hz",
                    "3300 mAh",
                    "USB-C Fast Charging",
                    "190 g",
                    "5G"
                    
                );

                GetPhonePrice(1100);
                ChooseColor(rbiphone_17pro, new List<string> { "Navy Blue" });
                ChooseRamAndRom(rbiphone_17pro, new List<string> { "512GB / 8GB", });
            }

            else if (rbiphone_Xmax.Checked)
            {
                PhoneSpecifications(
                    Resources.iphone_x_max,
                    "Apple A12 Bionic",
                    "157.5 * 77.4 * 7.7 mm",
                    "12MP + 12MP",
                    "6.5 OLED, 60Hz",
                    "3174 mAh",
                    "Fast Charging",
                    "208 g",
                    "4G"
                    

                );

                GetPhonePrice(300);
                ChooseColor(rbiphone_Xmax, new List<string> { "white" });
                ChooseRamAndRom(rbiphone_Xmax, new List<string> { "512GB / 6GB", });
            }
            else if (rbiphone_xr.Checked)
            {
                PhoneSpecifications(
                    Resources.Iphone_xr_Red,
                    "Apple A12 Bionic",
                    "150.9 * 75.7 * 8.3 mm",
                    "12MP",
                    "6.1 LCD, 60Hz",
                    "2942 mAh",
                    "Fast Charging",
                    "194 g",
                    "4G"
                    
                );
                GetPhonePrice(200);
                ChooseColor(rbiphone_xr, new List<string> { "Red" });
                ChooseRamAndRom(rbiphone_xr, new List<string> { "64GB / 4GB", });
            }
            else if (rbiphone_16promax.Checked)
            {
                PhoneSpecifications(
                    Resources._16_pro_max_light_Gold,
                    "Apple A18 Pro",
                    "163 * 77.6 * 8.3 mm",
                    "48MP + 12MP + 12MP",
                    "6.9 OLED, 120Hz",
                    "4685 mAh",
                    "USB-C Fast Charging",
                    "227 g",
                    "5G"
                    
                );
                GetPhonePrice(1200);
                ChooseColor(rbiphone_16promax, new List<string> { "Light Golden" });
                ChooseRamAndRom(rbiphone_16promax, new List<string> { "512GB / 8GB", });
            }


            else if (rbiphone_16pro.Checked)
            {
                PhoneSpecifications(
                    Resources.iphone_16_pro,
                    "Apple A18 Pro",
                    "149.6 * 71.5 * 8.3 mm",
                    "48MP + 12MP + 12MP",
                    "6.3 OLED, 120Hz",
                    "3350 mAh",
                    "USB-C Fast Charging",
                    "199 g",
                    "5G"
                    
                );
                GetPhonePrice(1000);
                ChooseColor(rbiphone_16pro, new List<string> { "Black" });
                ChooseRamAndRom(rbiphone_16pro, new List<string> { "512GB / 8GB", });
            }
            else if (rbipadPro.Checked)
            {
                PhoneSpecifications(
                    Resources.ipad_pro_Black,
                    "Apple M4 Chip",
                    "249.7 * 177.5 * 5.3 mm",
                    "12MP Rear + 12MP Front",
                    "Ultra Retina XDR OLED, 120Hz",
                    "8160 mAh",
                    "USB-C Fast Charging",
                    "444 g",
                    "Wi-Fi 6E / 5G"
                    
                );
                GetPhonePrice(950);
                ChooseColor(rbipadPro, new List<string> { "Black" });
                ChooseRamAndRom(rbipadPro, new List<string> { "512GB / 8GB", });
            }
        }



        void SelectXiaomiType()
        {
            if (rbXiaomi_13TPro.Checked)
            {
                PhoneSpecifications(
                    Resources.Xiaomi_13_T_Pro_Blue,
                    "Dimensity 9200+",
                    "162.2 * 75.7 * 8.5 mm",
                    "50MP + 50MP + 12MP",
                    "6.67 AMOLED, 144Hz",
                    "5000 mAh",
                    "120W",
                    "206 g",
                    "5G"
                    
                );
                 GetPhonePrice(600);
                ChooseColor(rbXiaomi_13TPro, new List<string> { "Blue" });
                ChooseRamAndRom(rbXiaomi_13TPro, new List<string> { "256GB / 6GB", });
            }
            else if (rbXiaomi_15TPro.Checked)
            {
                PhoneSpecifications(
                    Resources.Xiaomi_15__T__Pro_Black,
                    "Snapdragon 8 Gen 3",
                    "160 * 75 * 8 mm",
                    "50MP + 8MP + 2MP",
                    "6.67 AMOLED, 120Hz",
                    "5000 mAh",
                    "90W",
                    "200 g",
                    "5G"
                    
                );
                GetPhonePrice(700);
                ChooseColor(rbXiaomi_15TPro, new List<string> { "Black" });
                ChooseRamAndRom(rbXiaomi_15TPro, new List<string> { "512GB / 8GB", });
            }
            else if (rbXiaomi_17Ultra.Checked)
            {
                PhoneSpecifications(
                    Resources.Xiaomi_17_Ultra_Black,
                    "Snapdragon 8 Gen 4",
                    "163 * 75 * 9 mm",
                    "200MP + 50MP + 50MP \n+ Zoom",
                    "6.8 AMOLED, 120Hz",
                    "5500 mAh",
                    "120W",
                    "220 g",
                    "5G"
                    
                );
                GetPhonePrice(1000);
                ChooseColor(rbXiaomi_17Ultra, new List<string> { "Black" });
                ChooseRamAndRom(rbXiaomi_17Ultra, new List<string> { " 1T GB / 12GB", });
            }
        }



        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton27_CheckedChanged(object sender, EventArgs e)
        {
            SelectXiaomiType();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void rbGalaxy_s24_Ultra_CheckedChanged(object sender, EventArgs e)
        {
            SelectGalaxyType();
        }

        private void rbGalaxy_s24_Plus_CheckedChanged(object sender, EventArgs e)
        {
            SelectGalaxyType();
        }

        private void rbGalaxy_s24_FE_CheckedChanged(object sender, EventArgs e)
        {
            SelectGalaxyType();
        }

        private void rbGalaxy_A56_CheckedChanged(object sender, EventArgs e)
        {
            SelectGalaxyType();
        }

        private void rbGalaxy_A35_CheckedChanged(object sender, EventArgs e)
        {
            SelectGalaxyType();
        }

        private void rbGalaxy_M34_CheckedChanged(object sender, EventArgs e)
        {
            SelectGalaxyType();
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            SelectGalaxyType();
        }

        private void rbiphone_17promax_CheckedChanged(object sender, EventArgs e)
        {
            SelectIphoneType();
        }

        private void rbiphone_17pro_CheckedChanged(object sender, EventArgs e)
        {
            SelectIphoneType();
        }

        private void rbiphone_16promax_CheckedChanged(object sender, EventArgs e)
        {
            SelectIphoneType();
        }

        private void rbiphone_16pro_CheckedChanged(object sender, EventArgs e)
        {
            SelectIphoneType();
        }

        private void rbiphone_xr_CheckedChanged(object sender, EventArgs e)
        {
            SelectIphoneType();
        }

        private void rbiphone_Xmax_CheckedChanged(object sender, EventArgs e)
        {
            SelectIphoneType();
        }

        private void rbipadPro_CheckedChanged(object sender, EventArgs e)
        {
            SelectIphoneType();
        }

        private void rbXiaomi_17Ultra_CheckedChanged(object sender, EventArgs e)
        {
            SelectXiaomiType();
        }

        private void rbXiaomi_13TPro_CheckedChanged(object sender, EventArgs e)
        {
            SelectXiaomiType();
        }

        string GetSelectedPhoneName()
        {
            return GetCheckedRadioButton(tabControl1.SelectedTab.Controls);
        }

        string GetCheckedRadioButton(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is RadioButton rb && rb.Checked)
                    return rb.Text;

                if (c.HasChildren)
                {
                    string result = GetCheckedRadioButton(c.Controls);
                    if (result != null)
                        return result;
                }
            }

            return "Unknown";
        }
        private void btnOrder_Click(object sender, EventArgs e)
        {
           DialogResult Result =  MessageBox.Show("Are you sure you want to confirm this order?", "Confirmation ", MessageBoxButtons.OKCancel,MessageBoxIcon.Question);

            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns[0].Width = 100;
            listView1.Columns[1].Width = 100;


            if (Result ==DialogResult.OK)
            {
                // Get data
                string item = GetSelectedPhoneName(); // we will fix this below
                string memory = cbRom_Ram.Text;
                string color = cbColor.Text;
                string price = labDevice_Price.Text;

              
                ListViewItem row = new ListViewItem(item);

                row.SubItems.Add(memory);
                row.SubItems.Add(color);
                row.SubItems.Add(price);

                listView1.Items.Add(row);
                btnPay.Enabled = true;
                btnOrder.Enabled = false;

            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;

            listView1.Columns.Clear();
            listView1.Columns.Add("Item");
            listView1.Columns.Add("Memory");
            listView1.Columns.Add("Color");
            listView1.Columns.Add("Price");

            btnPay.Enabled = false;

            tabControl1.ImageList = imageList1;

            tabPage3.ImageIndex = 0;
            tabPage2.ImageIndex = 1;
            tabPage1.ImageIndex = 2;


            rbGalaxy_s24_Ultra.Checked = true;


           
            


        }

        private void btnPay_Click(object sender, EventArgs e)
        {
         DialogResult Result =    MessageBox.Show("Do you want to confirm this payment ? ", "Payment Confirmation ", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (Result == DialogResult.OK)
            {

                MessageBox.Show("You have done the payment ! ", "Payment",  MessageBoxButtons.OK, MessageBoxIcon.Information);

                panel1.Enabled= false;
                panel2.Enabled= false;
                panel4.Enabled= false;
                panel5.Enabled = false;

                btnOrder.Enabled= false;    
                btnPay.Enabled= false;

                pictureBox1.Enabled= false;
                tabControl1.Enabled = false;

                notifyIcon1.Visible = true;
                notifyIcon1.Icon = this.Icon;

                notifyIcon1.BalloonTipTitle = "Payment Completed ! ";
                notifyIcon1.BalloonTipText = "Your payment was successful. Thank you for shopping!";
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                notifyIcon1.ShowBalloonTip(3000);

            }
        }


        void ClearAllRadioButtons(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is RadioButton rb)
                    rb.Checked = false;

                if (c.HasChildren)
                    ClearAllRadioButtons(c.Controls);
            }
        }
        private void btnClear_Cart_Click(object sender, EventArgs e)
        {

            listView1.Items.Clear();

            labDevice_Price.Text = "";
            labTaxes.Text = "";
            labDelevery_Cost.Text = "";
            labTotalPrice.Text = "";

            cbColor.Items.Clear();
            cbRom_Ram.Items.Clear();

            cbColor.Text = "";
            cbRom_Ram.Text = "";

            panel1.Enabled = true;
            panel2.Enabled = true;
            panel4.Enabled = true;
            panel5.Enabled = true;

            btnOrder.Enabled = true;
            btnPay.Enabled = true;

            pictureBox1.Enabled = true;
            tabControl1.Enabled = true;

            ClearAllRadioButtons(tabControl1.Controls);


        }
    }
}
