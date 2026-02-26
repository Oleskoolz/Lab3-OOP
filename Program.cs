namespace Lab3_OOP;

class Program
{
    static void Main()
    {
        InputHandler inputHandler = new InputHandler();
        MatrixCalculator matrixCalculator = new MatrixCalculator();
        VectorCalculator vectorCalculator = new VectorCalculator();
        MatrixRepository matrixRepository = new MatrixRepository();
        VectorRepository vectorRepository = new VectorRepository();

        Console.WriteLine("=== Matrix Addition ===");

        Console.WriteLine("Enter first matrix:");
        Matrix matrixA = inputHandler.InputMatrix();
        matrixRepository.AddMatrix(matrixA);

        Console.WriteLine("Enter second matrix:");
        Matrix matrixB = inputHandler.InputMatrix();
        matrixRepository.AddMatrix(matrixB);

        Matrix matrixResult = matrixCalculator.Add(matrixRepository.GetMatrix(0), matrixRepository.GetMatrix(1));

        Console.WriteLine("Matrix A:");
        matrixRepository.GetMatrix(0).Display();

        Console.WriteLine("Matrix B:");
        matrixRepository.GetMatrix(1).Display();

        Console.WriteLine("Result (A + B):");
        matrixResult.Display();

        Console.WriteLine("=== Vector Addition ===");

        Console.WriteLine("Enter first vector:");
        Vector vectorA = inputHandler.InputVector();
        vectorRepository.AddVector(vectorA);

        Console.WriteLine("Enter second vector:");
        Vector vectorB = inputHandler.InputVector();
        vectorRepository.AddVector(vectorB);

        Vector vectorResult = vectorCalculator.Add(vectorRepository.GetVector(0), vectorRepository.GetVector(1));

        Console.WriteLine("Vector A:");
        vectorRepository.GetVector(0).Display();

        Console.WriteLine("Vector B:");
        vectorRepository.GetVector(1).Display();

        Console.WriteLine("Result (A + B):");
        vectorResult.Display();
    }
}
