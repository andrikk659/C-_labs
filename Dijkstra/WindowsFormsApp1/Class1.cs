using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    class Class1
    {
        public Class1()
        {
        }

        public void print(List<List<int>> array_list)
        {
            Console.WriteLine();
            for (int i = 1; i <= array_list.Count; i++)
            {
                Console.Write("V" + i + " ");
            }
            Console.WriteLine();
            for (int i = 0; i < array_list.Count; i++)
            {
                for (int j = 0; j < array_list.Count; j++)
                {
                    Console.Write(array_list[i][j] + "  ");
                }
                Console.WriteLine("V" + (i + 1));
            }
        }
        public List<List<int>> Crossing(List<List<int>> array_list1, List<List<int>> array_list2)
        {
            var array_list = new int[array_list1.Count, array_list1.Count];
            for (int i = 0; i < array_list1.Count; i++)
            {
                for (int j = 0; j < array_list1.Count; j++)
                {
                    if (array_list1[i][j] == 1 && array_list2[i][j] == 1)
                        array_list[i, j] = 1;
                    else
                        array_list[i, j] = 0;
                }
            }
            return castArray(array_list);
        }

        public List<List<int>> And(List<List<int>> array_list1, List<List<int>> array_list2)
        {
            var array_list = new int[array_list1.Count, array_list1.Count];
            for (int i = 0; i < array_list1.Count; i++)
            {
                for (int j = 0; j < array_list1.Count; j++)
                {
                    if (array_list1[i][j] == 0 && array_list2[i][j] == 0)
                        array_list[i, j] = 0;
                    else
                        array_list[i, j] = 1;
                }
            }
            return castArray(array_list);
        }

        public List<List<int>> Difference(List<List<int>> array_list1, List<List<int>> array_list2)
        {
            var array_list = new int[array_list1.Count, array_list1.Count];
            for (int i = 0; i < array_list1.Count; i++)
            {
                for (int j = 0; j < array_list1.Count; j++)
                {
                    if (array_list1[i][j] == 1 && array_list2[i][j] == 0)
                        array_list[i, j] = 1;
                    else
                        array_list[i, j] = 0;
                }
            }
            return castArray(array_list);
        }

        public List<List<int>> Addition(List<List<int>> array_list1)
        {
            var array_list = new int[array_list1.Count, array_list1.Count];
            for (int i = 0; i < array_list1.Count; i++)
            {
                for (int j = 0; j < array_list1.Count; j++)
                {
                    if (i == j || array_list1[i][j] == 1)
                        array_list[i, j] = 0;
                    else
                        array_list[i, j] = 1;
                }
            }
            return castArray(array_list);
        }
        public int Check(List<List<int>> array_list1)
        {
            int counter = 0;
            for (int i = 0; i < array_list1.Count; i++)
            {
                for (int j = 0; j < array_list1.Count; j++)
                {
                    if (array_list1[i][j] == 0)
                        counter++;
                }
            }
            return counter;
        }

        private List<List<int>> castArray(int[,] input_array)
        {
            return Enumerable.Range(0, input_array.GetLength(0))
                    .Select(row => Enumerable.Range(0, input_array.GetLength(1))
                    .Select(col => input_array[row, col]).ToList()).ToList();
        }
    }
}
