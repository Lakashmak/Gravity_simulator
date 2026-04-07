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
		public bool loc;
		public double x;
		public double y;
		public int width;
		public int height;
		public double vX;
		public double vY;
		public Pen pen;
		public Particle(double x, double y, int width, int height, double vX, double vY, Pen pen)
		{
			this.x = x;
			this.y = y;
			this.width = width;
			this.height = height;
			this.vX = vX;
			this.vY = vY;
			this.pen = new Pen(pen.Color);
			loc = false;
		}
		public void Draw(Graphics gr, double xc, double yc, double k, int wc, int hc)
		{
			gr.FillEllipse(pen.Brush, Convert.ToInt32((x-width/2-xc)/k+wc/2), Convert.ToInt32((y-height/2-yc)/k+hc/2), Convert.ToInt32(width/k+1.5), Convert.ToInt32(height/k+1.5));
		}
		public void Move()
		{
			x += vX;
			y += vY;
		}
	}
}
