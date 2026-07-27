using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ex_7_8_
{
    public partial class Form1 : Form
    {
        private Graphics graphics;
        private Pen pen;
        private Font myFont;
        private Brush myBrush;
        private Brush myBrush2;
        private Brush brushCircle;
        private Ex7 ex;
        private Ex8 ex8;

        public Form1()
        {
            InitializeComponent();
            ex = new Ex7();
            ex8 = new Ex8();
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
            Control control = (Control)sender;
            graphics = this.CreateGraphics();
            graphics.Clear(control.BackColor);
            int chessSize = 6;
            int sizeOfSingleRectangle = 15;
            ex.Operatoin(chessSize);
            var steps = ex.getSteps();
            var startPoint = new Point(100, 20);
            var scaler = (chessSize * sizeOfSingleRectangle) + 10;
            for (int i = 0; i < steps.Count; i++)
            {
                if (i != 0 && numberOfQueens(steps[i], chessSize) <= numberOfQueens(steps[i - 1], chessSize))
                {
                    startPoint.X = 100;
                    startPoint.Y += scaler;
                }
                startPoint.X += i == 0 ? 0 : scaler;
                DrawChessBoard(chessSize, sizeOfSingleRectangle, steps[i], new Point(startPoint.X, startPoint.Y));
            }
            graphics.DrawString("Завдання 7", myFont, myBrush2, 300, 0);
            graphics.DrawString("Завдання 8", myFont, myBrush2, 1100, 20);
            List<int> array = new List<int> { 31, 27, 15, 12, 7, 5 };
            ex8.Operation(array, 39);
            DrawPaths(ex8.getResults());
        }

        private void DrawPaths(List<List<int>> values)
        {
            int counter = 0;
            for (int i = 0; i < values.Count; i++)
            {
                counter += 60;
                var x_counter = 80;
                var y_position = 250 + counter;
                var x_position = 1000;
                var j = 0;
                values[i].ForEach(x => 
                {
                    graphics.DrawCircle(pen, x_position, y_position, 15);
                    graphics.FillCircle(brushCircle, x_position, y_position, 15);
                    if(j != values[i].Count -1) graphics.DrawLine(pen, new Point(x_position, y_position), new Point(x_position + x_counter, y_position));
                    var stringScaler = x.ToString().Length == 1 ? 7 : 12;
                    graphics.DrawString(x.ToString(), myFont, myBrush, x_position - stringScaler, y_position - 10);
                    x_position += x_counter;
                    j++;
                });
 
            }
        }
        private int numberOfQueens(int[,] values, int size)
        {
            int counter = 0;
            for (int i = 1; i <= size; i++)
            {
                for (int j = 1; j <= size; j++)
                {
                    if (values[i - 1, j - 1] == 1) counter++;
                }
            }
            return counter;
        }

        private void DrawChessBoard(int size, int singleSize, int[,] values, Point coordinates)
        {
            var rectangleSize = size * singleSize;
            var numberofRectangles = size * size;

            for (int i = 1; i <= size; i++)
            {
                for (int j = 1; j <= size; j++)
                {
                    graphics.DrawRectangle(pen, new Rectangle(coordinates.X + i * singleSize, coordinates.Y + j * singleSize, singleSize, singleSize));
                    if (values[i - 1, j - 1] == 1) graphics.DrawString("X", myFont, myBrush2, coordinates.X + i * singleSize, coordinates.Y + j * singleSize);
                }
            }
        }

        Point checkNewPoint(List<Point> listOfPoints, Point currentPoint)
        {
            while (listOfPoints.Any(e => (e.X == currentPoint.X && e.Y == currentPoint.Y)))
            {
                currentPoint.X += 120;
                currentPoint.Y += 160;
            }
            return currentPoint;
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

                x += (widht / points.Count - 30);


                for (int j = 0; j < edges.Count; j++)
                {
                    if (!listOfDrPoints.ContainsKey(edges[j].Item2))
                    {
                        graphics.FillCircle(brushCircle, x, y, 15);
                        graphics.DrawCircle(pen, x, y, 15);
                        listOfDrPoints.Add(edges[j].Item2, new Point(x, y));
                        y += y_scale;
                        x += j % 2 == 0 && edges.Count > 1 ? 100 : 0;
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
