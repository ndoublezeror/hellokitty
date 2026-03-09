using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HelloKitty
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        
        }

        Graphics g;
        Pen over = new Pen(Color.Black, 4);
        private void Form1_Load(object sender, EventArgs e)
        {

        }
       private void button1_Click(object sender, EventArgs e)
        {
            hellokitty kitty = new hellokitty();
            kitty.draw(g, over);

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            g = panel1.CreateGraphics();
           
        }
    }
}
