using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    class Fleury
    {
        public void fleury(int start, List<List<int>> array_list)
        {
            var edges = numberOfEdges(array_list);
            for (int i = 0; i < array_list.Count; i++)
            {
                if (array_list[start][i] != 0)
                {
                    if (edges <= 1 || !isEdgeFormingBrigde(start, i, array_list)) 
                    {
                        Console.WriteLine($"{start+1} - {i+1} ");
                        array_list[start][i] = array_list[i][start] = 0;
                        edges--;
                        fleury(i, array_list);
                    }
                }
            }
        }

        public int getStartIndex(List<List<int>> array_list) 
        {
            for (int i = 0; i < array_list.Count; i++) 
            {
                var counter = 0;
                for (int j = 0; j < array_list.Count; j++)
                {
                    if (array_list[i][j] != 0)
                        counter++;
                }
                if (counter % 2 != 0)
                    return i;
            }
            return 0;
        }

        private bool isEdgeFormingBrigde(int start, int i, List<List<int>> array_list)
        {
            var counter = 0;
            for (int j = 0; j < array_list.Count; j++)
            {
                if (array_list[start][i] != 0)
                    counter++;
                if (counter > 1)
                    return false;
            }
            return true;
        }

        public int numberOfEdges(List<List<int>> array_list)
        {
            int edges_length = 0;

            for (int i = 0; i < array_list.Count; i++)
            {
                for (int j = 0; j < array_list.Count; j++)
                {
                    if (array_list[i][j] != 0)
                        edges_length++;
                }
            }
            return edges_length;
        }
    }
}
