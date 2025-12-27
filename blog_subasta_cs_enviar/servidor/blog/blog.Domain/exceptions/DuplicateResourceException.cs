namespace blog.Domain.Exceptions;

public class DuplicateResourceException : Exception
{
    public string ResourceName { get; }
    public string FieldName { get; }
    public object FieldValue { get; }

    public DuplicateResourceException(string resourceName, string fieldName, object fieldValue)
        : base($"{resourceName} ya existe con {fieldName}: '{fieldValue}'")
    {
        ResourceName = resourceName;
        FieldName = fieldName;
        FieldValue = fieldValue;
    }
}
