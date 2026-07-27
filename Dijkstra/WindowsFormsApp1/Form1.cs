using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private Class1 class1;
        private Dijkstra dijkstra_algorithm;
        private Fleury fleury_algorithm;
        private Graphics graphics;
        private Pen pen;
        private Font myFont;
        private Brush myBrush;
        private Brush myBrush2;
        private Brush brushCircle;

        public Form1()
        {
            InitializeComponent();

            class1 = new Class1();
            dijkstra_algorithm = new Dijkstra();
            fleury_algorithm = new Fleury();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pen = new Pen(Color.BlueViolet, 3f);
            myFont = new Font("Helvetica", 12, FontStyle.Italic);
            myBrush = new SolidBrush(Color.White);
            myBrush2 = new SolidBrush(Color.Black);
            brushCircle = new SolidBrush(Color.BlueViolet);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            var firstArray = new List<List<int>>();
            firstArray.Add(new List<int> { 0, 1, 1, 0, 0 });
            firstArray.Add(new List<int> { 1, 0, 1, 0, 1 });
            firstArray.Add(new List<int> { 1, 1, 0, 1, 0 });
            firstArray.Add(new List<int> { 0, 0, 1, 0, 1 });
            firstArray.Add(new List<int> { 0, 1, 0, 1, 0 });
            class1.print(firstArray);

            var secondArray = new List<List<int>>();
            secondArray.Add(new List<int> { 0, 0, 1, 1, 1 });
            secondArray.Add(new List<int> { 0, 0, 1, 1, 1 });
            secondArray.Add(new List<int> { 1, 1, 0, 1, 1 });
            secondArray.Add(new List<int> { 1, 1, 1, 0, 0 });
            secondArray.Add(new List<int> { 1, 1, 1, 0, 0 });
            class1.print(secondArray);

            Console.WriteLine("Об'єднання");
            class1.print(class1.And(firstArray, secondArray));
            Console.WriteLine("Перетин");
            class1.print(class1.Crossing(firstArray, secondArray));
            Console.WriteLine("Різниця А В");
            class1.print(class1.Difference(firstArray, secondArray));
            Console.WriteLine("Різниця В А");
            class1.print(class1.Difference(secondArray, firstArray));
            Console.WriteLine("Доповнення А");
            class1.print(class1.Addition(firstArray));
            Console.WriteLine("Доповнення B");
            class1.print(class1.Addition(secondArray));


            var thirdArray = new List<List<int>>();
            thirdArray.Add(new List<int> { 0, 1, 5, 0, 3, 0, 0 });
            thirdArray.Add(new List<int> { 1, 0, 3, 8, 0, 0, 0 });
            thirdArray.Add(new List<int> { 5, 3, 0, 6, 2, 4, 9 });
            thirdArray.Add(new List<int> { 0, 8, 6, 0, 0, 0, 3 });
            thirdArray.Add(new List<int> { 3, 0, 2, 0, 0, 6, 0 });
            thirdArray.Add(new List<int> { 0, 0, 4, 0, 6, 0, 3 });
            thirdArray.Add(new List<int> { 0, 0, 9, 3, 0, 3, 0 });
            dijkstra_algorithm.dijkstra(0, thirdArray);
            class1.print(thirdArray);

            Control control = (Control)sender;
            graphics = this.CreateGraphics();
            graphics.Clear(control.BackColor);
            int y_scale = control.Size.Height / 3;
            int x_scale = control.Size.Width / 3;
            DrawGraph(0, 0, x_scale, y_scale, firstArray, graphics);
            DrawGraph(0, y_scale, x_scale, y_scale, secondArray, graphics);
            DrawGraph(0, y_scale * 2, x_scale, y_scale, class1.Crossing(firstArray, secondArray), graphics);
            DrawGraph(x_scale, 0, x_scale, y_scale, class1.And(firstArray, secondArray), graphics);
            DrawGraph(x_scale, y_scale, x_scale, y_scale, class1.Difference(firstArray, secondArray), graphics);
            DrawGraph(x_scale, y_scale * 2, x_scale, y_scale, class1.Difference(secondArray, firstArray), graphics);
            DrawGraph(x_scale * 2, 0, x_scale, y_scale, class1.Addition(firstArray), graphics);
            DrawGraph(x_scale * 2, y_scale, x_scale, y_scale, class1.Addition(secondArray), graphics);
            DrawGraph(x_scale * 2, y_scale * 2, x_scale, y_scale, thirdArray, graphics);
            fleury_algorithm.fleury(fleury_algorithm.getStartIndex(thirdArray), thirdArray);
            fleury_algorithm.numberOfEdges(thirdArray);
        }

        private void DrawGraph(int initialX, int initialY, int widht, int height, List<List<int>> points, Graphics graphics)
        {

            List<(int, int)> listOfEdges = new List<(int, int)>();
            Dictionary<int, Point> listOfDrPoints = new Dictionary<int, Point>();

            for (int i = 0; i < points.Count; i++)
            {
                for (int j = 0; j < points.Count; j++)
                {
                    if (points[i][j] != 0)
                    {
                        if (listOfEdges.Where(z => z.Item1 == j && z.Item2 == i).Count() == 0)
                            listOfEdges.Add((i, j));
                    }
                }
            }

            int x = initialX + 50;
            int y = initialY + (height / 2) - 75;
            for (int i = 0; i < points.Count; i++)
            {
                if (!listOfDrPoints.ContainsKey(i))
                {
                    graphics.FillCircle(brushCircle, x, y, 15);
                    graphics.DrawCircle(pen, x, y, 15);
                    listOfDrPoints.Add(i, new Point(x, y));
                }
                List<(int, int)> edges = listOfEdges.Where(z => z.Item1 == i).ToList();
                y = initialY + 25;
                int y_scale = height / (edges.Count == 0 ? 1 : edges.Count + 1);

                x +=  (widht/points.Count- 30);
                

                for (int j = 0; j < edges.Count; j++)
                {
                    if (!listOfDrPoints.ContainsKey(edges[j].Item2))
                    {
                        graphics.FillCircle(brushCircle, x, y, 15);
                        graphics.DrawCircle(pen, x, y, 15);
                        listOfDrPoints.Add(edges[j].Item2, new Point(x, y));
                        y += y_scale;
                        x += j % 2 == 0 && edges.Count > 1? 100 : 0;
                    }
                    var startPoint = listOfDrPoints.Single(z => z.Key == i).Value;
                    var endPoint = listOfDrPoints.Single(z => z.Key == edges[j].Item2).Value;
                    graphics.DrawLine(pen, new Point(startPoint.X, startPoint.Y), new Point(endPoint.X, endPoint.Y));
                }
            }
            for (int i = 0; i < listOfDrPoints.Count; i++)
            {
                graphics.DrawString((i + 1).ToString(), myFont, myBrush, new Point(listOfDrPoints[i].X - 8, listOfDrPoints[i].Y - 10));
            }
            graphics.DrawString("Граф А", myFont, myBrush2, 200,250);
            graphics.DrawString("Граф B", myFont, myBrush2, 200, 650);
            graphics.DrawString("Перетин", myFont, myBrush2, 200, 990);
            graphics.DrawString("Об'єднання", myFont, myBrush2, 800, 250);
            graphics.DrawString("Різниця А В", myFont, myBrush2, 800, 650);
            graphics.DrawString("Різниця В А", myFont, myBrush2, 800, 990);
            graphics.DrawString("Доповнення А", myFont, myBrush2, 1300, 250);
            graphics.DrawString("Доповнення В", myFont, myBrush2, 1300, 650);
            graphics.DrawString("Алгоритм Фльорі і Дейкстри", myFont, myBrush2, 1300, 990);
        }
        private void Form1_Resize(Object sender, EventArgs e)
        {
            Control control = (Control)sender;
            graphics.Clear(control.BackColor);
        }
    }
    public static class GraphicsExtensions
    {
        public static void DrawCircle(this Graphics g, Pen pen,
                                      float centerX, float centerY, float radius)
        {
            g.DrawEllipse(pen, centerX - radius, centerY - radius,
                          radius + radius, radius + radius);
        }

        public static void FillCircle(this Graphics g, Brush brush,
                                      float centerX, float centerY, float radius)
        {
            g.FillEllipse(brush, centerX - radius, centerY - radius,
                          radius + radius, radius + radius);
        }
    }
}
