namespace Session5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = System.Text.Encoding.UTF8;

    
            // Enum_DayOfWeek();
            // ArrayStatistics();
            // StudentGradesMatrix();
            // Calculator();
            // CircleCalculator();
            // StudentGradeManager();
        }

        #region Part 1 - Enums | Q1 Day Of Week

        enum DayOfWeekCustom
        {
            Saturday,
            Sunday,
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday
        }

        static void Enum_DayOfWeek()
        {
            Console.Write("Enter a day number (1-7): ");
            int dayNumber = int.Parse(Console.ReadLine());

            DayOfWeekCustom day = (DayOfWeekCustom)(dayNumber - 1);

            Console.WriteLine($"Day: {day}");

            switch (day)
            {
                case DayOfWeekCustom.Saturday:
                case DayOfWeekCustom.Sunday:
                    Console.WriteLine("It's the Weekend");
                    break;

                default:
                    Console.WriteLine("It's a Workday");
                    break;
            }
        }

        #endregion


        #region Part 2 - Arrays | Q1 Array Statistics

        static void ArrayStatistics()
        {
            Console.Write("Enter array size: ");
            int size = int.Parse(Console.ReadLine());

            int[] arr = new int[size];

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Enter element [{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            int sum = 0;
            int max = arr[0];
            int min = arr[0];

            foreach (int n in arr)
            {
                sum += n;
                if (n > max) max = n;
                if (n < min) min = n;
            }

            double average = (double)sum / size;

            Console.WriteLine($"\nSum     = {sum}");
            Console.WriteLine($"Average = {average}");
            Console.WriteLine($"Max     = {max}");
            Console.WriteLine($"Min     = {min}");

            Console.Write("Reverse = ");
            for (int i = size - 1; i >= 0; i--)
            {
                Console.Write(arr[i]);
                if (i > 0) Console.Write(", ");
            }
            Console.WriteLine();
        }

        #endregion


        #region Part 2 - Arrays | Q2 Student Grades Matrix

        static void StudentGradesMatrix()
        {
            int[,] grades = new int[3, 4];
            double totalSum = 0;

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter grades for Student {i + 1}:");
                int studentSum = 0;

                for (int j = 0; j < 4; j++)
                {
                    Console.Write($"Subject {j + 1}: ");
                    grades[i, j] = int.Parse(Console.ReadLine());
                    studentSum += grades[i, j];
                    totalSum += grades[i, j];
                }

                Console.WriteLine($"Average for Student {i + 1}: {(double)studentSum / 4}\n");
            }

            Console.WriteLine($"Class Average: {totalSum / 12}");
        }

        #endregion


        #region Part 3 - Functions | Q1 Calculator

        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("❌ Cannot divide by zero");
                return 0;
            }
            return a / b;
        }

        static void Calculator()
        {
            Console.Write("Enter first number: ");
            double x = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double y = double.Parse(Console.ReadLine());

            Console.Write("Enter operation (+ - * /): ");
            char op = Console.ReadLine()[0];

            double result = op switch
            {
                '+' => Add(x, y),
                '-' => Subtract(x, y),
                '*' => Multiply(x, y),
                '/' => Divide(x, y),
                _ => 0
            };

            Console.WriteLine($"Result = {result}");
        }

        #endregion


        #region Part 3 - Functions | Q2 Circle Calculator (out)

        static void CalculateCircle(double radius, out double area, out double circumference)
        {
            area = Math.PI * radius * radius;
            circumference = 2 * Math.PI * radius;
        }

        static void CircleCalculator()
        {
            Console.Write("Enter radius: ");
            double r = double.Parse(Console.ReadLine());

            CalculateCircle(r, out double area, out double circumference);

            Console.WriteLine($"Area = {area}");
            Console.WriteLine($"Circumference = {circumference}");
        }

        #endregion


        #region Final Task - Student Grade Manager

        enum Grade { A, B, C, D, F }

        static Grade GetGrade(int score)
        {
            if (score >= 90) return Grade.A;
            if (score >= 80) return Grade.B;
            if (score >= 70) return Grade.C;
            if (score >= 60) return Grade.D;
            return Grade.F;
        }

        static double CalculateAverage(int[] scores)
        {
            int sum = 0;
            foreach (int s in scores)
                sum += s;
            return (double)sum / scores.Length;
        }

        static void GetMinMax(int[] scores, out int min, out int max)
        {
            min = max = scores[0];
            foreach (int s in scores)
            {
                if (s < min) min = s;
                if (s > max) max = s;
            }
        }

        static void StudentGradeManager()
        {
            int[] scores = new int[5];

            for (int i = 0; i < scores.Length; i++)
            {
                Console.Write($"Enter score for Student {i + 1}: ");
                scores[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n--- Report ---");

            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {GetGrade(scores[i])}");
            }

            Console.WriteLine($"\nAverage: {CalculateAverage(scores)}");

            GetMinMax(scores, out int min, out int max);
            Console.WriteLine($"Highest Score: {max}");
            Console.WriteLine($"Lowest Score:  {min}");
        }

        #endregion
    }
}
