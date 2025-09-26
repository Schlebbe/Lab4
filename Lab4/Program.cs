namespace Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle circle = new Circle(5);
            Circle circle2 = new Circle(6);

            Triangle triangle = new Triangle(7, 5, 3);
            Triangle triangle2 = new Triangle(6, 6, 6);

            PrintCircleInfo(circle);
            //PrintCircleInfo(circle2);
            PrintTriangleInfo(triangle);
            //PrintTriangleInfo(triangle2);
        }

        // Print information about a circle
        static void PrintCircleInfo(Circle circle)
        {
            Console.WriteLine($"Area: {circle.Getarea()}");
            Console.WriteLine($"Circumference: {circle.GetCircumference()}");
            Console.WriteLine($"Volume: {circle.GetVolume()}");
            Console.WriteLine();
        }
        // Print information about a triangle
        static void PrintTriangleInfo(Triangle triangle)
        {
            Console.WriteLine($"Area: {triangle.Getarea()}");
            Console.WriteLine($"Circumference: {triangle.GetCircumference()}");
            Console.WriteLine();
        }
    }
}
