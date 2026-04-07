using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace bbb
{
	public partial class MainForm : Form
	{
//добавление глобальных переменных
        Random rnd;	   //рандом
        Graphics gr;   //инструменты для рисования
		Pen pen;	   //инструменты для рисования
		Bitmap bitmap; //инструменты для рисования
		List<Particle> particles = new List<Particle>(); //массив частиц
		List<Particle> padd = new List<Particle>();		 //массив добавляемых частиц
		List<Particle> clusters = new List<Particle>();  //массив выделений скоплений
		int    Lx, Ly, //кординаты нажития на экран
			   eX, eY; //предидущие кординаты курсора
		double dx, dy; //изменение кординат нажития на экран
		double x, y,        //положения камеры
			   k,           //масштаб
			   sk,          //предел мастаба (нужно для плавного масштабирования)
			   sx, sy,      //пределы положения камеры (нужно для отображения данных)
			   r,           //радиус курсора
			   dv;			//коэфициент изменения скорости добавляемой частицы
		double mul = 1;		//коэффициент силы притяжения
		double exp = -2;    //степень зависимости от расстояния
		bool pause = false;			   //наличие паузы
		bool Button2ClicEvent = false; //нажатие на кнопку паузы (нужно что-бы не возникало ошибок)
		bool menu = false;			   //открытость настроек
		bool trackingMode = false;	   //режим отслеживания скоплений
		bool addMode = false;		   //режим добавления
		bool ColorMode = true;         //цветовой режим
		bool RndColorMode = false;     //разность цветов частиц добавляемого скопления
		bool VilocityMode = true;	   //скоростной режим спавна
		bool trackingVisible = true;   //отображение выделений
		int button3X, button3Y; //кординаты кнопки "удалить"

//запуск программы
		public MainForm()
		{
			InitializeComponent();
			this.MouseWheel += new MouseEventHandler(this.Form1_MouseWhel); //событие вращения колёсика мыши
			button3X = this.Width - button3.Location.X;  //кординаты кнопки "удалить"
			button3Y = this.Height - button3.Location.Y; //кординаты кнопки "удалить"
			x = 0;  //выставление начальных значений
			y = 0;  //выставление начальных значений
			k = 1;  //выставление начальных значений
			sk = 1; //выставление начальных значений
			r = 15; //выставление начальных значений
			dv = 1; //выставление начальных значений
			rnd = new Random();											//создание экземпляров
			bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height); //создание экземпляров
			pen = new Pen(Color.FromArgb(127,0,255));					//создание экземпляров
			gr = Graphics.FromImage(bitmap);                            //создание экземпляров
			gr.Clear(Color.White);		//заливка фона
			pictureBox1.Image = bitmap; //заливка фона
			timer1.Start(); //запуск таймеров
			timer2.Start(); //запуск таймеров
			label1.Parent = pictureBox1;		  //добавление прозрачности надписям
			label1.BackColor = Color.Transparent; //добавление прозрачности надписям
			label2.Parent = pictureBox1;		  //добавление прозрачности надписям
			label2.BackColor = Color.Transparent; //добавление прозрачности надписям
			label3.Parent = pictureBox1;		  //добавление прозрачности надписям
			label3.BackColor = Color.Transparent; //добавление прозрачности надписям
		} //MainForm()

		void MainFormLoad(object sender, EventArgs e)
		{
			Controls.Remove(this.button3); //удаление кнопки "удалить"
		} //MainFormLoad()

//таймеры
		void Timer1Tick(object sender, EventArgs e) //расчёт движений
		{
			for(bool i = true; i;) //расчёт поглащений
            {
				i = false;
				foreach (Particle p1 in particles){ 
				foreach (Particle p2 in particles)
				if (p1 != p2)
				{
					double R = Math.Sqrt((p1.x - p2.x)*(p1.x - p2.x) + (p1.y - p2.y)*(p1.y - p2.y));
					double V = Math.Sqrt((p1.vX - p2.vX)*(p1.vX - p2.vX) + (p1.vY - p2.vY)*(p1.vY - p2.vY));
					if (R < 0.01 && V < 0.1)
					{
						p1.x = (p1.x + p2.x) / 2;
						p1.y = (p1.y + p2.y) / 2;
						p1.vX = (p1.vX*p1.mass + p2.vX*p2.mass) / (p1.mass + p2.mass);
						p1.vX = (p1.vY*p1.mass + p2.vY*p2.mass) / (p1.mass + p2.mass);
						p1.color.Color = Color.FromArgb(Convert.ToInt32((p1.color.Color.R*p1.mass + p2.color.Color.R*p2.mass)/(p1.mass+p2.mass)), 
														Convert.ToInt32((p1.color.Color.G*p1.mass + p2.color.Color.G*p2.mass)/(p1.mass+p2.mass)), 
														Convert.ToInt32((p1.color.Color.B*p1.mass + p2.color.Color.B*p2.mass)/(p1.mass+p2.mass)));
						p1.tracking = p1.tracking || p2.tracking;
						p1.width = Math.Sqrt(p1.width * p1.width + p2.width * p2.width);
						p1.height = Math.Sqrt(p1.height * p1.height + p2.height * p2.height);
						p1.mass += p2.mass;
						i = true;
						particles.Remove(p2);
						break;
					}
				} if(i) break; }
			} //расчёт поглащений
			foreach (Particle p1 in particles) foreach (Particle p2 in particles) //расчёт взаимодействий
			{
				double R = Math.Sqrt((p1.x - p2.x)*(p1.x - p2.x) + (p1.y - p2.y)*(p1.y - p2.y)); //расстояние
				double sl = (p1.width + p1.height + p2.width + p2.height)/4;					 //средний размер
				if (R != 0 && p1 != p2)// && R > l) //расчёт гравитации
					{
					double а = mul * p2.mass * (Math.Pow(R,exp)) / (2048 * Math.Pow(R,exp-2) + 1);
					double ax = а * ((p2.x - p1.x) / R);
					double ay = а * ((p2.y - p1.y) / R);
					p1.vX += ax;
					p1.vY += ay;
				}
				if (R != 0 && p1 != p2)// && R > sl) //расчёт кубического отталкивания
				{
					double а = -16 * mul * p2.mass * Math.Pow(R,exp-1) / (2048 * Math.Pow(R,exp-2) + 1);
					double ax = а * ((p2.x - p1.x) / R);
					double ay = а * ((p2.y - p1.y) / R);
					p1.vX += ax;
					p1.vY += ay;
				}
				/* //переключатель кода
				if(p1 != p2 && R < sl)
				{
					double svx = (p1.svX + p2.svX)/2;
					double svy = (p1.svY + p2.svY)/2;
					p1.vX = ((sl - R)*svx + (R) * p1.svX)/sl;
					p1.vY = ((sl - R)*svy + (R) * p1.svY)/sl;
				}
				/*///*
				if(R < 2 * sl && p1 != p2 && R < sl && R != 0 && p1.vX != 0 && p2.vX != 0 && p1.vY != 0 && p2.vY != 0) //расчёт остывания
				{
					double svx1 = p1.vX * (2 * R * R + 1 + p2.vX * p2.mass / p1.vX / p1.mass) / (2 * R * R + 2);
					double svx2 = p2.vX * (2 * R * R + 1 + p1.vX * p1.mass / p2.vX / p2.mass) / (2 * R * R + 2);
					double svy1 = p1.vY * (2 * R * R + 1 + p2.vY * p2.mass / p1.vY / p1.mass) / (2 * R * R + 2);
					double svy2 = p2.vY * (2 * R * R + 1 + p1.vY * p1.mass / p2.vY / p2.mass) / (2 * R * R + 2);
					p1.vX += mul *(svx1 - p1.vX) / (2048 * Math.Pow(R,exp-2) + 1) * 0.01;
					p1.vY += mul *(svy1 - p1.vY) / (2048 * Math.Pow(R,exp-2) + 1) * 0.01;
					p2.vX += mul *(svx2 - p2.vX) / (2048 * Math.Pow(R,exp-2) + 1) * 0.01;
					p2.vY += mul *(svy2 - p2.vY) / (2048 * Math.Pow(R,exp-2) + 1) * 0.01;
				}//*/
			} //расчёт взаимодействий
			foreach (Particle p in particles) p.Move();
		} //Timer1Tick() расчёт движений

		void Timer2Tick(object sender, EventArgs e) //расчёт отрисовки
		{
			k = Math.Pow(sk * Math.Pow(k,9.0),0.1); //плавное изменение мастаба
			double x2 = x, y2 = y; //дубликаты кординат камеры
			double locX = 0, locY = 0, locVX = 0, locVY = 0, locM = 0;
			int n = 0;
			foreach (Particle p in particles) if(p.tracking) //расчёт импульса и массы выделеных частиц
			{
				locX += p.x * p.mass;
				locY += p.y * p.mass;
				locVX += p.vX * p.mass;
				locVY += p.vY * p.mass;
				locM += p.mass;
				n++;
			}
			foreach (Particle c in clusters) //расчёт импульса и массы выделеных скоплений
			{
				locX += c.x * c.mass;
				locY += c.y * c.mass;
				locVX += c.vX * c.mass;
				locVY += c.vY * c.mass;
				locM += c.mass;
				n++;
			}
			if(n != 0) //обновление кординат камеры
			{
				locX /= locM; locY /= locM; locVX /= locM; locVY /= locM;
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
            foreach (Particle p in padd) //обновление положения добавляемых частиц
            {
				p.x += x - x2;
				p.y += y - y2;
			}
			//*
			foreach (Particle c in clusters) foreach (Particle p in particles) //расчёт движения кластеров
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
			for (bool i = true; i;) //объединение выделений кластеров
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
							c1.vX = (c1.vX * c1.mass + c2.vX * c2.mass) / (c1.mass + c2.mass);
							c1.vX = (c1.vY * c1.mass + c2.vY * c2.mass) / (c1.mass + c2.mass);
							c1.mass += c2.mass;
							clusters.Remove(c2);
							i = true;
							break;
						}
					}
					if(i)break;
				}
            }
			if(!pause) foreach (Particle c in clusters) c.Move();
			Draw();
			Calculation();
			if(Button2ClicEvent) Button2ClickF();
		} //Timer2Tick() расчёт отрисовки

//функции

		void Button2ClickF() //функция переключения паузы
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
		} //Button2ClickF() //функция переключения паузы

		void Calculation() //вывод данных
		{
			double vX = 0, vY = 0, n = 0, n2 = 0, m = 0, m2 = 0;
			foreach (Particle p in particles) if(p.tracking)
			{
				vX += p.vX * p.mass;
				vY += p.vY * p.mass;
				m += p.mass;
				n++;
			}
			foreach (Particle c in clusters)
			{
				vX += c.vX * c.mass;
				vY += c.vY * c.mass;
				m += c.mass;
				n++;
			}
			foreach (Particle p in particles) n2++;
			foreach (Particle p in particles) m2+=p.mass;
			if (n == 0) label1.Text = "x: " +  x +"\ny: " +  y + "\nмасштаб: " + sk + "\nвсего частиц: " + n2 + "\nвсего массы: " + m2;
			else		label1.Text = "x: " + sx +"\ny: " + sy + "\nмасштаб: " + sk + "\nвсего частиц: " + n2 + "\nвсего массы: " + m2 + "\nвыделено: " + n + "\nмасса: " + m + "\nимпульс по x: " + vX + "\nимпульс по y: " + vY;
			label2.Text = "скорость времени: " + Math.Sqrt(mul);
		} //Calculation() //вывод данных

		void Draw() //отрисовка
		{
			//pen.Color = Color.FromArgb(64,0,0,0);
			//gr.FillRectangle(pen.Brush,0,0,pictureBox1.Width,pictureBox1.Height); 
			gr.Clear(Color.FromArgb(0,0,0)); //очистка фона
			if (ColorMode) Color_calculation(); //расчёт цвета в температурном режиме отображения
			foreach (Particle p in particles) p.Draw(gr,x,y,k,pictureBox1.Width,pictureBox1.Height,ColorMode); //отрисовка частиц
			if (trackingVisible) foreach (Particle p in particles) if(p.tracking) //отрисовка выделений частиц
			{
				pen.Color = Color.FromArgb(0,0,255); //цвет обводки
				gr.DrawEllipse(pen, Convert.ToInt32((p.x-p.width/2-x)/k+pictureBox1.Width/2), Convert.ToInt32((p.y-p.height/2-y)/k+pictureBox1.Height/2), Convert.ToInt32(p.width/k+1.5), Convert.ToInt32(p.height/k+1.5));
			}
			if (trackingVisible) foreach (Particle c in clusters) //отрисовка выделений скоплений
			{
				pen.Color = Color.FromArgb(255,0,0); //цвет обводки
				gr.DrawEllipse(pen, Convert.ToInt32((c.x-c.width/2-x)/k+pictureBox1.Width/2), Convert.ToInt32((c.y-c.height/2-y)/k+pictureBox1.Height/2), Convert.ToInt32(c.width/k+1.5), Convert.ToInt32(c.height/k+1.5));
			}
			int n = 0; //колличество добавляемых частиц
			foreach (Particle p in padd) //отрисовка добавляемых частиц
			{
				//p.x = (Lx-pictureBox1.Width/2)*k+x;
				//p.y = (Ly-pictureBox1.Height/2)*k+y;
				p.Draw(gr,x,y,k,pictureBox1.Width,pictureBox1.Height,ColorMode);
				n++;
			}
			double vX1 = 0, vY1 = 0, n2 = 0; //импульсы и масса выделеных частиц
			foreach (Particle p in particles) if(p.tracking) //подсчёт скоростей выделеных частиц
			{
				vX1 += p.vX * p.mass;
				vY1 += p.vY * p.mass;
				n2 += p.mass;
			}
			foreach (Particle c in clusters) //подсчёт скоростей выделеных скоплений
			{
				vX1 += c.vX * c.mass;
				vY1 += c.vY * c.mass;
				n2 += c.mass;
			}
			if(n2 != 0)
			{
				vX1 /= n2;
				vY1 /= n2;
			}
			//расчёт траекторий
			if(n != 0 && VilocityMode) for(double i = 0, x1 = padd[0].x, y1 = padd[0].y, x2 = x1, y2 = y1, vX = Convert.ToDouble(Lx - dx)/25.0*k + vX1, vY = Convert.ToDouble(Ly - dy)/25.0*k + vY1; i < 256; i++)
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
						/*
						if(padd[0] != p2 && R > sl)
						{
							double а = mul * Math.Pow(R,exp);
							double ax = а * ((p2.x - x1) / R);
							double ay = а * ((p2.y - y1) / R);
							vX += ax;
							vY += ay;
						}
						/*/
						if (R != 0)// && R > l)
						{
							double а = mul * p2.mass * (Math.Pow(R, exp)) / (2048 * Math.Pow(R, exp - 2) + 1);
							double ax = а * ((p2.x - x1) / R);
							double ay = а * ((p2.y - y1) / R);
							vX += ax;
							vY += ay;
						}
						if (R != 0)// && R > sl)
						{
							double а = -16 * mul * p2.mass * Math.Pow(R, exp - 1) / (2048 * Math.Pow(R, exp - 2) + 1);
							double ax = а * ((p2.x - x1) / R);
							double ay = а * ((p2.y - y1) / R);
							vX += ax;
							vY += ay;
						}
						if (R < 2 * sl  && R < sl && R != 0 && vX != 0 && p2.vX != 0 && vY != 0 && p2.vY != 0)
						{
							double svx1 = vX * (2 * R * R + 1 + p2.vX * p2.mass / vX / padd[0].mass) / (2 * R * R + 2);
							double svx2 = p2.vX * (2 * R * R + 1 + vX * padd[0].mass / p2.vX / p2.mass) / (2 * R * R + 2);
							double svy1 = vY * (2 * R * R + 1 + p2.vY * p2.mass / vY / padd[0].mass) / (2 * R * R + 2);
							double svy2 = p2.vY * (2 * R * R + 1 + vY * padd[0].mass / p2.vY / p2.mass) / (2 * R * R + 2);
							vX += mul * (svx1 - vX) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
							vY += mul * (svy1 - vY) / (2048 * Math.Pow(R, exp - 2) + 1) * 0.01;
						}
						//*/
					}
					x1 += vX - vX1;
					y1 += vY - vY1;
				} //отрисовка траекторий
				if(!ColorMode) pen.Color = Color.FromArgb(255-Convert.ToInt32(i),padd[0].color.Color.R,padd[0].color.Color.G,padd[0].color.Color.B);
				else		   pen.Color = Color.FromArgb(255-Convert.ToInt32(i),padd[0].color2.Color.R,padd[0].color2.Color.G,padd[0].color2.Color.B);
				gr.DrawLine(pen,Convert.ToInt32((x1-x)/k+pictureBox1.Width/2),Convert.ToInt32((y1-y)/k+pictureBox1.Height/2),Convert.ToInt32((x2-x)/k+pictureBox1.Width/2),Convert.ToInt32((y2-y)/k+pictureBox1.Height/2));
				
			} //курсор добавления
			if (addMode) gr.DrawEllipse(new Pen(Color.FromArgb(0, 255, 0)), Convert.ToInt32(dx-r/k), Convert.ToInt32(dy-r/k), Convert.ToInt32(2*r/k), Convert.ToInt32(2*r/k));
			pictureBox1.Image = bitmap;
		} //Draw() отрисовка

		void Add(Point e) //добавление частицы
		{
			dv = 1;
			double vX = 0, vY = 0, n = 0;
			foreach (Particle p in particles) if(p.tracking)
			{
				vX += p.vX * p.mass;
				vY += p.vY * p.mass;
				n += p.mass;
			}
			foreach (Particle c in clusters)
			{
				vX += c.vX * c.mass;
				vY += c.vY * c.mass;
				n += c.mass;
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
				padd[0].vX = Convert.ToDouble(Lx - dx) / 25.0 * k + vX;
				padd[0].vY = Convert.ToDouble(Ly - dy) / 25.0 * k + vY;
				particles.Add(padd[0]);
				padd.Clear();
			}
			else
            {
				foreach (Particle p in padd)
                {
					p.vX = Convert.ToDouble(Lx - dx) / 25.0 * k + vX;
					p.vY = Convert.ToDouble(Ly - dy) / 25.0 * k + vY;
					particles.Add(p);
				}
				padd.Clear();
			}
		} //Add() добавление частицы

		void Color_calculation() //расчёт цвета в температурном режиме отображения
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
						a += v / R / R;
						b += 1 / R / R;
					}
				}
				double V = 0;
				if(b != 0) V = a / b / Math.Sqrt(mul);
				if(V >= 0*n && V < 1*n)
                {
					int r1 = Convert.ToInt32(((V-(0*n))/n*255 + (1.0-(V-(0*n))/n)*p1.color.Color.R/4)/1.0);
					int g1 = Convert.ToInt32(((V-(0*n))/n*  0 + (1.0-(V-(0*n))/n)*p1.color.Color.G/4)/1.0);
					int b1 = Convert.ToInt32(((V-(0*n))/n*  0 + (1.0-(V-(0*n))/n)*p1.color.Color.B/4)/1.0);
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
		} //Color_calculation() расчёт цвета в температурном режиме отображения

//события
		void MainFormSizeChanged(object sender, EventArgs e) //изменение размера окна
		{
			if(pictureBox1.Width > 1 && pictureBox1.Height > 1)
			{
				bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
				gr = Graphics.FromImage(bitmap);
			}
		} //MainFormSizeChanged() изменение размера окна

		void Form1_MouseWhel(object sender, MouseEventArgs e) //вращение колёсика мыши
		{
			if (label2.Visible && e.Location.X > label2.Location.X && e.Location.X < label2.Location.X + label2.Width && e.Location.Y > label2.Location.Y && e.Location.Y < label2.Location.Y + label2.Height)
			{ //изменение скорости времени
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
			else if (padd.Count != 0) //изменение скорости изменения скорости добавляемой частицы или скопления
            {
				if (e.Delta > 0) dv *= 1.35;
				else if (dv > 0.0001) dv /= 1.35;
				Draw();
			}
			else if(menu && addMode) //изменение размера курсора
            {
				if (e.Delta > 0) r *= 1.35;
				else if (r > 0.0001) r /= 1.35;
				Draw();
			}
			else //изменение мастаба
			{
				if (e.Delta < 0) sk *= 1.35;
				else if (sk > 0.0001) sk /= 1.35;
				Draw();
			}
		} //Form1_MouseWhel() вращение колёсика мыши

		//нажатие кнопки мыши
		void label1_MouseDown(object sender, MouseEventArgs e) { PictureBox1MouseDown(sender, e); }
		void PictureBox1MouseDown(object sender, MouseEventArgs e)
		{
			if (!textBox1.Visible)
			{
				if (e.Button == System.Windows.Forms.MouseButtons.Left)
				{
					Lx = e.Location.X;
					Ly = e.Location.Y;
					dx = e.Location.X;
					dy = e.Location.Y;
					eX = e.Location.X;
					eY = e.Location.Y;
					pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
					padd.Add(new Particle((Lx - pictureBox1.Width / 2) * k + x, (Ly - pictureBox1.Height / 2) * k + y, 10, 10, 1, 0, 0, pen));
					if (addMode)
					{
						for (int i = Convert.ToInt32(textBox2.Text); i > 1; i--)
						{
							if (RndColorMode) pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
							double lx = (Lx - pictureBox1.Width / 2) * k + x;
							double ly = (Ly - pictureBox1.Height / 2) * k + y;
							double px = rnd.Next(1000 * Convert.ToInt32((lx - r) / sk), 1000 * Convert.ToInt32((lx + r) / sk) + 1) / 1000;
							double py = rnd.Next(1000 * Convert.ToInt32((ly - r) / sk), 1000 * Convert.ToInt32((ly + r) / sk) + 1) / 1000;
							double R = Math.Pow((lx - px) * (lx - px) + (ly - py) * (ly - py), 0.5);
							int j = 0;
							while (R >= r && j < 1000)
							{
								px = rnd.Next(1000 * Convert.ToInt32(lx - r), 1000 * Convert.ToInt32(lx + r) + 1) / 1000;
								py = rnd.Next(1000 * Convert.ToInt32(ly - r), 1000 * Convert.ToInt32(ly + r) + 1) / 1000;
								R = Math.Pow((lx - px) * (lx - px) + (ly - py) * (ly - py), 0.5);
								j++;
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
		} //MouseDown() нажатие кнопки мыши

		//движение мыши
		void label1_MouseMove(object sender, MouseEventArgs e) { PictureBox1MouseMove(sender, e); }
		void PictureBox1MouseMove(object sender, MouseEventArgs e) 
		{
			//label1.Text = "" + e.Location;
			if (!textBox1.Visible)
			{
				if (padd.Count != 0 && VilocityMode)
				{
					dx += (e.Location.X - eX) * dv;
					dy += (e.Location.Y - eY) * dv;
					eX = e.Location.X;
					eY = e.Location.Y;
				}
				else if (VilocityMode || e.Button != System.Windows.Forms.MouseButtons.Left)
				{
					dx = e.Location.X;
					dy = e.Location.Y;
				}
                else
                {
					Lx = e.Location.X;
					Ly = e.Location.Y;
					dx = e.Location.X;
					dy = e.Location.Y;
					foreach (Particle p in padd)
                    {
						p.x = (Lx - pictureBox1.Width / 2) * k + x;
						p.y = (Ly - pictureBox1.Height / 2) * k + y;
					}
				}
				if (e.Button == System.Windows.Forms.MouseButtons.Right || Convert.ToInt32(e.Button) == 3145728 || Convert.ToInt32(e.Button) == 6291456 || Convert.ToInt32(e.Button) == 7340032)
				{
					x += (Lx - dx) * k;
					y += (Ly - dy) * k;
					Lx = (int)dx;
					Ly = (int)dy;
				}
			}
		} //MouseMove() движение мыши

		//отпускание кнопки мыши
		void label1_MouseUp(object sender, MouseEventArgs e) { PictureBox1MouseClick(sender, e); }
		void pictureBox1_MouseUp(object sender, MouseEventArgs e) { PictureBox1MouseClick(sender, e); }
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
					double vX = 0, vY = 0;
					double ax = 0, ay = 0, b = 0;
					foreach (Particle p2 in particles)
					{
						double R = Math.Sqrt((xx - p2.x) * (xx - p2.x) + (yy - p2.y) * (yy - p2.y));
						if (R != 0)
						{
							ax += (p2.vX * p2.mass) / R / R;
							ay += (p2.vY * p2.mass) / R / R;
							b += 1 / R / R;
						}
					}
					if (b != 0) vX = ax / b / Math.Sqrt(mul);
					if (b != 0) vY = ay / b / Math.Sqrt(mul);
					pen.Color = Color.FromArgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
					Particle cluster = new Particle(xx, yy, 30, 30, 1, vX, vY, pen);
					clusters.Add(cluster);
				}
			}
		} //MouseUp() отпускание кнопки мыши

        //кнопки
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
		} //Button1Click() нажатие на кнопку "очистить"

		void Button2Click(object sender, EventArgs e) //нажатие на кнопку "пауза"
		{
			Button2ClicEvent = true;
		} //Button2Click() нажатие на кнопку "пауза"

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
		} //Button3Click() нажатие на кнопку "удалить"

		private void button4_Click(object sender, EventArgs e) //нажатие на кнопку "настройки симуляции"
		{
			label2.Visible = true;
			button8.Visible = false;
			button9.Visible = false;
			label3.Visible = false;
			textBox2.Visible = false;
			button10.Visible = false;
			button11.Visible = false;
			button13.Visible = false;
			button14.Visible = false;
		} //button4_Click() нажатие на кнопку "настройки симуляции"

		private void button5_Click(object sender, EventArgs e) //нажатие на кнопку "настройки добавления"
		{
			button9.Visible = true;
			button13.Visible = true;
			if (addMode)
			{
				Controls.SetChildIndex(textBox2, 0);
				label3.Visible = true;
				textBox2.Visible = true;
				button11.Visible = true;
			}
			label2.Visible = false;
			textBox1.Visible = false;
			button8.Visible = false;
			button10.Visible = false;
			button14.Visible = false;
		} //button5_Click() нажатие на кнопку "настройки добавления"

		private void button6_Click(object sender, EventArgs e) //нажатие на кнопку "настройки отображения"
		{
			button8.Visible = true;
			button10.Visible = true;
			button14.Visible = true;
			label2.Visible = false;
			textBox1.Visible = false;
			button9.Visible = false;
			label3.Visible = false;
			textBox2.Visible = false;
			button11.Visible = false;
			button13.Visible = false;
		} //button6_Click() нажатие на кнопку "настройки отображения"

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
				button11.Visible = false;
				button13.Visible = false;
				button14.Visible = false;
			}
		} //button7_Click() нажатие на кнопку "настройки"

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
		} //button8_Click() нажатие на кнопку "режим отслеживания"

		private void button9_Click(object sender, EventArgs e) //нажатие на кнопку "добавить"
		{
			addMode = !addMode;
			if(addMode)
            {
				Controls.SetChildIndex(textBox2, 0);
				label3.Visible = true;
				textBox2.Visible = true;
				button11.Visible = true;
				button9.Text = "добавить скопление";
				r = 15;
			}
			else
            {
				label3.Visible = false;
				textBox2.Visible = false;
				button11.Visible = false;
				button9.Text = "добавить частицу";
			}
		} //button9_Click() нажатие на кнопку "добавить"

		private void button10_Click(object sender, EventArgs e) //нажатие на кнопку "цветовой режим"
		{
			ColorMode = !ColorMode;
			if (ColorMode) button10.Text = "цветовой режим температура";
			else button10.Text = "цветовой режим цвет";
		} //button10_Click() нажатие на кнопку "цветовой режим"

		private void button11_Click(object sender, EventArgs e) //нажатие на кнопку "цвет"
		{
			RndColorMode = !RndColorMode;
			if (RndColorMode) button11.Text = "цвет: разный";
			else button11.Text = "цвет: одинаковый";
		}

		private void button12_Click(object sender, EventArgs e) //нажатие на кнопку "центрировать"
		{
			double xx = 0, yy = 0, vX = 0, vY = 0, n = 0;
			foreach (Particle p in particles) if(p.tracking) //расчёт импульса и массы выделеных частиц
			{
				xx += p.x * p.mass;
				yy += p.y * p.mass;
				vX += p.vX * p.mass;
				vY += p.vY * p.mass;
				n += p.mass;
			}
			foreach (Particle c in clusters) //расчёт импульса и массы выделеных скоплений
			{
				xx += c.x * c.mass;
				yy += c.y * c.mass;
				vX += c.vX * c.mass;
				vY += c.vY * c.mass;
				n += c.mass;
			}
			if(n != 0)
			{
				xx /= n; yy /= n; vX /= n; vY /= n;
			}
			else
            {
				foreach (Particle p in particles) //расчёт импульса и массы всех частиц
				{
					xx += p.x * p.mass;
					yy += p.y * p.mass;
					vX += p.vX * p.mass;
					vY += p.vY * p.mass;
					n += p.mass;
				}
				if (n != 0)
				{
					xx /= n; yy /= n; vX /= n; vY /= n;
				}
			}
			foreach (Particle p in particles)
            {
				p.x -= xx;
				p.y -= yy;
				p.vX -= vX;
				p.vY -= vY;
			}
			foreach (Particle c in clusters)
			{
				c.x -= xx;
				c.y -= yy;
				c.vX -= vX;
				c.vY -= vY;
			}
			x = 0;
			y = 0;
		}

		private void button13_Click(object sender, EventArgs e) //нажатие на кнопку "скорости"
		{
			VilocityMode = !VilocityMode;
			if (VilocityMode) button13.Text = "со скоростью";
			else button13.Text = "без скорости";
		}

		private void button14_Click(object sender, EventArgs e) //нажатие на кнопку "выделения"
		{
			trackingVisible = !trackingVisible;
			if (trackingVisible) button14.Text = "скрыть выделения";
			else button14.Text = "показать выделения";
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
		} //label2_Click() нажатие на label "скорость времени"
	}
}