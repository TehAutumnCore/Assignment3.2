namespace Assignment3._2
{
    internal class Program
    {
        public class TwoDArray
            {
                public void Format()
                {
                /*
                 1. Create a 2D array to store integers and print them in matrix format with proper formatting.
                    e. g:
                    | 2 | 3 | 4 |
                    | 1 | 4 | 6 |
                 */
                int[,] matrix = new int[2, 3] { { 2, 3, 4 }, { 1, 4, 6 } };
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    Console.Write("| ");
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        Console.Write(matrix[i, j] + " | ");
                    }
                    Console.WriteLine();
                }
            }
        }

        public class SameSizMatrix
        {
            /*
             2. Write a program in C# Sharp for addition of two Matrices of same size.

Test Data :
Input the size of the square matrix (less than 5): 2
Input elements in the first matrix :

element - [0],[0] : 1
element - [0],[1] : 2
element - [1],[0] : 3
element - [1],[1] : 4

Input elements in the second matrix :
element - [0],[0] : 5
element - [0],[1] : 6
element - [1],[0] : 7
element - [1],[1] : 8

Expected Output:

The First matrix is:
1 2
3 4

The Second matrix is :
5 6
7 8

The Addition of two matrix is :
6 8
10 12
             */
            public void addition()
            {
                Console.Write("Input the size of the square matrix (less than 5): ");
                int size = int.TryParse(Console.ReadLine(), out int value) ? value : 0;

                if (size > 5)
                {
                    Console.WriteLine("Size should be less than 5.");
                    return;
                }

                if (size < 0)
                {
                    Console.WriteLine("Size should be a positive integer.");
                    return;
                }

                int[,] matrix = new int[size, size];
                int[,] matrix2 = new int[size, size];
                int[,] result = new int[size, size];


                Console.WriteLine("Input elements in the first matrix :");
                for(int i = 0; i < size; i++)
                {
                    for(int j = 0; j < size; j++)
                    {
                        Console.Write($"element - [{i}],[{j}] : ");
                        matrix[i, j] = int.TryParse(Console.ReadLine(), out value) ? value : 0;
                    }
                }


                Console.WriteLine("Input elements in the second matrix :");
                for(int i = 0; i < size; i++)
                {
                    for(int j = 0; j < size; j++)
                    {
                        Console.Write($"element - [{i}],[{j}] : ");
                        matrix2[i, j] = int.TryParse(Console.ReadLine(), out value) ? value : 0;
                    }
                }

                Console.WriteLine("The First matrix is:");
                for(int i = 0; i < size; i++)
                {
                    for(int j = 0; j < size; j++)
                    {
                        Console.Write(matrix[i, j] + " ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("The Second matrix is :");
                for(int i = 0; i < size; i++)
                {
                    for(int j = 0; j < size; j++)
                    {
                        Console.Write(matrix2[i, j] + " ");
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("The addition of two matrix is :");
                for(int i = 0; i < size; i++)
                {
                    for(int j = 0; j < size; j++)
                    {
                        result[i, j] = matrix[i, j] + matrix2[i, j];
                        Console.Write(result[i, j] + " ");
                    }
                    Console.WriteLine();
                }

            }
        }

        public class Circle
        {
        /*
         3. Create a console application to overload “+” and “-“ operator for adding the areas of 2 circles and getting their area difference respectively.
         Area = PI * r^2
         */
            public double radius;
            public Circle(double radius)
            {
                if (radius < 0)
                    throw new ArgumentException("Radius cannot be negative");
                this.radius = radius;
            }
            public double GetArea()
            {
                return Math.PI * radius * radius; //A = Pi * r & 2
            }

            public static double operator +(Circle circle1, Circle circle2)
            {
                return circle1.GetArea() + circle2.GetArea();
            }
            public static double operator -(Circle circle1, Circle circle2)
            {
                return Math.Abs(circle1.GetArea() - circle2.GetArea());
            }

            public override string ToString()
            {
                return $"Circle with radius {radius} has area {GetArea():F2}";
            }

        }

        public class FourInputAverage()
        {
            public class AverageTotal
            {
                public double Average { get; set; }
                public double Total { get; set; }
                public AverageTotal(double average, double total)
                {
                    Average = average;
                    Total = total;
                }
                public override string ToString()
                {
                    return $"Average: {Average}, Total: {Total}";
                }
                public static void Run()
                {
                    Console.WriteLine("Please enter 4 numbers to calculate the Average and Total:");

                    Console.Write("Enter the first number: ");
                    double.TryParse(Console.ReadLine(), out double num1);

                    Console.Write("Enter the second number: ");
                    double.TryParse(Console.ReadLine(), out double num2);

                    Console.Write("Enter the third number: ");
                    double.TryParse(Console.ReadLine(), out double num3);

                    Console.Write("Enter the fourth number: ");
                    double.TryParse(Console.ReadLine(), out double num4);

                    double total = num1 + num2 + num3 + num4;
                    double average = total / 4;

                    AverageTotal result = new AverageTotal(average, total);
                    Console.WriteLine(result.ToString());
                }
            }
            }

        public class SearchArray(int[] arr, int item)
        {
        /*
            5. Create a function that finds the index of a given item in the array
            Examples
            Search([1, 5, 3], 5) ➞ 1
            Search([9, 8, 3], 3) ➞ 2
            Search([1, 2, 3], 4) ➞ -1
            Notes
            If the item is not present, return -1.
         */
            public int FindIndex()
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] == item)
                    {
                        return i;
                    }
                }
                return -1;
            }
        }

        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            TwoDArray arrs = new TwoDArray();
            //arrs.Format();

            SameSizMatrix matrix = new SameSizMatrix();
            //matrix.addition();

            Circle circle1 = new Circle(5);
            Circle circle2 = new Circle(3);
            //Console.WriteLine($"Area of Circle 1: {circle1.GetArea():F2}");
            //Console.WriteLine($"Area of Circle 2: {circle2.GetArea():F2}");
            //Console.WriteLine($"Sum of Areas: {circle1 + circle2:F2}");
            //Console.WriteLine($"Difference of Areas: {circle1 - circle2:F2}");

            //FourInputAverage.AverageTotal.Run();

            SearchArray search1 = new SearchArray(new int[] { 1, 5, 3 }, 5);// 1
            Console.WriteLine(search1.FindIndex());

            SearchArray search2 = new SearchArray(new int[] { 9, 8, 3 }, 3);// 2
            Console.WriteLine(search2.FindIndex());

            SearchArray search3 = new SearchArray(new int[] { 1, 2, 3 }, 4);// -1
            Console.WriteLine(search3.FindIndex());
        }
    }
}
