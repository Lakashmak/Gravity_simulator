/*
 * Создано в SharpDevelop.
 * Пользователь: И-207
 * Дата: 19.04.2022
 * Время: 14:31
 * 
 * Для изменения этого шаблона используйте меню "Инструменты | Параметры | Кодирование | Стандартные заголовки".
 */
using System;
using System.Drawing;

namespace bbb
{
	/// <summary>
	/// Description of Particle.
	/// </summary>
	public class Particle
	{
		public bool tracking;
		public double x;
		public double y;
		public double width;
		public double height;
		public double mass;
		public double vX;
		public double vY;
		public double svX;
		public double svY;
		public Pen color;
		public Pen color2;
		public Particle(double x, double y, double width, double height, double mass, double vX, double vY, Pen pen)
		{
			this.x = x;
			this.y = y;
			this.width = width;
			this.height = height;
			this.mass = mass;
			this.vX = vX;
			this.vY = vY;
			this.color = new Pen(pen.Color);
			this.color2 = new Pen(Color.FromArgb(127, 127, 127));
			tracking = false;
			svX = vX;
			svY = vY;
		}
		public void Draw(Graphics gr, double xc, double yc, double k, int wc, int hc, bool ColorMode)
		{
			if (((x-width/2-xc)/k+wc/2) + (width/k+1.5) >= 0 && 
				((x-width/2-xc)/k+wc/2) - (width/k+1.5) < wc &&
				((y-height/2-yc)/k+hc/2) + (height/k+1.5) >= 0 && 
				((y-height/2-yc)/k+hc/2) - (height/k+1.5) < hc)
			{
				if(ColorMode) gr.FillEllipse(color2.Brush, Convert.ToInt32((x-width/2-xc)/k+wc/2), Convert.ToInt32((y-height/2-yc)/k+hc/2), Convert.ToInt32(width/k+1.5), Convert.ToInt32(height/k+1.5));
				else           gr.FillEllipse(color.Brush, Convert.ToInt32((x-width/2-xc)/k+wc/2), Convert.ToInt32((y-height/2-yc)/k+hc/2), Convert.ToInt32(width/k+1.5), Convert.ToInt32(height/k+1.5));
			}
		}
		public void Move()
		{
			x += vX;
			y += vY;
			svX = vX;
			svY = vY;
		}
	}
}
