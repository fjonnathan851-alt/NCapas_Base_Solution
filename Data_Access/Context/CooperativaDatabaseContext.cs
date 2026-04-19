using System;
using System.Collections.Generic;
using Data_Access_Layer.Entities.Cooperativa;
using Microsoft.EntityFrameworkCore;

namespace Data_Access.Context;

public partial class CooperativaDatabaseContext : DbContext
{
    public CooperativaDatabaseContext()
    {
    }

    public CooperativaDatabaseContext(DbContextOptions<CooperativaDatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Agencium> Agencia { get; set; }

    public virtual DbSet<Ciudad> Ciudads { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Credito> Creditos { get; set; }

    public virtual DbSet<CreditoDetalleCuotum> CreditoDetalleCuota { get; set; }

    public virtual DbSet<Cuentum> Cuenta { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<TipoCredito> TipoCreditos { get; set; }

    public virtual DbSet<TipoCuentum> TipoCuenta { get; set; }

    public virtual DbSet<TipoTransaccion> TipoTransaccions { get; set; }

    public virtual DbSet<Transaccion> Transaccions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-4Q78RG0\\SQLEXPRESS;Database=CooperativaDb_2025;User Id=sa;Password=fernando2305;Encrypt=False;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agencium>(entity =>
        {
            entity.HasKey(e => e.AgenciaId);

            entity.ToTable("AGENCIA");

            entity.HasIndex(e => e.CiudadId, "TIENE_FK");

            entity.Property(e => e.AgenciaId)
                .ValueGeneratedNever()
                .HasColumnName("AGENCIA_ID");
            entity.Property(e => e.AgenciaDireccion)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("AGENCIA_DIRECCION");
            entity.Property(e => e.AgenciaLatitud).HasColumnName("AGENCIA_LATITUD");
            entity.Property(e => e.AgenciaLongitud).HasColumnName("AGENCIA_LONGITUD");
            entity.Property(e => e.AgenciaNombre)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("AGENCIA_NOMBRE");
            entity.Property(e => e.AgenciaTelefono)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("AGENCIA_TELEFONO");
            entity.Property(e => e.CiudadId).HasColumnName("CIUDAD_ID");

            entity.HasOne(d => d.Ciudad).WithMany(p => p.Agencia)
                .HasForeignKey(d => d.CiudadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AGENCIA_TIENE_CIUDAD");
        });

        modelBuilder.Entity<Ciudad>(entity =>
        {
            entity.ToTable("CIUDAD");

            entity.Property(e => e.CiudadId)
                .ValueGeneratedNever()
                .HasColumnName("CIUDAD_ID");
            entity.Property(e => e.CiudadNombre)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("CIUDAD_NOMBRE");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.PersonaId);

            entity.ToTable("CLIENTE");

            entity.HasIndex(e => e.AgenciaId, "REGISTRA_CLIENTE_FK");

            entity.Property(e => e.PersonaId)
                .ValueGeneratedNever()
                .HasColumnName("PERSONA_ID");
            entity.Property(e => e.AgenciaId).HasColumnName("AGENCIA_ID");
            entity.Property(e => e.ClienteCalifRiesgo).HasColumnName("CLIENTE_CALIF_RIESGO");
            entity.Property(e => e.ClienteFechaRegistro)
                .HasColumnType("datetime")
                .HasColumnName("CLIENTE_FECHA_REGISTRO");

            entity.HasOne(d => d.Agencia).WithMany(p => p.Clientes)
                .HasForeignKey(d => d.AgenciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CLIENTE_REGISTRA__AGENCIA");

            entity.HasOne(d => d.Persona).WithOne(p => p.Cliente)
                .HasForeignKey<Cliente>(d => d.PersonaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CLIENTE_PERSONA_E_PERSONA");
        });

        modelBuilder.Entity<Credito>(entity =>
        {
            entity.ToTable("CREDITO");

            entity.HasIndex(e => e.PersonaId, "CREDITO_EMPLEADO_FK");

            entity.HasIndex(e => e.TipoCredId, "CREDITO_TIPO_FK");

            entity.HasIndex(e => e.CuentaId, "CUENTA_CREDITO_FK");

            entity.Property(e => e.CreditoId)
                .ValueGeneratedNever()
                .HasColumnName("CREDITO_ID");
            entity.Property(e => e.CreditoActivo).HasColumnName("CREDITO_ACTIVO");
            entity.Property(e => e.CreditoFechaConcesion)
                .HasColumnType("datetime")
                .HasColumnName("CREDITO_FECHA_CONCESION");
            entity.Property(e => e.CreditoFechaReg)
                .HasColumnType("datetime")
                .HasColumnName("CREDITO_FECHA_REG");
            entity.Property(e => e.CreditoMonto)
                .HasColumnType("money")
                .HasColumnName("CREDITO_MONTO");
            entity.Property(e => e.CreditoPlazo).HasColumnName("CREDITO_PLAZO");
            entity.Property(e => e.CuentaId).HasColumnName("CUENTA_ID");
            entity.Property(e => e.PersonaId).HasColumnName("PERSONA_ID");
            entity.Property(e => e.TipoCredId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("TIPO_CRED_ID");

            entity.HasOne(d => d.Cuenta).WithMany(p => p.Creditos)
                .HasForeignKey(d => d.CuentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CREDITO_CUENTA_CR_CUENTA");

            entity.HasOne(d => d.Persona).WithMany(p => p.Creditos)
                .HasForeignKey(d => d.PersonaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CREDITO_CREDITO_E_EMPLEADO");

            entity.HasOne(d => d.TipoCred).WithMany(p => p.Creditos)
                .HasForeignKey(d => d.TipoCredId)
                .HasConstraintName("FK_CREDITO_CREDITO_T_TIPO_CRE");
        });

        modelBuilder.Entity<CreditoDetalleCuotum>(entity =>
        {
            entity.HasKey(e => e.CredDetId);

            entity.ToTable("CREDITO_DETALLE_CUOTA");

            entity.HasIndex(e => e.CreditoId, "CREDITO_CUOTAS_FK");

            entity.HasIndex(e => e.PersonaId, "EMPLEADO_COBRA_FK");

            entity.Property(e => e.CredDetId)
                .ValueGeneratedNever()
                .HasColumnName("CRED_DET_ID");
            entity.Property(e => e.CredDetIdCapPend)
                .HasColumnType("money")
                .HasColumnName("CRED_DET_ID_CAP_PEND");
            entity.Property(e => e.CredDetIdCapital)
                .HasColumnType("money")
                .HasColumnName("CRED_DET_ID_CAPITAL");
            entity.Property(e => e.CredDetIdFecPagoEsp)
                .HasColumnType("datetime")
                .HasColumnName("CRED_DET_ID_FEC_PAGO_ESP");
            entity.Property(e => e.CredDetIdFecPagoReal)
                .HasColumnType("datetime")
                .HasColumnName("CRED_DET_ID_FEC_PAGO_REAL");
            entity.Property(e => e.CredDetIdIntMora)
                .HasColumnType("money")
                .HasColumnName("CRED_DET_ID_INT_MORA");
            entity.Property(e => e.CredDetIdInteres)
                .HasColumnType("money")
                .HasColumnName("CRED_DET_ID_INTERES");
            entity.Property(e => e.CredDetIdNroCuota).HasColumnName("CRED_DET_ID_NRO_CUOTA");
            entity.Property(e => e.CredDetIdObservaciones)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("CRED_DET_ID_OBSERVACIONES");
            entity.Property(e => e.CreditoId).HasColumnName("CREDITO_ID");
            entity.Property(e => e.PersonaId).HasColumnName("PERSONA_ID");

            entity.HasOne(d => d.Credito).WithMany(p => p.CreditoDetalleCuota)
                .HasForeignKey(d => d.CreditoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CREDITO__CREDITO_C_CREDITO");

            entity.HasOne(d => d.Persona).WithMany(p => p.CreditoDetalleCuota)
                .HasForeignKey(d => d.PersonaId)
                .HasConstraintName("FK_CREDITO__EMPLEADO__EMPLEADO");
        });

        modelBuilder.Entity<Cuentum>(entity =>
        {
            entity.HasKey(e => e.CuentaId);

            entity.ToTable("CUENTA");

            entity.HasIndex(e => e.AgenciaId, "AGENCIA_CUENTA_FK");

            entity.HasIndex(e => e.PersonaId, "CLIENTE_CUENTA_FK");

            entity.HasIndex(e => e.TipoCuentaId, "CUENTA_TIPO_FK");

            entity.HasIndex(e => e.EmpPersonaId, "EMPLEADO_RESP_CUENTA_FK");

            entity.Property(e => e.CuentaId)
                .ValueGeneratedNever()
                .HasColumnName("CUENTA_ID");
            entity.Property(e => e.AgenciaId).HasColumnName("AGENCIA_ID");
            entity.Property(e => e.CuentaActiva).HasColumnName("CUENTA_ACTIVA");
            entity.Property(e => e.CuentaFechaApertura)
                .HasColumnType("datetime")
                .HasColumnName("CUENTA_FECHA_APERTURA");
            entity.Property(e => e.CuentaNro)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CUENTA_NRO");
            entity.Property(e => e.CuentaSaldo)
                .HasColumnType("money")
                .HasColumnName("CUENTA_SALDO");
            entity.Property(e => e.EmpPersonaId).HasColumnName("EMP_PERSONA_ID");
            entity.Property(e => e.PersonaId).HasColumnName("PERSONA_ID");
            entity.Property(e => e.TipoCuentaId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("TIPO_CUENTA_ID");

            entity.HasOne(d => d.Agencia).WithMany(p => p.Cuenta)
                .HasForeignKey(d => d.AgenciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CUENTA_AGENCIA_C_AGENCIA");

            entity.HasOne(d => d.EmpPersona).WithMany(p => p.Cuenta)
                .HasForeignKey(d => d.EmpPersonaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CUENTA_EMPLEADO__EMPLEADO");

            entity.HasOne(d => d.Persona).WithMany(p => p.Cuenta)
                .HasForeignKey(d => d.PersonaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CUENTA_CLIENTE_C_CLIENTE");

            entity.HasOne(d => d.TipoCuenta).WithMany(p => p.Cuenta)
                .HasForeignKey(d => d.TipoCuentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CUENTA_CUENTA_TI_TIPO_CUE");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.PersonaId);

            entity.ToTable("EMPLEADO");

            entity.HasIndex(e => e.AgenciaId, "TIENE_EMPLEADO_FK");

            entity.Property(e => e.PersonaId)
                .ValueGeneratedNever()
                .HasColumnName("PERSONA_ID");
            entity.Property(e => e.AgenciaId).HasColumnName("AGENCIA_ID");
            entity.Property(e => e.EmpleadoCargo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMPLEADO_CARGO");
            entity.Property(e => e.EmpleadoFechaIngreso)
                .HasColumnType("datetime")
                .HasColumnName("EMPLEADO_FECHA_INGRESO");
            entity.Property(e => e.EmpleadoSalario)
                .HasColumnType("money")
                .HasColumnName("EMPLEADO_SALARIO");

            entity.HasOne(d => d.Agencia).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.AgenciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPLEADO_TIENE_EMP_AGENCIA");

            entity.HasOne(d => d.Persona).WithOne(p => p.Empleado)
                .HasForeignKey<Empleado>(d => d.PersonaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPLEADO_PERSONA_E_PERSONA");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("PERSONA");

            entity.Property(e => e.PersonaId)
                .ValueGeneratedNever()
                .HasColumnName("PERSONA_ID");
            entity.Property(e => e.PersonaApellidos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PERSONA_APELLIDOS");
            entity.Property(e => e.PersonaDireccion)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("PERSONA_DIRECCION");
            entity.Property(e => e.PersonaEmail)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("PERSONA_EMAIL");
            entity.Property(e => e.PersonaFechaNacimiento)
                .HasColumnType("datetime")
                .HasColumnName("PERSONA_FECHA_NACIMIENTO");
            entity.Property(e => e.PersonaNombres)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PERSONA_NOMBRES");
            entity.Property(e => e.PersonaNroIdentificacion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PERSONA_NRO_IDENTIFICACION");
            entity.Property(e => e.PersonaTelefono)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("PERSONA_TELEFONO");

            entity.HasMany(d => d.Creditos).WithMany(p => p.Personas)
                .UsingEntity<Dictionary<string, object>>(
                    "CreditoDetalleGarante",
                    r => r.HasOne<Credito>().WithMany()
                        .HasForeignKey("CreditoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CREDITO__CREDITO_D_CREDITO"),
                    l => l.HasOne<Persona>().WithMany()
                        .HasForeignKey("PersonaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CREDITO__CREDITO_D_PERSONA"),
                    j =>
                    {
                        j.HasKey("PersonaId", "CreditoId");
                        j.ToTable("CREDITO_DETALLE_GARANTE");
                        j.HasIndex(new[] { "CreditoId" }, "CREDITO_DETALLE_GARANTE2_FK");
                        j.HasIndex(new[] { "PersonaId" }, "CREDITO_DETALLE_GARANTE_FK");
                        j.IndexerProperty<long>("PersonaId").HasColumnName("PERSONA_ID");
                        j.IndexerProperty<long>("CreditoId").HasColumnName("CREDITO_ID");
                    });
        });

        modelBuilder.Entity<TipoCredito>(entity =>
        {
            entity.HasKey(e => e.TipoCredId);

            entity.ToTable("TIPO_CREDITO");

            entity.Property(e => e.TipoCredId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("TIPO_CRED_ID");
            entity.Property(e => e.TipoCredDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO_CRED_DESCRIPCION");
        });

        modelBuilder.Entity<TipoCuentum>(entity =>
        {
            entity.HasKey(e => e.TipoCuentaId);

            entity.ToTable("TIPO_CUENTA");

            entity.Property(e => e.TipoCuentaId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("TIPO_CUENTA_ID");
            entity.Property(e => e.TipoCuentaNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO_CUENTA_NOMBRE");
        });

        modelBuilder.Entity<TipoTransaccion>(entity =>
        {
            entity.HasKey(e => e.TipoTransId);

            entity.ToTable("TIPO_TRANSACCION");

            entity.Property(e => e.TipoTransId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("TIPO_TRANS_ID");
            entity.Property(e => e.TipoTransDescripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO_TRANS_DESCRIPCION");
        });

        modelBuilder.Entity<Transaccion>(entity =>
        {
            entity.ToTable("TRANSACCION");

            entity.HasIndex(e => e.AgenciaId, "AGENCIA_TRANSACCION_FK");

            entity.HasIndex(e => e.CuentaId, "CUENTA_DETALLE_TRANSACCION_FK");

            entity.HasIndex(e => e.PersonaId, "EMPLEADO_TRANSACCION_FK");

            entity.HasIndex(e => e.TipoTransId, "TRANS_TIPO_FK");

            entity.Property(e => e.TransaccionId)
                .ValueGeneratedNever()
                .HasColumnName("TRANSACCION_ID");
            entity.Property(e => e.AgenciaId).HasColumnName("AGENCIA_ID");
            entity.Property(e => e.CuentaId).HasColumnName("CUENTA_ID");
            entity.Property(e => e.PersonaId).HasColumnName("PERSONA_ID");
            entity.Property(e => e.TipoTransId)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("TIPO_TRANS_ID");
            entity.Property(e => e.TransaccionFecha)
                .HasColumnType("datetime")
                .HasColumnName("TRANSACCION_FECHA");
            entity.Property(e => e.TransaccionMonto)
                .HasColumnType("money")
                .HasColumnName("TRANSACCION_MONTO");

            entity.HasOne(d => d.Agencia).WithMany(p => p.Transaccions)
                .HasForeignKey(d => d.AgenciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TRANSACC_AGENCIA_T_AGENCIA");

            entity.HasOne(d => d.Cuenta).WithMany(p => p.Transaccions)
                .HasForeignKey(d => d.CuentaId)
                .HasConstraintName("FK_TRANSACC_CUENTA_DE_CUENTA");

            entity.HasOne(d => d.Persona).WithMany(p => p.Transaccions)
                .HasForeignKey(d => d.PersonaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TRANSACC_EMPLEADO__EMPLEADO");

            entity.HasOne(d => d.TipoTrans).WithMany(p => p.Transaccions)
                .HasForeignKey(d => d.TipoTransId)
                .HasConstraintName("FK_TRANSACC_TRANS_TIP_TIPO_TRA");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
