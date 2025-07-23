using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public static class BordesRedondeadosHelper
{
    public static void AplicarBordeRedondeado(Panel panel, int radio, Color colorBorde, int grosorBorde)
    {
        panel.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using (GraphicsPath path = CrearPathRedondeado(rect, radio))
            {
                using (Pen pen = new Pen(colorBorde, grosorBorde))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        };

        panel.Region = new Region(CrearPathRedondeado(panel.ClientRectangle, radio));
    }

    private static GraphicsPath CrearPathRedondeado(Rectangle rect, int radio)
    {
        int diametro = radio * 2;
        GraphicsPath path = new GraphicsPath();
        path.StartFigure();
        path.AddArc(rect.X, rect.Y, diametro, diametro, 180, 90);
        path.AddArc(rect.Right - diametro, rect.Y, diametro, diametro, 270, 90);
        path.AddArc(rect.Right - diametro, rect.Bottom - diametro, diametro, diametro, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diametro, diametro, diametro, 90, 90);
        path.CloseFigure();
        return path;
    }
}
