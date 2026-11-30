using System;
using System.Drawing;
using System.Windows.Forms;

namespace GraphicsEditor.Tools
{
    public class RectangleTool : DrawingTool
    {
        public override void OnMouseDown(MouseEventArgs e)
        {
            IsDrawing = true;
            StartPoint = e.Location;
            EndPoint = e.Location;
        }

        public override void OnMouseMove(MouseEventArgs e)
        {
            if (IsDrawing) EndPoint = e.Location;
        }

        public override void OnMouseUp(MouseEventArgs e) => IsDrawing = false;

        public override void Draw(Graphics g)
        {
            using (Pen pen = CreatePen())
            {
                int x = Math.Min(StartPoint.X, EndPoint.X);
                int y = Math.Min(StartPoint.Y, EndPoint.Y);
                int width = Math.Abs(StartPoint.X - EndPoint.X);
                int height = Math.Abs(StartPoint.Y - EndPoint.Y);
                g.DrawRectangle(pen, x, y, width, height);
            }
        }
    }
}




