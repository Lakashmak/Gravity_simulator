
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;


namespace bbb
{

	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		Random rnd;
		Graphics gr;
		Pen pen;
		Bitmap bitmap;
		List<Particle> particles = new List<Particle>();
		List<Particle> padd = new List<Particle>();
		List<Particle> clusters = new List<Particle>();
		int Lx, Ly, dx, dy;
		double x, y,   //положения камеры
			   k,      //масштаб
			   sk,     //предел мастаба (нужно для плавного масштабирования)
			   sx, sy, //пределы положения камеры (нужно для отображения данных)
		       r;
		double mul = 1;  //коэффициент силы притяжения
		double exp = -2;    //степень зависимости от расстояния
		bool pause = false; //наличие паузы
		bool Button2ClicEvent = false; //нажатие на кнопку паузы (нужно что-бы не возникало ошибок)
		bool menu = false;         //открытость настроек
		bool trackingMode = false; //режим отслеживания скоплений
		bool addMode = false;      //режим добавления
		bool ColorMode = true;    //цветовой режим

		int button3X, button3Y; //кординаты кнопки "удалить"
		public MainForm()
		{
			InitializeComponent();
			this.MouseWheel += new MouseEventHandler(this.Form1_MouseWhel);
			button3X = this.Width - button3.Location.X;
			button3Y = this.Height - button3.Location.Y;
			x = 0;
			y = 0;
			k = 1;
			sk = 1;
			r = 15;
			rnd = new Random();
			bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
			pen = new Pen(Color.FromArgb(127,0,255));
			gr = Graphics.FromImage(bitmap);
			gr.Clear(Color.White);
			timer1.Start();
			timer2.Start();
			pictureBox1.Image = bitmap;
			label1.Parent = pictureBox1;
			label1.BackColor = Color.Transparent;
			label2.Parent = pictureBox1;
			label2.BackColor = Color.Transparent;
			label3.Parent = pictureBox1;
			label3.BackColor = Color.Transparent;
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			Controls.Remove(this.button3);
		}
		void Timer1Tick(object sender, EventArgs e)
		{
			foreach (Particle p1 in particles) foreach (Particle p2 in particles)
			{
				double R = Math.Sqrt((p1.x - p2.x)*(p1.x - p2.x) + (p1.y - p2.y)*(p1.y - p2.y));
				double sl = (p1.width + p1.height + p2.width + p2.height)/4;
				if (R != 0 && p1 != p2)// && R > l)
					{
					double а = (mul * Math.Pow(R,exp) * p2.mass) / (2048 * mul * Math.Pow(R,exp-2) * p2.mass + 1);
					double ax = а * ((p2.x - p1.x) / R);
					double ay = а * ((p2.y - p1.y) / R);
					p1.vX += ax;
					p1.vY += ay;
				}
				if (R != 0 && p1 != p2)// && R > sl)
				{
					double а = -16 * mul * Math.Pow(R,exp-1) * p2.mass / (2048 * mul * Math.Pow(R,exp-2) * p2.mass + 1);
					double ax = а * ((p2.x - p1.x) / R);
					double ay = а * ((p2.y - p1.y) / R);
					p1.vX += ax;
					p1.vY += ay;
				}
				/*
				if(p1 != p2 && R < sl)
				{
					double svx = (p1.svX + p2.svX)/2;
					double svy = (p1.svY + p2.svY)/2;
					p1.vX = ((sl - R)*svx + (R) * p1.svX)/sl;
					p1.vY = ((sl - R)*svy + (R) * p1.svY)/sl;
				}//*/
				//*
				if(R < 2 * sl && p1 != p2 && R < sl && R != 0 && p1.vX != 0 && p2.vX != 0 && p1.vY != 0 && p2.vY != 0)
				{
					double svx1 = p1.vX * (2 * R * R + 1 + p2.vX * p2.mass / p1.vX / p1.mass) / (2 * R * R + 2);
					double svx2 = p2.vX * (2 * R * R + 1 + p1.vX * p1.mass / p2.vX / p2.mass) / (2 * R * R + 2);
					double svy1 = p1.vY * (2 * R * R + 1 + p2.vY * p2.mass / p1.vY / p1.mass) / (2 * R * R + 2);
					double svy2 = p2.vY * (2 * R * R + 1 + p1.vY * p1.mass / p2.vY / p2.mass) / (2 * R * R + 2);
					p1.vX += (svx1 - p1.vX) / (2048 * mul * Math.Pow(R,exp-2) * p2.mass + 1) * 0.01;
					p1.vY += (svy1 - p1.vY) / (2048 * mul * Math.Pow(R,exp-2) * p2.mass + 1) * 0.01;
					p2.vX += (svx2 - p2.vX) / (2048 * mul * Math.Pow(R,exp-2) * p2.mass + 1) * 0.01;
					p2.vY += (svy2 - p2.vY) / (2048 * mul * Math.Pow(R,exp-2) * p2.mass + 1) * 0.01;
				}//*/


			}
			foreach (Particle p in particles) p.Move();
		}
		void Calculation()
		{
			double vX = 0, vY = 0, n = 0, n2 = 0;
			foreach (Particle p in particles) if(p.tracking)
			{
				vX += p.vX;
				vY += p.vY;
				n++;
			}
			foreach (Particle p in particles) n2++;
			if(n == 0) label1.Text = "x: " + x +"\ny: " + y + "\nzoom: " + sk + "\nparticles: " + n2;
			else label1.Text = "x: " + sx +"\ny: " + sy + "\nzoom: " + sk + "\nparticles: " + n2 + "\nmass: " + n + "\nimpulseX: " + vX + "\nimpulseY: " + vY;
			label2.Text = "скорость времени: " + Math.Sqrt(mul);
		}
		void Draw()
		{
			gr.Clear(Color.FromArgb(255,0,0,0));
			if (ColorMode) Color_calculation();
			foreach (Particle p in particles) p.Draw(gr,x,y,k,pictureBox1.Width,pictureBox1.Height,ColorMode);
			foreach (Particle p in particles) if(p.tracking)
			{
				pen.Color = Color.FromArgb(0,0,255);
				gr.DrawEllipse(pen, Convert.ToInt32((p.x-p.width/2-x)/k+pictureBox1.Width/2), Convert.ToInt32((p.y-p.height/2-y)/k+pictureBox1.Height/2), Convert.ToInt32(p.width/k+1.5), Convert.ToInt32(p.height/k+1.5));
			}
			foreach (Particle c in clusters)
			{
				pen.Color = Color.FromArgb(255,0,0);
				gr.DrawEllipse(pen, Convert.ToInt32((c.x-c.width/2-x)/k+pictureBox1.Width/2), Convert.ToInt32((c.y-c.height/2-y)/k+pictureBox1.Height/2), Convert.ToInt32(c.width/k+1.5), Convert.ToInt32(c.height/k+1.5));
			}
			int n = 0;
			foreach (Particle p in padd)
			{
				//p.x = (Lx-pictureBox1.Width/2)*k+x;
				//p.y = (Ly-pictureBox1.Height/2)*k+y;
				p.Draw(gr,x,y,k,pictureBox1.Width,pictureBox1.Height,ColorMode);
				n++;
			}
			double vX1 = 0, vY1 = 0, n2 = 0;
			foreach (Particle p in particles) if(p.tracking)
			{
				vX1 += p.vX;
				vY1 += p.vY;
				n2++;
			}
			if(n2 != 0)
			{
				vX1 /= n2;
				vY1 /= n2;
			}
			if(n != 0) for(double i = 0, x1 = padd[0].x, y1 = padd[0].y, x2 = x1, y2 = y1, vX = Convert.ToDouble(Lx - dx)/25.0*k + vX1, vY = Convert.ToDouble(Ly - dy)/25.0*k + vY1; i < 256; i++)
			{
				double V = Math.Sqrt(vX*vX+vY*vY);
				x2 = x1;
				y2 = y1;
				for(int i1 = 0; i1 < 10; i1++)
				{
					foreach (Particle p2 in particles)
					{
						double R = Math.Sqrt((x1 - p2.x)*(x1 - p2.x) + (y1 - p2.y)*(y1 - p2.y));
						double sl = (padd[0].width + padd[0].height + p2.width + p2.height)/4;
						if(padd[0] != p2 && R > sl)
						{
							double а = mul * Math.Pow(R,exp);
							double ax = а * ((p2.x - x1) / R);
							double ay = а * ((p2.y - y1) / R);
							vX += ax;
							vY += ay;
						}
					}
					x1 += vX - vX1;
					y1 += vY - vY1;
				}
				pen.Color = Color.FromArgb(255-Convert.ToInt32(i),padd[0].color.Color.R,padd[0].color.Color.G,padd[0].color.Color.B);
				gr.DrawLine(pen,Convert.ToInt32((x1-x)/k+pictureBox1.Width/2),Convert.ToInt32((y1-y)/k+pictureBox1.Height/2),Convert.ToInt32((x2-x)/k+pictureBox1.Width/2),Convert.ToInt32((y2-y)/k+pictureBox1.Height/2));
				
			}
			if (addMode) gr.DrawEllipse(new Pen(Color.FromArgb(0, 255, 0)), Convert.ToInt32(dx-r/k), Convert.ToInt32(dy-r/k), Convert.ToInt32(2*r/k), Convert.ToInt32(2*r/k));
			pictureBox1.Image = bitmap;
		}
		void MainFormSizeChanged(object sender, EventArgs e)
		{
			if(pictureBox1.Width > 1 && pictureBox1.Height > 1)
			{
				bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
				gr = Graphics.FromImage(bitmap);
			}
		}
		void Form1_MouseWhel(object sender, MouseEventArgs e)
		{
			if (label2.Visible && e.Location.X > label2.Location.X && e.Location.X < label2.Location.X + label2.Width && e.Location.Y > label2.Location.Y && e.Location.Y < label2.Location.Y + label2.Height)
			{
				if (e.Delta > 0)
				{
					mul *= 1.35;
					foreach (Particle p in particles) { p.vX *= Math.Sqrt(1.35); p.vY *= Math.Sqrt(1.35); }
				}
				else
				{
					mul /= 1.35;
					foreach (Particle p in particles) { p.vX /= Math.Sqrt(1.35); p.vY /= Math.Sqrt(1.35); }
				}
			}
			else if(menu && addMode)
            {
				if (e.Delta > 0) r *= 1.35;
				else if (r > 0.0001) r /= 1.35;
				Draw();
			}
			else
			{
				if (e.Delta < 0) sk *= 1.35;
				else if (sk > 0.0001) sk /= 1.35;
				Draw();
			}
		}

		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if (textBox1.Visible)
			{
				foreach (Particle p in particles) { p.vX *= Convert.ToDouble(textBox1.Text) / Math.Pow(mul, 0.5); p.vY *= Convert.ToDouble(textBox1.Text) / Math.Pow(mul, 0.5); }
				mul = Convert.ToDouble(textBox1.Text) * Convert.ToDouble(textBox1.Text);
				textBox1.Visible = false;
			}
			else
			{
				bool i = true;
				if (e.Button == System.Windows.Forms.MouseButtons.Left) Add(e.Location);
				if (e.Button == System.Windows.Forms.MouseButtons.Middle && !trackingMode) foreach (Particle p in particles)
				{
					double xx = (Convert.ToDouble(e.Location.X - pictureBox1.Width / 2) * k + x),
					yy = (Convert.ToDouble(e.Location.Y - pictureBox1.Height / 2) * k + y);
					double R = Math.Sqrt((p.x - xx) * (p.x - xx) + (p.y - yy) * (p.y - yy));
					double sl = (p.width + p.height) / 2;
					if (R <= sl + 3 * k)
					{
						p.tracking = !p.tracking;
						if (i)
						{
							button3.Location = new Point(this.Width - button3X, this.Height - button3Y);
							Controls.Add(this.button3);
							Controls.SetChildIndex(button3, 0);
						}
						i = false;
					}
				}
				if (e.Button == System.Windows.Forms.MouseButtons.Middle && trackingMode)
				{
					double xx = (Convert.ToDouble(e.Location.X - pictureBox1.Width / 2) * k + x),
					yy = (Convert.ToDouble(e.Location.Y - pictureBox1.Height / 2) * k + y);
					double vX = 0, vY = 0, n = 0;
					foreach (Particle p in particles) if (p.tracking)
						{
							vX += p.vX;
							vY += p.vY;
							n++;
						}
					if (n != 0)
					{
						vX /= n;
						vY /= n;
					}
					pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
					Particle cluster = new Particle((e.Location.X - pictureBox1.Width / 2) * k + x, (e.Location.Y - pictureBox1.Height / 2) * k + y, 30, 30, 1, 0, 0, pen);
					cluster.vX = vX;
					cluster.vY = vY;
					clusters.Add(cluster);
				}
			}
		}
		private void label1_MouseUp(object sender, MouseEventArgs e) { PictureBox1MouseClick(sender, e); }
		private void pictureBox1_MouseUp(object sender, MouseEventArgs e) { PictureBox1MouseClick(sender, e); }

		void Add(Point e)
		{
			
			double vX = 0, vY = 0, n = 0;
			foreach (Particle p in particles) if(p.tracking)
			{
				vX += p.vX;
				vY += p.vY;
				n++;
			}
			if(n != 0)
			{
				vX /= n;
				vY /= n;
			}
			int n2 = 0;
			foreach (Particle p in padd) n2++;
			if (!addMode && n2 != 0)
			{
				padd[0].vX = Convert.ToDouble(Lx - e.X) / 25.0 * k + vX;
				padd[0].vY = Convert.ToDouble(Ly - e.Y) / 25.0 * k + vY;
				particles.Add(padd[0]);
				padd.Clear();
			}
			else
            {
				foreach (Particle p in padd)
                {
					p.vX = Convert.ToDouble(Lx - e.X) / 25.0 * k + vX;
					p.vY = Convert.ToDouble(Ly - e.Y) / 25.0 * k + vY;
					particles.Add(p);
				}
				padd.Clear();
			}
		}

        void PictureBox1MouseDown(object sender, MouseEventArgs e)
		{
			if(!textBox1.Visible)
			{
				if (e.Button == System.Windows.Forms.MouseButtons.Left)
				{
					Lx = e.Location.X;
					Ly = e.Location.Y;
					dx = e.Location.X;
					dy = e.Location.Y;
					pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
					if (!addMode) padd.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 10, 10, 1, 0, 0, pen));
					else
					{
						for (int i = Convert.ToInt32(textBox2.Text); i > 0; i--)
						{
							double lx = (Lx - pictureBox1.Width / 2) * k + x;
							double ly = (Ly - pictureBox1.Height / 2) * k + y;
							double px = rnd.Next(1000 * Convert.ToInt32(lx - r), 1000 * Convert.ToInt32(lx + r) + 1) / 1000;
							double py = rnd.Next(1000 * Convert.ToInt32(ly - r), 1000 * Convert.ToInt32(ly + r) + 1) / 1000;
							double R = Math.Pow((lx - px) * (lx - px) + (ly - py) * (ly - py), 0.5);
							while (R >= r)
							{
								px = rnd.Next(1000 * Convert.ToInt32(lx - r), 1000 * Convert.ToInt32(lx + r) + 1) / 1000;
								py = rnd.Next(1000 * Convert.ToInt32(ly - r), 1000 * Convert.ToInt32(ly + r) + 1) / 1000;
								R = Math.Pow((lx - px) * (lx - px) + (ly - py) * (ly - py), 0.5);
							}
							padd.Add(new Particle(px, py, 10, 10, 1, 0, 0, pen));
						}
					}
				}
				if (e.Button == System.Windows.Forms.MouseButtons.Right)
				{
					Lx = e.Location.X;
					Ly = e.Location.Y;
					bool a = true;
					foreach (Particle q in padd) a = false;
					if (a) foreach (Particle p in particles) p.tracking = false;
					if (a) clusters.Clear();
					padd.Clear();
					Controls.Remove(this.button3);
				}
			}
		}
        private void label1_MouseDown(object sender, MouseEventArgs e) { PictureBox1MouseDown(sender, e); }

		void PictureBox1MouseMove(object sender, MouseEventArgs e)
		{
			if (!textBox1.Visible)
			{
				dx = e.Location.X;
				dy = e.Location.Y;
				if (e.Button == System.Windows.Forms.MouseButtons.Right)
				{
					x += (Lx - dx) * k;
					y += (Ly - dy) * k;
					Lx = dx;
					Ly = dy;
				}
			}
		}
		private void label1_MouseMove(object sender, MouseEventArgs e) { PictureBox1MouseMove(sender, e); }

		void Button1Click(object sender, EventArgs e) //нажатие на кнопку "очистить"
		{
			particles.Clear();
			clusters.Clear();
			x = 0;
			y = 0;
			k = 1;
			sk = 1;
			mul = 1;
			exp = -2;
			trackingMode = false;
			Controls.Remove(this.button3);
		}

        void Button2Click(object sender, EventArgs e) //нажатие на кнопку "пауза"
		{
			Button2ClicEvent = true;
		}

        void Button2ClickF()
		{
			Button2ClicEvent = false;
			pause = !pause;
			if(pause)
			{
				button2.Text = "запустить";
				timer1.Stop();
			}
			else
			{
				button2.Text = "пауза";
				timer1.Start();
			}
		}

        void Timer2Tick(object sender, EventArgs e)
		{
			k = Math.Pow(sk * Math.Pow(k,9.0),0.1);
			double locX = 0, locY = 0, locVX = 0, locVY = 0;
			int n = 0;
			foreach (Particle p in particles) if(p.tracking)
			{
				locX += p.x;
				locY += p.y;
				locVX += p.vX;
				locVY += p.vY;
				n++;
			}
			foreach (Particle c in clusters)
			{
				locX += c.x;
				locY += c.y;
				locVX += c.vX;
				locVY += c.vY;
				n++;
			}
			if(n != 0)
			{
				locX /= n; locY /= n; locVX /= n; locVY /= n;
				sx = locX; sy = locY;
				if(!pause)
				{
					x = (sx + (x+locVX)*9)/10 ;
					y = (sy + (y+locVY)*9)/10 ;
				}
				else
				{
					x = (sx + x*9)/10;
					y = (sy + y*9)/10;
				}
			}
			//*
			foreach (Particle c in clusters) foreach (Particle p in particles)
			{
				double R = Math.Sqrt((c.x - p.x) * (c.x - p.x) + (c.y - p.y) * (c.y - p.y));
				double sl = (p.width + p.height) / 2;
				//*
				if(c != p && R != 0 && c.vX != 0 && p.vX != 0 && c.vY != 0 && p.vY != 0)
				{
					double svx1 = c.vX * (2 * R * R + 1 + p.vX / c.vX) / (2 * R * R + 2);
					double svy1 = c.vY * (2 * R * R + 1 + p.vY / c.vY) / (2 * R * R + 2);
					c.vX = svx1;
					c.vY = svy1;
					double sx1 = c.x * (2 * R * R + 1 + p.x / c.x) / (2 * R * R + 2);
					double sy1 = c.y * (2 * R * R + 1 + p.y / c.y) / (2 * R * R + 2);
					c.x = sx1;
					c.y = sy1;
				}//*/
				if (c != p && R > sl)
				{
					double а = mul * Math.Pow(R, exp);
					double ax = а * ((p.x - c.x) / R);
					double ay = а * ((p.y - c.y) / R);
					c.vX += ax;
					c.vY += ay;
					//*
					if(R < sl)
					{
						double svx = (c.vX + p.vX)/2;
						double svy = (c.vY + p.vY)/2;
						c.vX = ((sl - R/2)*svx + (R/2) * c.vX)/sl;
						c.vY = ((sl - R/2)*svy + (R/2) * c.vY)/sl;
					}//*/
				}
			}//*/
			for (bool i = true; i;)
			{
				i = false;
				foreach (Particle c1 in clusters)
				{
					foreach (Particle c2 in clusters)
					{
						double R = Math.Sqrt((c1.x - c2.x) * (c1.x - c2.x) + (c1.y - c2.y) * (c1.y - c2.y));
						if (R <= 5 && c1 != c2)
						{
							c1.x = (c1.x + c2.x) / 2;
							c1.y = (c1.y + c2.y) / 2;
							c1.vX = (c1.vX + c2.vY) / 2;
							c1.vY = (c1.vX + c2.vY) / 2;
							clusters.Remove(c2);
							i = true;
							break;
						}
					}
					if(i)break;
				}
            }
			foreach (Particle c in clusters) c.Move();
			Draw();
			Calculation();
			if(Button2ClicEvent) Button2ClickF();
		}
		void Color_calculation()
        {
			double n = 1;
			foreach (Particle p1 in particles)
			{
				double a = 0, b = 0;
				foreach (Particle p2 in particles)
				{
					double v = Math.Sqrt((p1.vX - p2.vX) * (p1.vX - p2.vX) + (p1.vY - p2.vY) * (p1.vY - p2.vY));
					double R = Math.Sqrt((p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y));
					if(R != 0)
					{
						a += v / R;
						b += 1 / R;
					}
				}
				double V = 0;
				if(b != 0) V = a / b / Math.Sqrt(mul);
				if(V >= 0*n && V < 1*n)
                {
					int r1 = Convert.ToInt32(((V-(0*n))/n*255 + (1.0-(V-(0*n))/n)*127)/1.0);
					int g1 = Convert.ToInt32(((V-(0*n))/n*  0 + (1.0-(V-(0*n))/n)*127)/1.0);
					int b1 = Convert.ToInt32(((V-(0*n))/n*  0 + (1.0-(V-(0*n))/n)*127)/1.0);
					p1.color2.Color = Color.FromArgb(r1, g1, b1);					   
				}																	   
				else{ if(V >= 1*n && V < 2*n)										   
                {																	   
					int r1 = Convert.ToInt32(((V-(1*n))/n*255 + (1.0-(V-(1*n))/n)*255)/1.0);
					int g1 = Convert.ToInt32(((V-(1*n))/n*255 + (1.0-(V-(1*n))/n)*  0)/1.0);
					int b1 = Convert.ToInt32(((V-(1*n))/n*  0 + (1.0-(V-(1*n))/n)*  0)/1.0);
					p1.color2.Color = Color.FromArgb(r1, g1, b1);					   
                }																	   
				else{ if(V >= 2*n && V < 3*n)										   
                {																	   
					int r1 = Convert.ToInt32(((V-(2*n))/n*255 + (1.0-(V-(2*n))/n)*255)/1.0);
					int g1 = Convert.ToInt32(((V-(2*n))/n*255 + (1.0-(V-(2*n))/n)*255)/1.0);
					int b1 = Convert.ToInt32(((V-(2*n))/n*255 + (1.0-(V-(2*n))/n)*  0)/1.0);
					p1.color2.Color = Color.FromArgb(r1, g1, b1);					   
                }																	   
				else{ if(V >= 3*n && V < 4*n)										   
                {																	   
					int r1 = Convert.ToInt32(((V-(3*n))/n*  0 + (1.0-(V-(3*n))/n)*255)/1.0);
					int g1 = Convert.ToInt32(((V-(3*n))/n*255 + (1.0-(V-(3*n))/n)*255)/1.0);
					int b1 = Convert.ToInt32(((V-(3*n))/n*255 + (1.0-(V-(3*n))/n)*255)/1.0);
					p1.color2.Color = Color.FromArgb(r1, g1, b1);					   
                }																	   
				else{ if(V >= 4*n && V < 5*n)										   
                {																	   
					int r1 = Convert.ToInt32(((V-(4*n))/n*  0 + (1.0-(V-(4*n))/n)*  0)/1.0);
					int g1 = Convert.ToInt32(((V-(4*n))/n*  0 + (1.0-(V-(4*n))/n)*255)/1.0);
					int b1 = Convert.ToInt32(((V-(4*n))/n*255 + (1.0-(V-(4*n))/n)*255)/1.0);
					p1.color2.Color = Color.FromArgb(r1, g1, b1);
                }
				else{ if(V >= 5*n)
                {
					p1.color2.Color = Color.FromArgb(0, 0, 255);
                }}}}}}
			}
        }
		void Button3Click(object sender, EventArgs e) //нажатие на кнопку "удалить"
		{
			Controls.Remove(this.button3);
			for(bool i = true; i ;)
			{
				i = false; int n = 0;
				foreach (Particle p in particles)
				{
					if(p.tracking)
					{
						particles.Remove(p);
						i = true;
						break;
					}
					n++;
				}
			}
		}

		private void button7_Click(object sender, EventArgs e) //нажатие на кнопку "настройки"
		{
			menu = !menu;
			if (menu)
			{
				button7.Text = "скрыть";
				button4.Visible = true;
				button5.Visible = true;
				button6.Visible = true;
			}
			else
			{
				button7.Text = "настройки";
				button4.Visible = false;
				button5.Visible = false;
				button6.Visible = false;
				label2.Visible  = false;
				textBox1.Visible = false;
				button8.Visible = false;
				button9.Visible = false;
				label3.Visible = false;
				textBox2.Visible = false;
				button10.Visible = false;
			}
		}

		private void button4_Click(object sender, EventArgs e) //нажатие на кнопку "настройки симуляции"
		{
			label2.Visible = true;
			button8.Visible = false;
			button9.Visible = false;
			label3.Visible = false;
			textBox2.Visible = false;
			button10.Visible = false;
		}

		private void button5_Click(object sender, EventArgs e) //нажатие на кнопку "настройки добавления"
		{
			button9.Visible = true;
			if (addMode)
			{
				Controls.SetChildIndex(textBox2, 0);
				label3.Visible = true;
				textBox2.Visible = true;
			}
			label2.Visible = false;
			textBox1.Visible = false;
			button8.Visible = false;
			button10.Visible = false;
		}

		private void button6_Click(object sender, EventArgs e) //нажатие на кнопку "настройки отслеживания"
		{
			button8.Visible = true;
			button10.Visible = true;
			label2.Visible = false;
			textBox1.Visible = false;
			button9.Visible = false;
			label3.Visible = false;
			textBox2.Visible = false;
		}

		private void label2_Click(object sender, EventArgs e) //нажатие на label "скорость времени"
		{
			textBox1.Visible = !textBox1.Visible;
			Controls.SetChildIndex(textBox1, 0);
			if (textBox1.Visible) textBox1.Text = "" + Math.Pow(mul, 0.5);
			else
			{
				foreach (Particle p in particles) { p.vX *= Convert.ToDouble(textBox1.Text) / Math.Pow(mul, 0.5); p.vY *= Convert.ToDouble(textBox1.Text) / Math.Pow(mul, 0.5); }
				mul = Convert.ToDouble(textBox1.Text)*Convert.ToDouble(textBox1.Text);
			}
		}

		private void button8_Click(object sender, EventArgs e) //нажатие на кнопку "режим отслеживания"
		{
			trackingMode = !trackingMode;
			if (trackingMode)
			{
				button8.Text = "режим отслеживания: скопления";
				foreach (Particle p in particles) if (p.tracking)
					{
						clusters.Add(new Particle(p.x, p.y, 30, 30, 1, p.vX, p.vY, new Pen(Color.FromArgb(0,0,0))));
					}
				foreach (Particle p in particles) p.tracking = false;
			}
			else { clusters.Clear(); button8.Text = "режим отслеживания: частицы"; }
		}

		private void button9_Click(object sender, EventArgs e) //нажатие на кнопку "добавить"
		{
			addMode = !addMode;
			if(addMode)
            {
				Controls.SetChildIndex(textBox2, 0);
				label3.Visible = true;
				textBox2.Visible = true;
				button9.Text = "добавить скопление";
			}
			else
            {
				label3.Visible = false;
				textBox2.Visible = false;
				button9.Text = "добавить частицу";
			}
		}

		private void button10_Click(object sender, EventArgs e) //нажатие на кнопку "цветовой режим"
		{
			ColorMode = !ColorMode;
			if (ColorMode) button10.Text = "цветовой режим температура";
			else button10.Text = "цветовой режим цвет";
		}
	}
}
