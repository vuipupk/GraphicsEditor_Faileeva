using System;
using System.Drawing;
using System.Windows.Forms;
using GraphicsEditor.Tools;

namespace GraphicsEditor
{
    public partial class Form1 : Form
    {
        private Bitmap _mainBitmap;
        private Graphics _mainGraphics;
        private DrawingTool _currentTool;

        public Form1()
        {
            InitializeComponent();
            InitializeCanvas();
            _currentTool = new PencilTool();
        }

        private void InitializeCanvas()
        {
            _mainBitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            _mainGraphics = Graphics.FromImage(_mainBitmap);
            _mainGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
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
                    if (_currentTool != null) _currentTool.ToolColor = cd.Color;
                }
            }
        }

        private void numThickness_ValueChanged(object sender, EventArgs e)
        {
            if (_currentTool != null) _currentTool.ToolThickness = (int)numThickness.Value;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _currentTool.OnMouseDown(e);
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _currentTool.OnMouseMove(e);
                _currentTool.Draw(_mainGraphics);
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _currentTool.OnMouseUp(e);
            }
        }
    }
}