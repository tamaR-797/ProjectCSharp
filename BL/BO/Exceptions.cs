namespace BO;

using System;

[Serializable]
public class BlDoesNotExistException : Exception
{
    public BlDoesNotExistException(string message) : base(message) { }
    public BlDoesNotExistException(string message, Exception? inner) : base(message, inner) { }
}

[Serializable]
public class BlAlreadyExistsException : Exception
{
    public BlAlreadyExistsException(string message) : base(message) { }
    public BlAlreadyExistsException(string message, Exception? inner) : base(message, inner) { }
}

[Serializable]
public class BlNullPropertyException : Exception
{
    public BlNullPropertyException(string message) : base(message) { }
    public BlNullPropertyException(string message, Exception? inner) : base(message, inner) { }
}

[Serializable]
public class BlInvalidDataException : Exception
{
    public BlInvalidDataException(string message) : base(message) { }
    public BlInvalidDataException(string message, Exception? inner) : base(message, inner) { }
}
