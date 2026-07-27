using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ex_7_8_
{
    class Ex7
    {
        private int N;
        private List<int[,]> steps = new List<int[,]>();

        public List<int[,]> getSteps()
        {
            return steps;
        }
        bool toPlaceOrNotToPlace(int[,] board, int row, int col)
        {
            int i, j;
            for (i = 0; i < col; i++)
            {
                if (board[row, i] == 1) return false;
            }
            for (i = row, j = col; i >= 0 && j >= 0; i--, j--)
            {
                if (board[i, j] == 1) return false;
            }
            for (i = row, j = col; j >= 0 && i < N; i++, j--)
            {
                if (board[i, j] == 1) return false;
            }
            return true;
        }
        bool theBoardSolver(int[,] board, int col)
        {
            if (col >= N) return true;
            for (int i = 0; i < N; i++)
            {
                if (toPlaceOrNotToPlace(board, i, col))
                {
                    board[i, col] = 1;
                    steps.Add((int[,])board.Clone());
                    if (theBoardSolver(board, col + 1)) return true;
                    board[i, col] = 0;
                }
            }
            return false;
        }
        public void Operatoin(int size)
        {
            N = size;
            int[,] board = new int[N, N];
            if (!theBoardSolver(board, 0))
            {
                Console.WriteLine("Solution not found.");
            }
        }
    }
}
