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
		double x;
		double y;
		double k;
		public MainForm()
		{
			InitializeComponent();
			this.MouseWheel += new MouseEventHandler(this.Form1_MouseWhel);
			x = 0;
			y = 0;
			k = 1;
			rnd = new Random();
			bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
			pen = new Pen(Color.FromArgb(127,0,255));
			gr = Graphics.FromImage(bitmap);
			gr.Clear(Color.White);
			timer1.Start();
			pictureBox1.Image = bitmap;
		}
		void Timer1Tick(object sender, EventArgs e)
		{
			foreach (Particle p in particles) p.Move();
			Draw();
		}
		void Draw()
		{
			gr.Clear(Color.White);
			foreach (Particle p in particles) p.Draw(gr,x,y,k,pictureBox1.Width,pictureBox1.Height);
			pictureBox1.Image = bitmap;
		}
		void MainFormSizeChanged(object sender, EventArgs e)
		{
			bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
			gr = Graphics.FromImage(bitmap);
		}
		void Form1_MouseWhel(object sender, MouseEventArgs e)
		{
			if (e.Delta < 0) k *= 1.35;
			else k /= 1.35;
			Draw();
		}
		void PictureBox1MouseClick(object sender, MouseEventArgs e)
		{
			if(e.Button == System.Windows.Forms.MouseButtons.Left) Add(e.Location);
		}
		void Add(Point e)
		{
			pen.Color = Color.FromArgb(rnd.Next(0,256),rnd.Next(0,256),rnd.Next(0,256));
			particles.Add(new Particle((e.X-pictureBox1.Width/2)*k,(e.Y-pictureBox1.Height/2)*k,10,10,(double)rnd.Next(-100,101)/100.0,(double)rnd.Next(-100,101)/100.0,pen));
		}
	}
}
