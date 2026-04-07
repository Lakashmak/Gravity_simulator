/*
 * Created by SharpDevelop.
 * User: И-207
 * Date: 19.04.2022
 * Time: 14:23
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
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
		int Lx, Ly, dx, dy;
		double x, y, k, sk, sx, sy;
		double mul = 1;
		double exp = -2;
		bool pause = false;
		bool Button2ClicEvent = false;
		int button3X;
		int button3Y;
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
		}
		void MainFormLoad(object sender, EventArgs e)
		{
			Controls.Remove(this.button3);
		}
		void Timer1Tick(object sender, EventArgs e)
		{
			foreach (Particle p1 in particles) foreach (Particle p2 in particles)
			{
				double R = Math.Pow((p1.x - p2.x)*(p1.x - p2.x) + (p1.y - p2.y)*(p1.y - p2.y), 0.5);
				double sl = (p1.width + p1.height + p2.width + p2.height)/4;
				if(p1 != p2 && R > sl)
				{
					double а = mul * Math.Pow(R,exp);
					double ax = а * ((p2.x - p1.x) / R);
					double ay = а * ((p2.y - p1.y) / R);
					p1.vX += ax;
					p1.vY += ay;
					/*
					if(R < sl)
					{
						double svx = (p1.vX + p2.vX)/2;
						double svy = (p1.vY + p2.vY)/2;
						p1.vX = ((sl - R/2)*svx + (R/2) * p1.vX)/sl;
						p1.vY = ((sl - R/2)*svy + (R/2) * p1.vY)/sl;
					}*/
				}
			}
			foreach (Particle p in particles) p.Move();
		}
		void Calculation()
		{
			double vX = 0, vY = 0, n = 0, n2 = 0;
			foreach (Particle p in particles) if(p.loc)
			{
				vX += p.vX;
				vY += p.vY;
				n++;
			}
			foreach (Particle p in particles) n2++;
			if(n == 0) label1.Text = "x: " + x +"\ny: " + y + "\nzoom: " + sk + "\nparticles: " + n2;
			else label1.Text = "x: " + sx +"\ny: " + sy + "\nzoom: " + sk + "\nparticles: " + n2 + "\nmass: " + n + "\nimpulseX: " + vX + "\nimpulseY: " + vY;
		}
		void Draw()
		{
			gr.Clear(Color.FromArgb(255,0,0,0));
			foreach (Particle p in particles) p.Draw(gr,x,y,k,pictureBox1.Width,pictureBox1.Height);
			foreach (Particle p in particles) if(p.loc)
			{
				pen.Color = Color.FromArgb(0,0,255);
				gr.DrawEllipse(pen, Convert.ToInt32((p.x-p.width/2-x)/k+pictureBox1.Width/2), Convert.ToInt32((p.y-p.height/2-y)/k+pictureBox1.Height/2), Convert.ToInt32(p.width/k+1.5), Convert.ToInt32(p.height/k+1.5));
			}
			int n = 0;
			foreach (Particle p in padd)
			{
				p.x = (Lx-pictureBox1.Width/2)*k+x;
				p.y = (Ly-pictureBox1.Height/2)*k+y;
				p.Draw(gr,x,y,k,pictureBox1.Width,pictureBox1.Height);
				n++;
			}
			double vX1 = 0, vY1 = 0, n2 = 0;
			foreach (Particle p in particles) if(p.loc)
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
				double V = Math.Pow(vX*vX+vY*vY, 0.5);
				x2 = x1;
				y2 = y1;
				for(int i1 = 0; i1 < 10; i1++)
				{
					foreach (Particle p1 in padd) foreach (Particle p2 in particles)
					{
						double R = Math.Pow((x1 - p2.x)*(x1 - p2.x) + (y1 - p2.y)*(y1 - p2.y), 0.5);
						double sl = (p1.width + p1.height + p2.width + p2.height)/4;
						if(p1 != p2 && R > sl)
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
				pen.Color = Color.FromArgb(255-Convert.ToInt32(i),padd[0].pen.Color.R,padd[0].pen.Color.G,padd[0].pen.Color.B);
				gr.DrawLine(pen,Convert.ToInt32((x1-x)/k+pictureBox1.Width/2),Convert.ToInt32((y1-y)/k+pictureBox1.Height/2),Convert.ToInt32((x2-x)/k+pictureBox1.Width/2),Convert.ToInt32((y2-y)/k+pictureBox1.Height/2));
				
			}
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
			if (e.Delta < 0) sk *= 1.35;
			else if(sk > 0.0001) sk /= 1.35;
			Draw();
		}
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			bool i = true;
			if(e.Button == System.Windows.Forms.MouseButtons.Left) Add(e.Location);
			if(e.Button == System.Windows.Forms.MouseButtons.Middle) foreach(Particle p in particles)
			{
				double xx = (Convert.ToDouble(e.Location.X-pictureBox1.Width/2)*k+x),
				yy = (Convert.ToDouble(e.Location.Y-pictureBox1.Height/2)*k+y);
				double R = Math.Pow((p.x - xx)*(p.x - xx) + (p.y - yy)*(p.y - yy), 0.5);
				double sl = (p.width + p.height)/2;
				if(R <= sl+3*k)
				{
					p.loc = !p.loc;
					if(i)
					{
						button3.Location = new Point(this.Width - button3X, this.Height - button3Y);
						Controls.Add(this.button3);
						Controls.SetChildIndex(button3, 0);
					}
					i = false;
				}
			}
		}
		void Add(Point e)
		{
			double vX = 0, vY = 0, n = 0;
			foreach (Particle p in particles) if(p.loc)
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
			padd[0].vX = Convert.ToDouble(Lx - e.X)/25.0*k + vX;
			padd[0].vY = Convert.ToDouble(Ly - e.Y)/25.0*k + vY;
			particles.Add(padd[0]);
			padd.Clear();
		}
		void PictureBox1MouseDown(object sender, MouseEventArgs e)
		{
			if(e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				Lx = e.Location.X;
				Ly = e.Location.Y;
				dx = e.Location.X;
				dy = e.Location.Y;
				pen.Color = Color.FromArgb(rnd.Next(0,256),rnd.Next(0,256),rnd.Next(0,256));
				padd.Add(new Particle((Lx-pictureBox1.Width/2)*k+x,(Ly-pictureBox1.Height/2)*k+y,10,10,0,0,pen));
			}
			if(e.Button == System.Windows.Forms.MouseButtons.Right)
			{
				Lx = e.Location.X;
				Ly = e.Location.Y;
				bool a = true;
				foreach (Particle q in padd) a = false;
				if(a) foreach(Particle p in particles) p.loc = false;
				padd.Clear();
				Controls.Remove(this.button3);
			}
		}
		void PictureBox1MouseMove(object sender, MouseEventArgs e)
		{
			if(e.Button == System.Windows.Forms.MouseButtons.Right)
			{
				dx = e.Location.X;
				dy = e.Location.Y;
				x += (Lx - dx) * k;
				y += (Ly - dy) * k;
				Lx = dx;
				Ly = dy;
			}
			if(e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				dx = e.Location.X;
				dy = e.Location.Y;
			}
		}
		void Button1Click(object sender, EventArgs e)
		{
			particles.Clear();
			x = 0;
			y = 0;
			k = 1;
			sk = 1;
			Controls.Remove(this.button3);
		}
		void Button2Click(object sender, EventArgs e)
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
			foreach (Particle p in particles) if(p.loc)
			{
				locX += p.x;
				locY += p.y;
				locVX += p.vX;
				locVY += p.vY;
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
			Draw();
			Calculation();
			if(Button2ClicEvent) Button2ClickF();
		}
		void Button3Click(object sender, EventArgs e)
		{
			Controls.Remove(this.button3);
			for(bool i = true; i ;)
			{
				i = false; int n = 0;
				foreach (Particle p in particles)
				{
					if(p.loc)
					{
						particles.Remove(p);
						i = true;
						break;
					}
					n++;
				}
			}
		}
	}
}
