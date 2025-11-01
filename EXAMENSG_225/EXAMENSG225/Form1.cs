using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMENSG225
{
    public partial class Form1 : Form
    {
        Vector v1, v2, v3, v4;





        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            v1 = new Vector();
            v2 = new Vector();
            v3 = new Vector();
            v4 = new Vector();

        }


        private void cARGARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1.CargarRnd(int.Parse(textBox1.Text), int.Parse(textBox2.Text), int.Parse(textBox3.Text));
            textBox4.Text = v1.Descargar();
        }

        private void cargarRndToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void descargarToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void cargarRndToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void descargarToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }



        private void dESCARGARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox5.Text = v1.Descargar();
        }

        private void cargarToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void factorialToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        //examen
        private void ejercicio1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //1
            v1.ejer1_InvertirMultiplos(int.Parse(textBox2.Text));
            textBox5.Text = v1.Descargar();


        }

        private void ejercicio2ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //2
            v1.ejer2_SegmentarParImparRango(int.Parse(textBox2.Text), int.Parse(textBox3.Text));
            textBox5.Text = v1.Descargar();
        }




    }
}
