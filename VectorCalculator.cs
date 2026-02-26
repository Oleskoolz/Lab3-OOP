namespace Lab3_OOP;

public class VectorCalculator
{
    private DimensionValidator validator;

    public VectorCalculator()
    {
        validator = new DimensionValidator();
    }

    public Vector Add(Vector a, Vector b)
    {
        if (!validator.ValidateVectorAddition(a, b))
        {
            throw new System.Exception("No match in vector dimensions");
        }

        Vector result = new Vector(a.Size());

        for (int i = 0; i < a.Size(); i++)
        {
            result.SetValue(i, a.GetValue(i) + b.GetValue(i));
        }

        return result;
    }
}
