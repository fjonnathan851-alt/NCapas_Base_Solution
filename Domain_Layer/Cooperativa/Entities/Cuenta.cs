namespace Domain_Layer.Cooperativa.Entities;

/// <summary>
/// Agregado Raíz: Cuenta.
/// Representa una cuenta bancaria dentro del contexto de Cooperativa.
/// </summary>
public class Cuenta
{
    /// <summary>
    /// Identificador único de la cuenta.
    /// </summary>
    public long Id { get; private set; }

    /// <summary>
    /// Identificador del tipo de cuenta.
    /// </summary>
    public string TipoCuentaId { get; private set; } = null!;

    /// <summary>
    /// Identificador de la agencia donde se abrió la cuenta.
    /// </summary>
    public int AgenciaId { get; private set; }

    /// <summary>
    /// Identificador de la persona propietaria de la cuenta.
    /// </summary>
    public long PersonaId { get; private set; }

    /// <summary>
    /// Identificador del empleado responsable de la cuenta.
    /// </summary>
    public long EmpleadoPersonaId { get; private set; }

    /// <summary>
    /// Número de cuenta.
    /// </summary>
    public string Numero { get; private set; } = null!;

    /// <summary>
    /// Indica si la cuenta está activa.
    /// </summary>
    public bool Activa { get; private set; }

    /// <summary>
    /// Saldo actual de la cuenta.
    /// </summary>
    public decimal Saldo { get; private set; }

    /// <summary>
    /// Fecha de apertura de la cuenta.
    /// </summary>
    public DateTime FechaApertura { get; private set; }

    /// <summary>
    /// Constructor sin parámetros. Únicamente para Entity Framework.
    /// </summary>
    internal Cuenta() { }

    /// <summary>
    /// Crea una nueva instancia de Cuenta con validaciones.
    /// </summary>
    public Cuenta(
        long id,
        string tipoCuentaId,
        int agenciaId,
        long personaId,
        long empleadoPersonaId,
        string numero,
        bool activa,
        decimal saldo,
        DateTime fechaApertura)
    {
        if (id <= 0)
            throw new ArgumentException("El Id debe ser mayor a 0", nameof(id));
        if (agenciaId <= 0)
            throw new ArgumentException("El AgenciaId debe ser mayor a 0", nameof(agenciaId));
        if (personaId <= 0)
            throw new ArgumentException("El PersonaId debe ser mayor a 0", nameof(personaId));
        if (empleadoPersonaId <= 0)
            throw new ArgumentException("El EmpleadoPersonaId debe ser mayor a 0", nameof(empleadoPersonaId));

        ArgumentException.ThrowIfNullOrWhiteSpace(tipoCuentaId, nameof(tipoCuentaId));
        ArgumentException.ThrowIfNullOrWhiteSpace(numero, nameof(numero));

        if (saldo < 0)
            throw new ArgumentException("El saldo no puede ser negativo", nameof(saldo));

        Id = id;
        TipoCuentaId = tipoCuentaId.Trim();
        AgenciaId = agenciaId;
        PersonaId = personaId;
        EmpleadoPersonaId = empleadoPersonaId;
        Numero = numero.Trim();
        Activa = activa;
        Saldo = saldo;
        FechaApertura = fechaApertura;
    }

    /// <summary>
    /// Realiza un depósito en la cuenta.
    /// </summary>
    public void Depositar(decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a 0", nameof(monto));
        if (!Activa)
            throw new InvalidOperationException("No se puede depositar en una cuenta inactiva");

        Saldo += monto;
    }

    /// <summary>
    /// Realiza un retiro de la cuenta.
    /// </summary>
    public void Retirar(decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a 0", nameof(monto));
        if (!Activa)
            throw new InvalidOperationException("No se puede retirar de una cuenta inactiva");
        if (Saldo < monto)
            throw new InvalidOperationException("Saldo insuficiente para realizar el retiro");

        Saldo -= monto;
    }

    /// <summary>
    /// Desactiva la cuenta.
    /// </summary>
    public void Desactivar()
    {
        Activa = false;
    }

    /// <summary>
    /// Activa la cuenta.
    /// </summary>
    public void Activar()
    {
        Activa = true;
    }
}
