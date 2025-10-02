using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NVTI_Restaurant
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            sprice.Enabled = false;
            sqty.Enabled = false;
            stot.Enabled = false;
            rprice.Enabled = false;
            rqty.Enabled = false;
            rtot.Enabled = false;
            cprice.Enabled = false;
            cqty.Enabled = false;
            ctot.Enabled = false;
            rbprice.Enabled = false;
            rbqty.Enabled = false;
            rbtot.Enabled = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           

             if (schk.Checked)
                {
                    sprice.Enabled = true;
                    sqty.Enabled = true;
                    stot.Enabled = true;
                    sprice.Text = "Rs.100.00";
                    sqty.Focus();
                }
                else
                {
                    sprice.Text = "";

                    double qty = double.Parse(sqty.Text);
                    double s = qty * 100;

                    x = x - s;
                    ans.Text = "Rs. " + x.ToString() + ".00";

                    int q = 0;
                    sqty.Text = q.ToString();
                    stot.Text = "";
                    sprice.Enabled = false;
                    sqty.Enabled = false;
                    stot.Enabled = false;



                }
           

        }

        static double x = 0;

       
        private void sqty_TextChanged(object sender, EventArgs e)
        {
            
                try
                {
                    double qty = double.Parse(sqty.Text);
                    double s = qty * 100;

                    stot.Text = "Rs. " + s.ToString() + ".00";

                    x = x + s;
                    ans.Text = "Rs. " + x.ToString() + ".00";
                    if (qty == 0)
                    {
                        stot.Text = "";
                        x = x - s;
                        ans.Text = "Rs. " + x.ToString() + ".00";
                    }


                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message);

                    //double qty = double.Parse(sqty.Text);
                    // double s = qty * 100;

                    // x = x - s;
                    // ans.Text = "Rs. " + x.ToString() + ".00";

                }
           

            }
        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void rchk_CheckedChanged(object sender, EventArgs e)
        {
               if (rchk.Checked)
                {
                    rprice.Enabled = true;
                    rqty.Enabled = true;
                    rtot.Enabled = true;
                    rprice.Text = "Rs.80.00";
                    rqty.Focus();
                }
                else
                {
                    rprice.Text = "";

                    double qty = double.Parse(rqty.Text);
                    double r = qty * 80;

                    x = x - r;
                    ans.Text = "Rs. " + x.ToString() + ".00";

                    int q = 0;
                    rqty.Text = q.ToString();
                    rtot.Text = "";
                    rprice.Enabled = false;
                    rqty.Enabled =  false;
                    rtot.Enabled = false;

                }
            

        }

        private void rqty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double qty = double.Parse(rqty.Text);
                double r = qty * 80;
                rtot.Text = "Rs. " + r.ToString() + ".00";

                x = x + r;
                ans.Text = "Rs. " + x.ToString() + ".00";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
               // double qty = double.Parse(sqty.Text);
               // double r = qty * 80;

               // x = x - r;
               // ans.Text = "Rs. " + x.ToString() + ".00";
            }



        }

        private void cchk_CheckedChanged(object sender, EventArgs e)
        {
             if (cchk.Checked)
                {
                    cprice.Enabled = true;
                    cqty.Enabled = true;
                    ctot.Enabled = true;
                    cprice.Text = "Rs.120.00";
                    cqty.Focus();
                }
                else
                {
                    cprice.Text = "";

                    double qty = double.Parse(cqty.Text);
                    double c = qty * 120;

                    x = x - c;
                    ans.Text = "Rs. " + x.ToString() + ".00";

                    int q = 0;
                    cqty.Text = q.ToString();
                    ctot.Text = "";
                    cprice.Enabled = false;
                    cqty.Enabled = false;
                    ctot.Enabled = false;

                }
           

        }

        private void cqty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double qty = double.Parse(cqty.Text);
                double c = qty * 120;
                ctot.Text = "Rs. " + c.ToString() + ".00";


                x = x + c;
                ans.Text = "Rs. " + x.ToString() + ".00";



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
              //  double qty = double.Parse(sqty.Text);
               // double c = qty * 120;

               // x = x - c;
               // ans.Text = "Rs. " + x.ToString() + ".00";
            }
            
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
              if (rbcoca.Checked)
              {
                  rbprice.Enabled = true;
                  rbqty.Enabled = true;
                  rbtot.Enabled = true;
                    rbprice.Text = "Rs.150.00";
                    rbqty.Focus();
                }
                else
                {
                    rbprice.Text = "";

                    double qty = double.Parse(rbqty.Text);
                    double coc = qty * 150;

                    x = x - coc;
                    ans.Text = "Rs. " + x.ToString() + ".00";

                    int q = 0;
                    rbqty.Text = q.ToString();
                    rbtot.Text = "";
                    rbprice.Enabled = false;
                    rbqty.Enabled = false;
                    rbtot.Enabled = false;
                } 
                
           
        }

        private void rbsprite_CheckedChanged(object sender, EventArgs e)
        {
           
                if (rbsprite.Checked)
                {
                    rbprice.Enabled = true;
                    rbqty.Enabled = true;
                    rbtot.Enabled = true;
                    rbprice.Text = "Rs.140.00";
                    rbqty.Focus();
                }
                else
                {
                    rbprice.Text = "";

                    double qty = double.Parse(rbqty.Text);
                    double spr = qty * 140;

                    x = x - spr;
                    ans.Text = "Rs. " + x.ToString() + ".00";

                    int q = 0;
                    rbqty.Text = q.ToString();
                    rbtot.Text = "";
                    rbprice.Enabled = false;
                    rbqty.Enabled = false;
                    rbtot.Enabled = false;
                }
           
        }

        private void rbpepsi_CheckedChanged(object sender, EventArgs e)
        {
           
                if (rbpepsi.Checked)
                {
                    rbprice.Enabled = true;
                    rbqty.Enabled = true;
                    rbtot.Enabled = true;
                    rbprice.Text = "Rs.130.00";
                    rbqty.Focus();
                }
                else
                {
                    rbprice.Text = "";

                    double qty = double.Parse(rbqty.Text);
                    double pep = qty * 130;

                    x = x - pep;
                    ans.Text = "Rs. " + x.ToString() + ".00";

                    int q = 0;
                    rbqty.Text = q.ToString();
                    rbtot.Text = "";
                    rbprice.Enabled = false;
                    rbqty.Enabled = false;
                    rbtot.Enabled = false;
                }
           
        }

        private void rbqty_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbcoca.Checked)
                {
                    double qty = double.Parse(rbqty.Text);
                    double coc = qty * 150;
                    rbtot.Text = "Rs." + coc.ToString() + ".00";


                    x = x + coc;
                    ans.Text = "Rs. " + x.ToString() + ".00";



                }
                else if (rbsprite.Checked)
                {
                    double qty = double.Parse(rbqty.Text);
                    double spr = qty * 140;
                    rbtot.Text = "Rs." + spr.ToString() + ".00";

                    x = x + spr;
                    ans.Text = "Rs. " + x.ToString() + ".00";



                }
                else
                {
                    double qty = double.Parse(rbqty.Text);
                    double pep = qty * 130;
                    rbtot.Text = "Rs." + pep.ToString() + ".00";

                    x = x + pep;
                    ans.Text = "Rs. " + x.ToString() + ".00";



                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int q = 0;

            

            if (schk.Checked)
            {
                sprice.Clear();
                sqty.Text = q.ToString();
                stot.Clear();
                
            }
            
            if (rchk.Checked)
            {
                rprice.Clear();
                rqty.Text = q.ToString();
                rtot.Clear();
               
            }

            if (cchk.Checked)
            {
                cprice.Clear();
                cqty.Text = q.ToString();
                ctot.Clear();
               
            }

            schk.Checked = false;
            rchk.Checked = false;
            cchk.Checked = false;

            rbcoca.Checked = false;
            rbsprite.Checked = false;
            rbpepsi.Checked = false;
            

            rbprice.Clear();
            rbqty.Text = q.ToString();
            rbtot.Clear();

            x = x -x;
            ans.Text = "Rs. " + x.ToString() + ".00";



        }

        private void sqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void rqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void cqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void rbqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
