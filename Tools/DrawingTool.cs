using System.Drawing;
using System.Windows.Forms;

namespace GraphicsEditor.Tools
{
    public abstract class DrawingTool
    {
        public Color ToolColor { get; set; } = Color.Black;
        public int ToolThickness { get; set; } = 2;

        protected Point StartPoint;
        protected Point EndPoint;
        protected bool IsDrawing;

        public abstract void OnMouseDown(MouseEventArgs e);
        public abstract void OnMouseMove(MouseEventArgs e);
        public abstract void OnMouseUp(MouseEventArgs e);
        public abstract void Draw(Graphics g);

        protected Pen CreatePen()
        {
            return new Pen(ToolColor, ToolThickness);
        }
    }
}



