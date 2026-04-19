namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Empleado.
/// Representa un empleado dentro del contexto de Cooperativa.
/// Un empleado es una persona que trabaja para la cooperativa.
/// </summary>
public class Empleado
{
    /// <summary>
    /// Identificador de la persona asociada al empleado.
    /// </summary>
    public long PersonaId { get; private set; }

    /// <summary>
    /// Identificador de la agencia donde trabaja el empleado.
    /// </summary>
    public int AgenciaId { get; private set; }

    /// <summary>
    /// Cargo del empleado.
    /// </summary>
    public string Cargo { get; private set; } = null!;

    /// <summary>
    /// Fecha de ingreso del empleado.
    /// </summary>
    public DateTime FechaIngreso { get; private set; }

    /// <summary>
    /// Salario del empleado.
    /// </summary>
    public decimal Salario { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal Empleado() { }

    /// <summary>
    /// Crea una nueva instancia de Empleado con validaciones.
    /// </summary>
    public Empleado(long personaId, int agenciaId, string cargo, DateTime fechaIngreso, decimal salario)
    {
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));

        ArgumentException.ThrowIfNullOrWhiteSpace(cargo, nameof(cargo));

        if (salario < 0)
            throw new ArgumentException("El salario no puede ser negativo", nameof(salario));

        PersonaId = personaId;
        AgenciaId = agenciaId;
        Cargo = cargo.Trim();
        FechaIngreso = fechaIngreso;
        Salario = salario;
    }

    /// <summary>
    /// Actualiza el cargo y salario del empleado.
    /// </summary>
    public void ActualizarCargo(string cargo, decimal salario)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cargo, nameof(cargo));

        if (salario < 0)
            throw new ArgumentException("El salario no puede ser negativo", nameof(salario));

        Cargo = cargo.Trim();
        Salario = salario;
    }
}
