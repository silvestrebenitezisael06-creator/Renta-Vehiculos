namespace RentaVehiculos.Api.Common;

/// <summary>404: el recurso solicitado no existe.</summary>
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string mensaje) : base(mensaje) { }
}

/// <summary>400: la petición es válida en formato pero rompe una regla de negocio.</summary>
public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}

/// <summary>409: conflicto con datos existentes (duplicados, registros relacionados...).</summary>
public class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje) { }
}
