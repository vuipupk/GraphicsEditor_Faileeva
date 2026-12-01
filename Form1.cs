using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GraphicsEditor.Tools;

namespace GraphicsEditor
{
    public partial class Form1 : Form
    {
        private Bitmap _mainBitmap;
        private Graphics _mainGraphics;
        private Bitmap _tempBitmap;
        private Graphics _tempGraphics;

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
            _tempBitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);

            _mainGraphics = Graphics.FromImage(_mainBitmap);
            _tempGraphics = Graphics.FromImage(_tempBitmap);

            _mainGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            _tempGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            _mainGraphics.Clear(Color.White);
            _tempGraphics.Clear(Color.Transparent);

            pictureBox1.Image = _mainBitmap;
            btnColor.BackColor = Color.Black;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    btnColor.BackColor = cd.Color;
                    if (_currentTool != null)
                    {
                        _currentTool.ToolColor = Color.FromArgb(255, cd.Color.R, cd.Color.G, cd.Color.B);
                    }
                }
            }
        }

        private void numThickness_ValueChanged(object sender, EventArgs e)
        {
            if (_currentTool != null) _currentTool.ToolThickness = (int)numThickness.Value;
        }

        private void Tool_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                switch (rb.Name)
                {
                    case "rbPencil": _currentTool = new PencilTool(); break;
                    case "rbLine": _currentTool = new LineTool(); break;
                    case "rbRect": _currentTool = new RectangleTool(); break;
                    case "rbEllipse": _currentTool = new EllipseTool(); break;
                    case "rbEraser": _currentTool = new EraserTool(); break;
                }

                if (!(_currentTool is EraserTool))
                {
                    _currentTool.ToolColor = btnColor.BackColor;
                }
                _currentTool.ToolThickness = (int)numThickness.Value;
            }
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

                if (_currentTool is PencilTool || _currentTool is EraserTool)
                {
                    _currentTool.Draw(_mainGraphics);
                    pictureBox1.Invalidate();
                }
                else
                {
                    _tempGraphics.Clear(Color.Transparent);
                    _currentTool.Draw(_tempGraphics);

                    Bitmap display = new Bitmap(_mainBitmap);
                    using (Graphics g = Graphics.FromImage(display))
                    {
                        g.DrawImage(_tempBitmap, 0, 0);
                    }
                    pictureBox1.Image = display;
                }
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _currentTool.OnMouseUp(e);

                if (!(_currentTool is PencilTool) && !(_currentTool is EraserTool))
                {
                    _currentTool.Draw(_mainGraphics);
                }

                pictureBox1.Image = _mainBitmap;
                pictureBox1.Invalidate();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _mainGraphics.Clear(Color.White);
            pictureBox1.Invalidate();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _mainBitmap.Save(sfd.FileName);
                }
            }
        }
    }
}













