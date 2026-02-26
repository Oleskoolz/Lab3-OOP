using System.Collections.Generic;

namespace Lab3_OOP;

public class MatrixRepository
{
    private List<Matrix> matrices;

    public MatrixRepository()
    {
        matrices = new List<Matrix>();
    }

    public void AddMatrix(Matrix m)
    {
        matrices.Add(m);
    }

    public Matrix GetMatrix(int index)
    {
        return matrices[index];
    }
}
