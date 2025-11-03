using System;
using System.Collections.Generic;
using System.Text;

namespace Sudoku_solver
{
    class Square
    {
        private List<int> possibilities;
        public int number;

        public Square()
        {
            possibilities = new List<int>();
            possibilities.Add(1);
            possibilities.Add(2);
            possibilities.Add(3);
            possibilities.Add(4);
            possibilities.Add(5);
            possibilities.Add(6);
            possibilities.Add(7);
            possibilities.Add(8);
            possibilities.Add(9);

            number = 0;
        }

        public void Cross(int num)
        {
            try
            {
                possibilities.Remove(num);
            }
            catch
            {
                
            }

            if(possibilities.Count == 1)
            {
                number = possibilities[0];
            }
        }
    }
}
