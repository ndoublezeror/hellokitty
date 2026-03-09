using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloKitty
{
    internal class hellokitty
    {
        public void draw(Graphics g,Pen p)
        {
            
            g.DrawEllipse(p,100, 100, 150, 120);
            Point []pp =
            {
                new Point(110,128),
                 new Point(115,90),
                new Point(130,110)
               
            };
            Point[] po =
           {
                new Point(210,110),
            
                new Point(235,90),
             new Point(240,128)
            };
            Point[] ps =
          {
                new Point(220,115),
new Point(180,90),
new Point(180,125)
            };
            Point[] pss =
          {
                new Point(220,115),
new Point(260,90),
new Point(260,125)
            };
            Brush b = new SolidBrush(Color.DeepPink);
            g.DrawPolygon(p,pp);
            g.DrawPolygon(p, po);
            g.DrawPolygon(p, ps);
            g.DrawPolygon(p, pss);
            g.FillPolygon(b, ps);
            g.FillPolygon(b, pss);
            g.DrawEllipse(p, 135, 160, 7, 10);
            g.FillEllipse(new SolidBrush(Color.Black), 135, 160, 7, 10);
            g.DrawEllipse(p, 205, 160, 7, 10);
            g.FillEllipse(new SolidBrush(Color.Black), 205, 160, 7, 10);
            g.DrawEllipse(p, 170, 175, 10, 7);
            g.FillEllipse(new SolidBrush(Color.Yellow), 170, 175, 10, 7);
            g.DrawLine(p, 120, 175, 90, 150);
            g.DrawLine(p, 120, 175, 90, 175);
            g.DrawLine(p, 120, 175, 90, 195);

            g.DrawLine(p, 230, 175, 265, 150);
            g.DrawLine(p, 230, 175, 265, 175);
            g.DrawLine(p, 230, 175, 265, 195);
        }
    }
}
