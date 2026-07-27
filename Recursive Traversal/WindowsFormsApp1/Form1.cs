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
        private Fleury fleury_algorithm;
        private Graphics graphics;
        private Pen pen;
        private Pen penBlack;
        private Font myFont;
        private Brush myBrush;
        private Brush myBrush2;
        private Brush brushCircle;
        private Brush brushBlue;
        private Brush brushGreen;
        private Brush brushRed;
        private Tree tree;
        private ColorTree colorTree;

        public Form1()
        {
            InitializeComponent();

            class1 = new Class1();
            tree = new Tree();
            colorTree = new ColorTree();
            fleury_algorithm = new Fleury();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pen = new Pen(Color.BlueViolet, 3f);
            penBlack = new Pen(Color.Black, 3f);
            myFont = new Font("Helvetica", 12, FontStyle.Italic);
            myBrush = new SolidBrush(Color.White);
            myBrush2 = new SolidBrush(Color.Black);
            brushCircle = new SolidBrush(Color.Black);
            brushBlue = new SolidBrush(Color.Blue);
            brushGreen = new SolidBrush(Color.Green);
            brushRed = new SolidBrush(Color.Red);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            var firstArray = new List<List<int>>();
            var SecondtArray = new List<List<int>>();
            firstArray.Add(new List<int> { 0, 1, 0, 1, 0 });
            firstArray.Add(new List<int> { 1, 0, 1, 0, 1 });
            firstArray.Add(new List<int> { 0, 1, 0, 1, 1 });
            firstArray.Add(new List<int> { 1, 0, 1, 0, 1 });
            firstArray.Add(new List<int> { 0, 1, 1, 1, 0 });
            SecondtArray.Add(new List<int> { 0, 1, 0, 0, 1 });
            SecondtArray.Add(new List<int> { 1, 0, 1, 1, 1 });
            SecondtArray.Add(new List<int> { 0, 1, 0, 1, 0 });
            SecondtArray.Add(new List<int> { 0, 1, 1, 0, 1 });
            SecondtArray.Add(new List<int> { 1, 1, 0, 1, 0 });
            Control control = (Control)sender;
            graphics = this.CreateGraphics();
            graphics.Clear(control.BackColor);
            int y_scale = control.Size.Height / 1;
            int x_scale = control.Size.Width / 1;
            graphics.DrawString("Завдання 5", myFont, myBrush2, 300, 20);
            graphics.DrawString("Завдання 6", myFont, myBrush2, 1100, 20);
            DrawColorGraphPaths(x_scale, y_scale, colorTree.getColorTree(SecondtArray));
            var resultTree = tree.calculatePaths(firstArray, "a");
            DrawPaths(tree.getWritePaths(resultTree));
            DrawGraphPaths(x_scale, y_scale, resultTree);
        }

        private void DrawPaths(List<List<String>> values)
        {
            int counter = 0;
            for (int i = 0; i < values.Count; i++)
            {
                counter += 30;
                var path = String.Empty;
                values[i].ForEach(x => path += $"{x} ");
                graphics.DrawString(path, myFont, myBrush2, 700, 250 + counter);
            }
        }

        private void DrawGraphPaths(int width, int height, Node tree)
        {
            var listOfPoints = new List<Point> { new Point(400, 100) };
            drawCircle(tree, 400, 100, listOfPoints);
        }

        private void drawColorCircle(ColorNode tree, int x, int y, List<Point> listOfPoints)
        {
            if (tree != null)
            {
                listOfPoints.Add(new Point(x, y));
                var leftPoint = checkNewPoint(listOfPoints, new Point(x - 60, y + 80));
                var rightPoint = checkNewPoint(listOfPoints, new Point(x + 60, y + 80));

                if (tree.left != null)
                {
                    graphics.DrawLine(penBlack, new Point(x, y), new Point(leftPoint.X, leftPoint.Y));
                }

                if (tree.right != null)
                {
                    graphics.DrawLine(penBlack, new Point(x, y), new Point(rightPoint.X, rightPoint.Y));
                }

                graphics.DrawCircle(pen, x, y, 15);
                graphics.FillCircle(getColorBrush(tree.color), x, y, 15);

                graphics.DrawString(tree.value, myFont, myBrush2, x - 7, y - 10);

                drawColorCircle(tree.left, leftPoint.X, leftPoint.Y, listOfPoints);
                drawColorCircle(tree.right, rightPoint.X, rightPoint.Y, listOfPoints);
            }
        }

        private void DrawColorGraphPaths(int width, int height, ColorNode tree)
        {
            var listOfPoints = new List<Point> { new Point(1200, 100) };
            drawColorCircle(tree, 1200, 100, listOfPoints);
        }

        private Brush getColorBrush(string color)
        {
            switch (color)
            {
                case "blue":
                    return brushBlue;
                case "red":
                    return brushRed;
                case "green":
                    return brushGreen;
                default:
                    return brushCircle;
            }
        }

        private void drawCircle(Node tree, int x, int y, List<Point> listOfPoints)
        {
            if (tree != null)
            {
                graphics.DrawCircle(pen, x, y, 15);
                graphics.FillCircle(brushCircle, x, y, 15);

                listOfPoints.Add(new Point(x, y));
                var leftPoint = checkNewPoint(listOfPoints, new Point(x - 60, y + 80));
                var rightPoint = checkNewPoint(listOfPoints, new Point(x + 60, y + 80));

                if (tree.left != null)
                {
                    graphics.DrawLine(pen, new Point(x, y), new Point(leftPoint.X, leftPoint.Y));
                }

                if (tree.right != null)
                {
                    graphics.DrawLine(pen, new Point(x, y), new Point(rightPoint.X, rightPoint.Y));
                }
                graphics.DrawString(tree.value, myFont, myBrush2, x - 7, y - 10);

                drawCircle(tree.left, leftPoint.X, leftPoint.Y, listOfPoints);
                drawCircle(tree.right, rightPoint.X, rightPoint.Y, listOfPoints);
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
        private void Form1_Resize(Object sender, EventArgs e)
        {
            Control control = (Control)sender;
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
