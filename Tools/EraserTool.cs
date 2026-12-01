using System.Drawing;
using System.Windows.Forms;

namespace GraphicsEditor.Tools
{
    public class EraserTool : DrawingTool
    {
        public EraserTool()
        {
            ToolColor = Color.White;
            ToolThickness = 20;
        }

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
            if (StartPoint != EndPoint)
            {
                using (Pen pen = CreatePen())
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    g.DrawLine(pen, StartPoint, EndPoint);
                    StartPoint = EndPoint;
                }
            }
        }
    }
}











