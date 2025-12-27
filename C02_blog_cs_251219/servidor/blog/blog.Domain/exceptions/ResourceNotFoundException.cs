namespace blog.Domain.Exceptions;

public class ResourceNotFoundException : Exception
{
    public string ResourceName { get; }
    public string FieldName { get; }
    public object FieldValue { get; }

    public ResourceNotFoundException(string resourceName, string fieldName, object fieldValue)
        : base($"{resourceName} no encontrado con {fieldName}: '{fieldValue}'")
    {
        ResourceName = resourceName;
        FieldName = fieldName;
        FieldValue = fieldValue;
    }
}
