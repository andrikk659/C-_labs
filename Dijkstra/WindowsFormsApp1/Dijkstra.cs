using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    class Dijkstra
    {
        public void dijkstra(int start, List<List<int>> array_list1)
        {
            List<int> result_length = new List<int>();
            List<bool> visited_points = new List<bool>();
            List<string> routes = new List<string>();
            for (int i = 0; i < array_list1.Count; i++)
            {
                result_length.Add(int.MaxValue);
                visited_points.Add(false);
                routes.Add("");
            }
            result_length[start] = 0;
            for (int i = 0; i < array_list1.Count; i++)
            {
                int minimum = mini_lenght(result_length, visited_points);
                visited_points[minimum] = true;
                for (int j = 0; j < array_list1.Count; j++)
                {
                    if (!visited_points[j] && array_list1[minimum][j] != 0 && result_length[minimum] != int.MaxValue && result_length[minimum] + array_list1[minimum][j] < result_length[j])
                    {
                        result_length[j] = result_length[minimum] + array_list1[minimum][j];
                        routes[j] = $"{routes[minimum]}{minimum+1}-{j+1} ";
                    }

                }
            }

            Console.WriteLine("Мiнiмальна дистанцiя    Маршрут  ");
            for (int i = 0; i < array_list1.Count; i++)
            {
                Console.WriteLine($"{result_length[i]}\t\t\t\t\t\t{routes[i]}");
            }
        }

        int mini_lenght(List<int> result_length, List<bool> visited_points)
        {
            int minimum = int.MaxValue;
            int index = -1;
            for (int i = 0; i < result_length.Count; i++)
            {
                if (!visited_points[i] && result_length[i] <= minimum)
                {
                    minimum = result_length[i];
                    index = i;
                }
            }
            return index;
        }
    }
}
