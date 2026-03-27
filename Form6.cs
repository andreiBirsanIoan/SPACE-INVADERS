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
    public partial class Form6 : Form
    {
      
        bool stanga, dreapta, tras = false, ok1 = true, ok = true;

        int v_B = 5, v_j = 25, v_g, v_i = 5, nr = 3, ct = 0, v_i1 = 20,ct1=0;
        Random rnd = new Random();
        public Form6()
        {
            InitializeComponent();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            miscare.Stop();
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
            else miscare.Start();

        }
        private void joc_nou(object sender, EventArgs e)
        {
            explozie.Visible = false;
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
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

            if (tras == false && e.KeyCode == Keys.Space && (inamic7.Top > 0 || inamic8.Top > 0 || inamic9.Top > 0))
            {
                v_g = 50;
                glont.Left = jucator.Left + 50;
                glont.Top = jucator.Top;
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
        private void Form6_Load(object sender, EventArgs e)
        {

        //DoubleBuffered = true;
            v_i = 6;
            //inamic.Left = rnd.Next(10, 500);
            inamic7.Left = rnd.Next(180, 420);
            inamic8.Left = rnd.Next(460,650);
            inamic9.Left = rnd.Next(680,840);
            //inamic.Top = rnd.Next(20, 600) * -1;
            inamic7.Top = rnd.Next(20, 300) * -1;
            inamic8.Top = rnd.Next(250, 450) * -1;
            inamic9.Top = rnd.Next(420, 600) * -1;
            v_g = 0;
            glont.Left = -100;
            jucator.Left -= v_j;
        }
        public void viata()
        {
            switch (ct1)
            {
                case 1:
                    {
                        pictureBox6.Visible = false;

                        break;
                    }
                case 2:
                    {
                        pictureBox5.Visible = false;

                        break;
                    }
                case 3:
                    {
                        pictureBox4.Visible = false;
                        joc_terminat();
                        break;
                    }
            }
        }
        private void miscare_Tick(object sender, EventArgs e)
        {
            pictureBox2.Top += v_B;
            //inamic.Top += v_i1;
            inamic7.Top += v_i;
            inamic8.Top += v_i;
            inamic9.Top += v_i;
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
            if (glont.Bounds.IntersectsWith(inamic7.Bounds))
            {
                inamic7.Top = -250;
                inamic7.Left = rnd.Next(180,420);
                tras = false;
                
                label2.Text = Convert.ToString(ct);
                ct++;
            }
            if (glont.Bounds.IntersectsWith(inamic8.Bounds))
            {
                inamic8.Top = -250;
                inamic8.Left = rnd.Next(460,670);
                tras = false;
                
                label2.Text = Convert.ToString(ct);
                ct++;
            }
            if (glont.Bounds.IntersectsWith(inamic9.Bounds))
            {
                inamic9.Top = -250;
                inamic9.Left = rnd.Next(720,850);
                tras = false;

                label2.Text = Convert.ToString(ct);
                ct++;
            }
            /*
            if (glont.Bounds.IntersectsWith(pictureBox2.Bounds) && (inamic9.Left - pictureBox2.Left) < 100 && (inamic9.Left - pictureBox2.Left)<50 ) 
            {
                inamic9.Top = -350;
                inamic9.Left = rnd.Next(350, 500);
                ct++;
                pictureBox2.Left = rnd.Next(20, 700);
                pictureBox2.Top = rnd.Next(20, 100) * -1;
            }
            else if (glont.Bounds.IntersectsWith(pictureBox2.Bounds) && (inamic8.Left - pictureBox2.Left) < 100 && (inamic9.Left - pictureBox2.Left) < 50)
            {
                inamic8.Top = -350;
                inamic8.Left = rnd.Next(350, 500);
                ct++;
                pictureBox2.Left = rnd.Next(20, 700);
                pictureBox2.Top = rnd.Next(20, 100) * -1;
            }
            else if (glont.Bounds.IntersectsWith(pictureBox2.Bounds) && (inamic7.Left - pictureBox2.Left) < 100 && (inamic9.Left - pictureBox2.Left) < 50)
            {
                inamic7.Top = -350;
                inamic7.Left = rnd.Next(350, 500);
                ct++;
                pictureBox2.Left = rnd.Next(20, 700);
                pictureBox2.Top = rnd.Next(20, 100) * -1;
            }
            /*
            if (inamic.Bounds.IntersectsWith(jucator.Bounds) && ok == true)
            {
                inamic.Top = -250;
                inamic.Left = rnd.Next(20, 500);
                nr--;
               // label4.Text = Convert.ToString(nr);
                ok = false;
            }*/
            ok = true;
            if (inamic7.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr==3)
            {
                inamic7.Top = -250;
                inamic7.Left = rnd.Next(180,420);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox6.Visible=false;
            }
            else if (inamic7.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr == 2)
            {
                inamic7.Top = -250;
                inamic7.Left = rnd.Next(180,420);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox5.Visible = false;
            }
            else if (inamic7.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr == 1)
            {
                inamic7.Top = -250;
                inamic7.Left = rnd.Next(180, 420);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox4.Visible = false;
            }
                if (inamic8.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr==3)
                {
                    inamic8.Top = -350;
                    inamic8.Left = rnd.Next(460,670);
                    nr--;
                   // label4.Text = Convert.ToString(nr);
                    ok = false;
                    pictureBox6.Visible = false;
                }
                else if (inamic8.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr == 2)
                {
                    inamic8.Top = -350;
                    inamic8.Left = rnd.Next(460, 670);
                    nr--;
                    // label4.Text = Convert.ToString(nr);
                    ok = false;
                    pictureBox5.Visible = false;
                }
                else if (inamic8.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr == 1)
                {
                    inamic8.Top = -350;
                    inamic8.Left = rnd.Next(460,670);
                    nr--;
                   // label4.Text = Convert.ToString(nr);
                    ok = false;
                    pictureBox4.Visible = false;
                }
                if (inamic9.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr==3)
                {
                    inamic9.Top = -150;
                    inamic9.Left = rnd.Next(700, 870);
                    nr--;
                    // label4.Text = Convert.ToString(nr);
                    ok = false;
                    pictureBox6.Visible = false;
                }
                else if (inamic9.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr == 2)
                {
                    inamic9.Top = -150;
                    inamic9.Left = rnd.Next(700, 870);
                    nr--;
                    // label4.Text = Convert.ToString(nr);
                    ok = false;
                    pictureBox5.Visible = false;
                }
                else if (inamic9.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr==3)
                {
                    inamic9.Top = -150;
                    inamic9.Left = rnd.Next(700, 870);
                    nr--;
                    // label4.Text = Convert.ToString(nr);
                    ok = false;
                    pictureBox4.Visible = false;
                }
            if (inamic7.Top > 500 && ok == true && nr==3)
            {
                inamic7.Top = -550;
                inamic7.Left = rnd.Next(180,420);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox6.Visible=false;
            }
            else if (inamic7.Top > 500 && ok == true && nr==2)
            {
                inamic7.Top = -550;
                inamic7.Left = rnd.Next(180, 420);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox5.Visible = false;
            }
            else if(inamic7.Top > 500 && ok==true && nr==0)
            {
                inamic7.Top = -550;
                inamic7.Left = rnd.Next(180, 420);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox4.Visible = false;
                joc_terminat();
            }

            if (inamic8.Top > 500 && ok == true && nr==3)
            {
                inamic8.Top = -150;
                inamic8.Left = rnd.Next(460,670);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox6.Visible = false;
            }
            else if (inamic8.Top > 500 && ok == true && nr == 2)
            {
                inamic8.Top = -150;
                inamic8.Left = rnd.Next(460, 670);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox5.Visible = false;
            }
            else if (inamic8.Top > 500 && ok == true && nr == 1)
            {
                inamic8.Top = -150;
                inamic8.Left = rnd.Next(460, 670);
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox4.Visible = false;
                joc_terminat();
            }

            if (inamic9.Top > 500 && ok == true && nr==3)
            {
                inamic9.Top = -250;
                inamic9.Left = rnd.Next(690,820);
                nr--;
               // label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox6.Visible = false;
            }
            else if (inamic9.Top > 500 && ok == true && nr == 2)
            {
                inamic9.Top = -250;
                inamic9.Left = rnd.Next(690, 820);
                nr--;
                // label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox5.Visible = false;
            }
            else if (inamic9.Top > 500 && ok == true && nr == 1)
            {

                inamic9.Top = -250;
                inamic9.Left = rnd.Next(690, 820);
                nr--;
                // label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox4.Visible = false;
                joc_terminat();
            }
            if (pictureBox2.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr==3)
            {
                pictureBox2.Left = rnd.Next(110, 700);
                pictureBox2.Top = rnd.Next(20, 100) * -1;
                nr--;
                //label4.Text = Convert.ToString(nr);
                ok = false;
                pictureBox6.Visible = false;
                
            }
            else if (pictureBox2.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr==2)
            {
                pictureBox2.Left = rnd.Next(110, 700);
                pictureBox2.Top = rnd.Next(20, 100) * -1;
                nr--;
                ok = false;
                pictureBox5.Visible = false;
            }
            else if (pictureBox2.Bounds.IntersectsWith(jucator.Bounds) && ok == true && nr == 1)
            {
                pictureBox2.Left = rnd.Next(110, 700);
                pictureBox2.Top = rnd.Next(20, 100) * -1;
                nr--;
                ok = false;
                pictureBox4.Visible = false;
                joc_terminat();
            }
            if (pictureBox2.Top > 575)
            {
                pictureBox2.Left = rnd.Next(110, 700);
                pictureBox2.Top = rnd.Next(20, 100) * -1;
            }
            /*
            if (inamic.Top > 575)
            {
                inamic.Left = rnd.Next(20, 700);
                inamic.Top = rnd.Next(20, 200) * -1;
            }*/
            if (ct == 25 && ok1 == true)
            {
                //joc_castigat();

            }
            if (nr==0 && ok == true)
            {
                joc_terminat();
                ok = false;
            }
        }
        /*
        private void joc_castigat()
        {
            ok1 = true;
            miscare.Stop();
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
        }*/
        private void ResetTimer()
        {
            miscare.Stop();
            
            //inamic.Left = rnd.Next(10, 500);
            inamic7.Left = rnd.Next(110, 350);
            inamic8.Left = rnd.Next(460,570);
            inamic9.Left = rnd.Next(680, 790);
            //inamic.Top = rnd.Next(20, 600) * -1;
            inamic7.Top = rnd.Next(20, 300) * -1;
            inamic8.Top = rnd.Next(250, 450) * -1;
            inamic9.Top = rnd.Next(420, 600) * -1;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            miscare.Start();
        }

        private void joc_terminat()
        {

            explozie.Visible = true;
            jucator.Controls.Add(explozie);
            explozie.Location = new Point(-8,5);
            explozie.BackColor = Color.Transparent;
            miscare.Stop();
            MessageBox.Show("Felicitari! Scorul tau este:" + ct + " Apasa click pentru a incerca din nou");
            v_i1 = 20;
            v_i = 6;
            //inamic.Left = rnd.Next(10, 500);
            //inamic.Top = rnd.Next(20, 600) * -1;
            inamic7.Left = rnd.Next(110, 350);
            inamic8.Left = rnd.Next(460, 570);
            inamic9.Left = rnd.Next(680, 790);
            inamic7.Top = rnd.Next(20, 300) * -1;
            inamic8.Top = rnd.Next(250, 450) * -1;
            inamic9.Top = rnd.Next(420, 600) * -1;
            v_g = 0;
            jucator.Left -= v_j;
            glont.Left = -100;
        }


        private void pictureBox3_Click(object sender, EventArgs e)
        {
            miscare.Stop();
            Form8 f8 = new Form8();
            f8.Show();
            this.Hide();
            //miscare.Start();
        }








    }
}

