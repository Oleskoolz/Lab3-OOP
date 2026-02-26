namespace Lab3_OOP;

public class InputHandler
{
    public Matrix InputMatrix()
    {
        Console.Write("Input rows: ");
        int rows = int.Parse(Console.ReadLine());

        Console.Write("Input columns: ");
        int cols = int.Parse(Console.ReadLine());

        Matrix matrix = new Matrix(rows, cols);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"Value [{i},{j}]: ");
                double value = double.Parse(Console.ReadLine());
                matrix.SetValue(i, j, value);
            }
        }

        return matrix;
    }

    public Vector InputVector()
    {
        Console.Write("Please enter vector size: ");
        int size = int.Parse(Console.ReadLine());

        Vector vector = new Vector(size);

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Value [{i}]: ");
            vector.SetValue(i, double.Parse(Console.ReadLine()));
        }

        return vector;
    }
}
