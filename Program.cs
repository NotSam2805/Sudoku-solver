using System;
using System.Collections.Generic;
using System.Text;

namespace Sudoku_solver
{
    class Program
    {
        public static Square[,] Initiate()
        {
            var grid = new Square[9, 9];

            for (int a = 0; a < 9; a++)
            {
                for (int b = 0; b < 9; b++)
                {
                    grid[a, b] = new Square();
                }
            }

            return grid;
        }

        public static void GetExistingNumbers(ref Square[,] grid, int nums)
        {
            bool check1 = false;
            string coords;
            int value;
            int count = 0;
            while (!check1)
            {
                count++;
                Console.WriteLine("Enter the coords of the value:");
                coords = Console.ReadLine();
                Console.WriteLine("Enter the value:");
                value = Convert.ToInt32(Console.ReadLine());

                try
                {
                    grid[(coords[2] - '0') - 1, (coords[0] - '0') - 1].number = value;
                }
                catch
                {
                    count--;
                }

                if (count == nums)
                {
                    check1 = true;
                }
            }
        }

        public static void CrossOffBigSquare(ref Square[,] grid, int a, int b)
        {
            //crossing off numbers in big square
            if (a < 3)
            {
                if (b < 3)
                {
                    for (int x = 0; x < 3; x++)
                    {
                        for (int y = 0; y < 3; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }
                else if (b < 6)
                {
                    for (int x = 3; x < 6; x++)
                    {
                        for (int y = 0; y < 3; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }
                else
                {
                    for (int x = 6; x < 9; x++)
                    {
                        for (int y = 0; y < 3; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }
            }
            else if (a < 6)
            {
                if (b < 3)
                {
                    for (int x = 0; x < 3; x++)
                    {
                        for (int y = 3; y < 6; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }
                else if (b < 6)
                {
                    for (int x = 3; x < 6; x++)
                    {
                        for (int y = 3; y < 6; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }
                else
                {
                    for (int x = 6; x < 9; x++)
                    {
                        for (int y = 3; y < 6; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }

            }
            else
            {
                if (b < 3)
                {
                    for (int x = 0; x < 3; x++)
                    {
                        for (int y = 6; y < 9; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }
                else if (b < 6)
                {
                    for (int x = 3; x < 6; x++)
                    {
                        for (int y = 6; y < 9; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }
                else
                {
                    for (int x = 6; x < 9; x++)
                    {
                        for (int y = 6; y < 9; y++)
                        {
                            if (grid[y, x].number > 0)
                            {
                                grid[a, b].Cross(grid[y, x].number);
                            }
                        }
                    }
                }

            }
            //crossing off numbers in big square
        }

        public static void CrossOffLine(ref Square[,] grid, int a, int b)
        {
            //crossing off numbers in row
            for (int i = 0; i < 9; i++)
            {
                if (grid[a, i].number > 0)
                {
                    grid[a, b].Cross(grid[a, i].number);
                }
            }
            //crossing off numbers in row
        }

        public static void CrossOffColumn(ref Square[,] grid, int a, int b)
        {
            //crossing off numbers in colum
            for (int i = 0; i < 9; i++)
            {
                if (grid[i, b].number > 0)
                {
                    grid[a, b].Cross(grid[i, b].number);
                }
            }
            //crossing off numbers in colum
        }

        static void Main(string[] args)
        {
            var grid = Initiate();

            Console.WriteLine("How many numbers are there already?");
            int nums = Convert.ToInt32(Console.ReadLine());

            GetExistingNumbers(ref grid, nums);

            /*
            string line;
            for (int a = 0; a < 9; a++)
            {
                line = "|";
                for (int b = 0; b < 9; b++)
                {
                    line += grid[a, b].number + "|";
                }
                Console.WriteLine(line);
            }
            Console.WriteLine();
            */

            bool done = false;
            while (!done)
            {
                done = true;//if all squares have a number then loop ends

                for (int a = 0; a < 9; a++)
                {
                    for (int b = 0; b < 9; b++)
                    {

                        if(grid[a,b].number <= 0)
                        {
                            CrossOffBigSquare(ref grid, a, b);

                            CrossOffLine(ref grid, a, b);

                            CrossOffColumn(ref grid, a, b);

                            if(grid[a,b].number <= 0)
                            {
                                done = false;//keep looping as there is still squares with no number
                            }
                        }

                    }
                }
            }

            /*
            for (int a = 0; a < 9; a++)
            {
                line = "|";
                for(int b = 0; b < 9; b++)
                {
                    line += grid[a, b].number + "|";
                }
                Console.WriteLine(line);
            }
            Console.WriteLine();
            */

            Console.ReadLine();
        }
    }
}
