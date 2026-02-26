namespace Lab3_OOP;

public class MatrixCalculator
{
    private DimensionValidator validator;

    public MatrixCalculator()
    {
        validator = new DimensionValidator();
    }

    public Matrix Add(Matrix A, Matrix B)
    {
        if (!validator.ValidateMatrixAddition(A, B))
        {
            throw new System.Exception("No match in matrix dimensions");
        }

        Matrix result = new Matrix(A.Rows(), A.Cols());

        for (int i = 0; i < A.Rows(); i++)
        {
            for (int j = 0; j < A.Cols(); j++)
            {
                result.SetValue(i, j, A.GetValue(i, j) + B.GetValue(i, j));
            }
        }

        return result;
    }
}
