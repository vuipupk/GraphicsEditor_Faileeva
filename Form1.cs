using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraphicsEditor
{
    public partial class Form1 : Form
    {
        private Bitmap _mainBitmap;
        private Graphics _mainGraphics;

        public Form1()
        {
            InitializeComponent();
            InitializeCanvas();
        }

        private void InitializeCanvas()
        {
            _mainBitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            _mainGraphics = Graphics.FromImage(_mainBitmap);
            _mainGraphics.Clear(Color.White);
            pictureBox1.Image = _mainBitmap;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    btnColor.BackColor = cd.Color;
                }
            }
        }
    }
}