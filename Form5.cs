using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Joc_Nave_Spatiale
{
    public partial class Form5 : Form
    {

        bool stanga, dreapta, tras = false,ok1 = true, ok = true;
        int v_B = 5,v_j = 25,v_g,v_i = 5, nr = 0,ct = 0,ct1=0;
        Random rnd = new Random();
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            
            jucator1.BackColor = Color.Transparent;
            v_i = 10;
            inamic1.Left = rnd.Next(20, 176);
            inamic0.Left = rnd.Next(220, 354);
            inamic2.Left = rnd.Next(400, 530);
            inamic1.Top = rnd.Next(20, 300) * -1;
            inamic0.Top = rnd.Next(250, 450) * -1;
            inamic2.Top = rnd.Next(420, 600) * -1;
            v_g = 0;
            glont.Left = -100;
            jucator1.Left -= v_j;
            

        }
        

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = ct.ToString();
            inamic1.Top += v_i;
            inamic0.Top += v_i;
            inamic2.Top += v_i;
            
            pictureBox3.Top += v_B;
            if (stanga == true && jucator1.Left > 0)
            {
                jucator1.Left -= v_j;
            }
            if (dreapta == true && jucator1.Left < 1090)
            {
                jucator1.Left += v_j;
            }
            if (tras == true)
            {
                v_g = 100;
                glont.Top -= v_g;
            }

            else
            {
                glont.Left = -300;
                v_g = 0;
            }
            
            if (glont.Top < -1)
            {
                tras = false;
            }
            
            if (glont.Bounds.IntersectsWith(inamic1.Bounds))
            {
                inamic1.Top = -250;
                inamic1.Left = rnd.Next(20, 167);
                tras = false;
               ct++;
                label1.Text = Convert.ToString(ct);
                
            }
            if (glont.Bounds.IntersectsWith(inamic0.Bounds))
            {
                inamic0.Top = -250;
                inamic0.Left = rnd.Next(185, 334);
                tras = false;
                ct++;
                label1.Text = Convert.ToString(ct);
                
            }
            if (glont.Bounds.IntersectsWith(inamic2.Bounds))
            {
                inamic2.Top = -350;
                inamic2.Left = rnd.Next(350, 500);
                tras = false;
                ct++;
                label1.Text = Convert.ToString(ct);
                
                
            }
            
            if (inamic0.Bounds.IntersectsWith(jucator1.Bounds) && ok == true)
            {
                
                inamic0.Top = -250;
                inamic0.Left = rnd.Next(185,334);
                nr+=10;
                ct1++;
                viata();
                //label4.Text = Convert.ToString(nr);
                ok = false;
            }
            else
            {
                if (inamic1.Bounds.IntersectsWith(jucator1.Bounds) && ok == true)
                            {
                    
                                inamic1.Top = -250;
                                inamic1.Left = rnd.Next(20, 167);
                                nr += 10;
                                ct1++;
                                viata();
                                //label4.Text = Convert.ToString(nr);
                                ok = false;
                            }
                else if (inamic2.Bounds.IntersectsWith(jucator1.Bounds) && ok == true)
                 {
                   
                     inamic2.Top = -250;
                     inamic2.Left = rnd.Next(350,500);
                     nr += 10;
                     ct1++;
                     viata();
                    // label4.Text = Convert.ToString(nr); ok = false;
                }
            }
            if (inamic0.Top > 570 && ok == true)
            {
                
                inamic0.Top = -250;
                inamic0.Left = rnd.Next(185, 334);
                nr += 10;
                ct1++;
                viata();
                //label4.Text = Convert.ToString(nr); ok = false;
            }


            if (inamic1.Top > 570 && ok == true)
            {
               
                inamic1.Top = -250;
                inamic1.Left = rnd.Next(20, 167);
                nr += 10;
                ct1++;
                viata();
               // label4.Text = Convert.ToString(nr);
                ok = false;
            }

            if (inamic2.Top > 575 && ok == true)
            {
                
                inamic2.Top = -350;
                inamic2.Left = rnd.Next(350, 500);
                nr += 10;
                ct1++;
                viata();
              //  label4.Text = Convert.ToString(nr); ok = false;
            }
            if (pictureBox3.Bounds.IntersectsWith(jucator1.Bounds) && ok==true)
            {
                
                pictureBox3.Left = rnd.Next(20, 700);
                pictureBox3.Top = rnd.Next(20, 100) * -1;
                nr += 25;
                ct1++;
                viata();
                //label4.Text = Convert.ToString(nr);
                ok = false;
            }
            if (pictureBox3.Top > 530)
            {
                pictureBox3.Left = rnd.Next(20, 700);
                pictureBox3.Top = rnd.Next(20, 100);
            }
            if (ct == 50 && ok1 == true)
            {

                joc_castigat();
                ok1 = false;
            }
            ok = true;
            if (nr > 99 && ok==true)
            {
                joc_terminat();
                ok = false;
            }
        }
        public void viata()
        {
            switch (ct1)
            {
                case 1:
                    {
                        pictureBox5.Visible = false;

                        break;
                    }
                case 2:
                    {
                        pictureBox6.Visible = false;

                        break;
                    }
                case 3:
                    {
                        pictureBox7.Visible = false;
                        joc_terminat();
                        break;
                    }
            }
        }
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
            
            if (tras == false && e.KeyCode == Keys.Space && (inamic0.Top > 0|| inamic1.Top > 0 || inamic2.Top > 0))
            {
                v_g = 20;
                glont.Left = jucator1.Left + 50;
                glont.Top = jucator1.Top;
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
        private void joc_castigat()
        {
            ok1 = true;
            timer1.Stop();
            string mesaj = "Felicitari! Doresti sa mai incerci nivelul odata?";
            string titlu = "Joc Castigat";
            MessageBoxButtons buton = MessageBoxButtons.YesNo;
            DialogResult rezultat = MessageBox.Show(mesaj, titlu, buton);
            if (rezultat == DialogResult.Yes)
            {
                ResetTimer();
            }
            else
            {
                this.Close();
                Form2 f2 = new Form2();
                f2.Show();
                this.Hide();
            }

        }
        private void ResetTimer()
        {
            timer1.Stop();
            timer1.Start();
            inamic1.Left = rnd.Next(20, 176);
            inamic0.Left = rnd.Next(220, 355);
            inamic2.Left = rnd.Next(400, 530);
            inamic1.Top = rnd.Next(20, 300) * -1;
            inamic0.Top = rnd.Next(250, 450) * -1;
            inamic2.Top = rnd.Next(420, 600) * -1;

        }
        private void joc_terminat()
        {   
            explozie.Visible = true;
            jucator1.Controls.Add(explozie);
            explozie.Location = new Point(-8, 5);
            explozie.BackColor = Color.Transparent;
            timer1.Stop();
            MessageBox.Show("Ai pierdut! Scorul tau este:" + ct+ " Apasa click pentru a incerca din nou");
            
            //label1.Text += Environment.NewLine + "Ai pierdut!" + Environment.NewLine + " Apasa pe orice tasta ";
            v_i = 5;
           
           
            inamic1.Left = rnd.Next(20, 200);
            inamic0.Left = rnd.Next(250, 430);
            inamic2.Left = rnd.Next(480, 630);
            inamic1.Top = rnd.Next(20, 300) * -1;
            inamic0.Top = rnd.Next(250, 450) * -1;
            inamic2.Top = rnd.Next(420, 600) * -1;
            pictureBox3.Top = rnd.Next(20, 100) * -1;
            pictureBox3.Left = rnd.Next(20, 600);
            pictureBox3.Top += v_B;
           
            v_g = 0;
            jucator1.Left -= v_j;
            glont.Left = -100;
            nr = 0;
            
        }
        

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            string mesaj = "Doresti sa parasesti nivelul?";
            string titlu = "Parasire Nivel";
            MessageBoxButtons buton = MessageBoxButtons.YesNo;
            DialogResult rezultat = MessageBox.Show(mesaj, titlu, buton);
            if (rezultat == DialogResult.Yes)
            {
                this.Close();
                Form2 f2 = new Form2();
                f2.Show();
                this.Hide();
            }
            else timer1.Start();



        }

        

        private void joc_nou(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            MessageBox.Show("Apasa stanga si dreapta pentru a te misca sipentru a te feri de inamic si SPACE pentru trage si pentru a elimina inamicul");
            timer1.Start();
        }


        

       

        
       
    }
}


