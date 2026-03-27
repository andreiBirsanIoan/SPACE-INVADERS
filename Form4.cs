using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Timers;

namespace Joc_Nave_Spatiale
{
    public partial class Form4 : Form
    {
       // inamic6.AutoSizeMode;
        
        bool stanga, dreapta, tras = true,ok1 = true, ok = true;
        int v_j = 25,v_g,v_i = 15,nr = 0, ct = 0,ct1=0;
        Random rnd = new Random();

        public Form4()
        {
            InitializeComponent();
        }
       // pregătirea elementelor din nivel
        private void Form4_Load(object sender, EventArgs e)
        {      
            explozie.Visible = false; 
            v_i = 6;
            inamic4.Left = rnd.Next(180, 400);
            inamic5.Left = rnd.Next(450, 670);
            inamic6.Left = rnd.Next(700, 880);
            inamic4.Top = rnd.Next(20, 300) * -1;
            inamic5.Top = rnd.Next(250, 450) * -1;
            inamic6.Top = rnd.Next(420, 600) * -1;
            v_g = 0;
            glont.Left = -100;
            jucator.Left -= v_j;
        }
        //mișcare și lovire inamici
        private void keydown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                stanga = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                dreapta = true;
            }
            if ( e.KeyCode == Keys.Space )//tras == false &&)//&& (inamic4.Top > 0 || inamic5.Top > 0 || inamic6.Top > 0))
            {
                v_g = 150;
                glont.Left = jucator.Left + 50;
                glont.Top = jucator.Top-50;
                tras = true;
            }
        }

        private void keyup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                stanga = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                dreapta = false;
            }


        }
        
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            
            inamic4.Top += v_i;
            inamic5.Top += v_i;
            inamic6.Top += v_i;
            if (stanga == true && jucator.Left > 20)
            {
                jucator.Left -= v_j;
            }
            if (dreapta == true && jucator.Left < 750)
            {
                jucator.Left += v_j;
            }
            if (tras == true)
            {
                v_g = 150;
                glont.Top -= v_g;
            }
            else
            {
                glont.Left = -300;
                v_g = 0;
            }
            if (glont.Bounds.IntersectsWith(inamic4.Bounds) && glont.Top>0)
            {
                inamic4.Top = -250;
                inamic4.Left = rnd.Next(180, 400);
                ct++;
                label4.Text = Convert.ToString(ct);
            }
            if (glont.Bounds.IntersectsWith(inamic5.Bounds)&&glont.Top>0)
            {
                inamic5.Top = -250;
                inamic5.Left = rnd.Next(450, 670);
                ct++;
                label4.Text = Convert.ToString(ct);
            }
            if (glont.Bounds.IntersectsWith(inamic6.Bounds)&& glont.Top>0)
            {
                inamic6.Top = -350;
                inamic6.Left = rnd.Next(700,880);
                ct++; 
                label4.Text = Convert.ToString(ct);
            }
            if (inamic4.Bounds.IntersectsWith(jucator.Bounds) && ok == true)
            {
                inamic4.Top = -250;
                inamic4.Left = rnd.Next(180,400);
                ct1++;
                viata();
                pictureBox4.Visible = false;
                label4.Text = Convert.ToString(nr);
                ok = false;
            }
            if (inamic5.Bounds.IntersectsWith(jucator.Bounds)  && ok == true)
            {
                inamic5.Left = rnd.Next(450,670);
                inamic5.Top = -150;
                ct1++;
                viata();
                label4.Text = Convert.ToString(nr);
                ok = false;
            }
            if (inamic6.Bounds.IntersectsWith(jucator.Bounds) && ok == true)
            {
                inamic6.Left = rnd.Next(700,880);
                inamic6.Top = -350;
               // nr += 10
                ct1++;;
                viata();
                //pictureBox4.Visible = false;
               // 
                label4.Text = Convert.ToString(nr);
                ok = false;
                
            }

            if (inamic4.Top > 570 && ok == true)
            {
                inamic4.Left = rnd.Next(180,400);
                inamic4.Top = -250;
                ct1++;
               label4.Text = Convert.ToString(nr);
                ok = false;
            }
            if (inamic5.Top >570 && ok == true)
            {
                inamic5.Left = rnd.Next(450,670);
                inamic5.Top = -350;
                ct1++;
                label4.Text = Convert.ToString(nr);
                ok = false;
            }
            if (inamic6.Top > 570 && ok == true)
            {
                inamic6.Left = rnd.Next(700,880);
                inamic6.Top = -150;
                pictureBox4.Visible = false;
                label4.Text = Convert.ToString(nr);
                ok = false;
            }
        }
        public void viata()
        {
            switch(ct1)
            {
                case 1:
                {
                    pictureBox4.Visible=false;
                    
                    break;
                }
                case 2:
                {
                    pictureBox5.Visible = false;
                    
                    break;
                }
                case 3:
                {
                    pictureBox3.Visible = false;
                    joc_terminat();
                    break;
                }
            }
            
        }
        //resetare nivel
        private void ResetTimer()
        {
            timer1.Stop();
            timer1.Start();
            ct = 0;
            nr = 0;
            label4.Text = Convert.ToString(nr);
            inamic4.Left = rnd.Next(180,400);
            inamic5.Left = rnd.Next(450,660);
            inamic6.Left = rnd.Next(700,880);
            inamic4.Top = rnd.Next(20, 300) * -1;
            inamic5.Top = rnd.Next(250, 450) * -1;
            inamic6.Top = rnd.Next(420, 600) * -1;
        }
        //incheiere nivel
        private void joc_terminat()
        {
            explozie.Visible = true;
            jucator.Controls.Add(explozie);
            explozie.BackColor = Color.Transparent;
            explozie.Location = new Point(-8,5);
            timer1.Stop();
            MessageBox.Show("Felicitari! Scorul tau este:" + ct + " Apasa click pentru a incerca din nou");
            v_i = 6;
            inamic4.Left = rnd.Next(20, 200);
            inamic5.Left = rnd.Next(250, 430);
            inamic6.Left = rnd.Next(480, 630);
            inamic4.Top = rnd.Next(20, 300) * -1;
            inamic5.Top = rnd.Next(250, 450) * -1;
            inamic6.Top = rnd.Next(420, 600) * -1;
            v_g = 0;
            jucator.Left -= v_j;
            glont.Left = -100;             
        }
        private void joc_nou(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }
        //părăsire nivel
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            string mesaj = "Doresti sa parasesti nivelul?";
            string titlu = "Parasire Nivel";
            MessageBoxButtons buton = MessageBoxButtons.YesNo;
            DialogResult rezultat = MessageBox.Show(mesaj,titlu, buton);
            if (rezultat == DialogResult.Yes)
            {
                this.Close();
                Form2 f2 = new Form2();
                f2.Show();
                this.Hide();
            }
            else timer1.Start();
            
        }
        //meniu de instrucțiuni
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            Form7 f7 = new Form7();
            f7.Show();
           // timer1.Start();
        }

        
        

        
            
        }
}
