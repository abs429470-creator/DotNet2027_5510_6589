namespace BO;

[Serializable]
public class BlException : Exception
{
    public BlException(string? message) : base(message) { }
    public BlException(string message, Exception innerException)
                : base(message, innerException) { }
}
[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string? message) : base(message) { }
    public BlDoesNotExistException(string message, Exception innerException)
                : base(message, innerException) { }
}
[Serializable]
public class BlAurgumentNullExeption : Exception
{
    public BlAurgumentNullExeption(string message) : base(message) { }
    public BlAurgumentNullExeption(string message, Exception innerException)
                : base(message, innerException) { }
}

[Serializable]
public class BlInvalidValueException : Exception
{
    public BlInvalidValueException(string message) : base(message) { }
    public BlInvalidValueException(string message, Exception innerException)
                : base(message, innerException) { }
}

[Serializable]
public class BlMissingValueException : Exception
{
    public BlMissingValueException(string message) : base(message) { }
    public BlMissingValueException(string message, Exception innerException)
                : base(message, innerException) { }
}

[Serializable]
public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string message) : base(message) { }
    public BlAlreadyExistsException(string message, Exception innerException)
                : base(message, innerException) { }
}

[Serializable]
public class BlInvalidInputException : Exception
{
    public BlInvalidInputException(string message) : base(message) { }
    public BlInvalidInputException(string message, Exception innerException)
                : base(message, innerException) { }
}


