namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Cliente.
/// Representa un cliente dentro del contexto de Cooperativa.
/// Un cliente es una persona que tiene relación con la cooperativa.
/// </summary>
public class Cliente
{
    /// <summary>
    /// Identificador de la persona asociada al cliente.
    /// </summary>
    public long PersonaId { get; private set; }

    /// <summary>
    /// Identificador de la agencia donde se registró el cliente.
    /// </summary>
    public int AgenciaId { get; private set; }

    /// <summary>
    /// Fecha de registro del cliente.
    /// </summary>
    public DateTime FechaRegistro { get; private set; }

    /// <summary>
    /// Calificación de riesgo del cliente (0-100).
    /// </summary>
    public int CalificacionRiesgo { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal Cliente() { }

    /// <summary>
    /// Crea una nueva instancia de Cliente con validaciones.
    /// </summary>
    public Cliente(long personaId, int agenciaId, DateTime fechaRegistro, int calificacionRiesgo)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));
        if (calificacionRiesgo < 0 || calificacionRiesgo > 100)
            throw new ArgumentException("La calificación de riesgo debe estar entre 0 y 100", nameof(calificacionRiesgo));

        PersonaId = personaId;
        AgenciaId = agenciaId;
        FechaRegistro = fechaRegistro;
        CalificacionRiesgo = calificacionRiesgo;
    }

    /// <summary>
    /// Actualiza la calificación de riesgo del cliente.
    /// </summary>
    public void ActualizarCalificacionRiesgo(int calificacionRiesgo)
    {
        if (calificacionRiesgo < 0 || calificacionRiesgo > 100)
            throw new ArgumentException("La calificación de riesgo debe estar entre 0 y 100", nameof(calificacionRiesgo));

        CalificacionRiesgo = calificacionRiesgo;
    }
}
