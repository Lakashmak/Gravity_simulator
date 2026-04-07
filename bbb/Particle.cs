using System;
using System.Drawing;

namespace bbb
{
	public class Particle
	{
		public bool tracking; //статус выделения
		public double x; //кординаты
		public double y; //кординаты
		public double width;  //размеры
		public double height; //размеры
		public double mass; //масса
		public double vX; //скорость
		public double vY; //скорость
		public double svX; //будующая скорость или изменение скорости (дополнительная переменная)
		public double svY; //будующая скорость или изменение скорости (дополнительная переменная)
		public Pen color;  //собственный цвет
		public Pen color2; //цвет в температурном отображении

		//присваивание данных переменным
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
			this.color2 = new Pen(Color.FromArgb(pen.Color.R/4, pen.Color.G/4, pen.Color.B/4));
			tracking = false;
			svX = vX;
			svY = vY;
		}

		public void Draw(Graphics gr, double xc, double yc, double k, int wc, int hc, bool ColorMode) //отрисовка частицы
		{
			if (((x-width/2-xc)/k+wc/2) + (width/k+1.5) >= 0 && 
				((x-width/2-xc)/k+wc/2) - (width/k+1.5) < wc &&
				((y-height/2-yc)/k+hc/2) + (height/k+1.5) >= 0 && 
				((y-height/2-yc)/k+hc/2) - (height/k+1.5) < hc)
			{
				if(ColorMode) gr.FillEllipse(color2.Brush, Convert.ToInt32((x-width/2-xc)/k+wc/2), Convert.ToInt32((y-height/2-yc)/k+hc/2), Convert.ToInt32(width/k+1.5), Convert.ToInt32(height/k+1.5));
				else          gr.FillEllipse(color .Brush, Convert.ToInt32((x-width/2-xc)/k+wc/2), Convert.ToInt32((y-height/2-yc)/k+hc/2), Convert.ToInt32(width/k+1.5), Convert.ToInt32(height/k+1.5));
			}
		}

		public void Move() //движение частицы
		{
			x += vX;
			y += vY;
			svX = vX;
			svY = vY;
		}
	}
}
