using System;
using System.Drawing;
using System.Windows.Forms;

namespace LR5_S2K1_PROG_1_2
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		private void Form1_Paint_1(object sender, PaintEventArgs e)
		{
			Pen pen = new Pen(Color.Red, 5);
			SolidBrush redB = new SolidBrush(Color.Red);
			SolidBrush darB = new SolidBrush(Color.FromArgb(60, 60, 60));


			PointF[] hexagonPoints = new PointF[6];
			for (int i = 0; i < 6; i++)
			{
				double angleRad = Math.PI / 180 * (i * 60);
				hexagonPoints[i] = new PointF((float)(800 + 80 * Math.Cos(angleRad)), (float)(400 + 80 * Math.Sin(angleRad)));
			}
			e.Graphics.FillPolygon(darB, hexagonPoints);

			e.Graphics.DrawEllipse(pen, 750, 350, 100, 100);

			PointF[] T = new PointF[]
			{
			new PointF(800, 445),
			new PointF((float)(800 + 45 * Math.Sin(45)), 400 - 45/2),
			new PointF((float)(800 - 45 * Math.Sin(45)), 400 - 45/2)
			};
			e.Graphics.DrawPolygon(new Pen(Color.Red, 5), T);

			e.Graphics.DrawEllipse(pen, 720, 250, 160, 320);
		}
	}
}
