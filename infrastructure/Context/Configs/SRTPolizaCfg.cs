using core.Models.SRT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtApiGestionIntegral.logic.Context.Configs;

public class SRTPolizaCfg : IEntityTypeConfiguration<SRTPoliza>
{
    public void Configure(EntityTypeBuilder<SRTPoliza> builder)
    {
        builder.Property(e => e.Interno).HasColumnName("SRTPolizaInterno");

        builder.HasKey(e => e.Interno).HasName("SRTPol_PorSRTPolizaInterno");

        builder.ToTable("SRTPoliza", t => t.ExcludeFromMigrations());

        builder.HasIndex(e => e.Cuit, "SRTPol_PorCUIT");

        builder.HasIndex(e => e.FirmanteArtinterno, "SRTPol_PorFirmanteARTInterno");

        builder.HasIndex(e => e.FirmanteEmpleadorInterno, "SRTPol_PorFirmanteEmpleadorInterno");

        builder.HasIndex(e => e.Numero, "SRTPol_PorNumero");

        builder.HasIndex(e => e.RefEmpleadorInterno, "SRTPol_PorRefEmpleadorInterno");

        builder.HasIndex(e => e.SRTComercializadorInterno, "SRTPol_PorSRTComercializadorInterno");

        builder.Property(e => e.AlicuotaCuotaVariable).HasColumnName("Alicuota_CuotaVariable");
        builder.Property(e => e.AlicuotaFfe).HasColumnName("Alicuota_FFE");
        builder.Property(e => e.AlicuotaNivel).HasColumnName("Alicuota_Nivel");
        builder.Property(e => e.AlicuotaPagoIlt).HasColumnName("Alicuota_PagoILT");
        builder.Property(e => e.AlicuotaSumaFija).HasColumnName("Alicuota_SumaFija");
        builder.Property(e => e.Bonificacion)
            .HasMaxLength(31)
            .IsUnicode(false);
        builder.Property(e => e.Ciiu).HasColumnName("CIIU");
        builder.Property(e => e.ClausulaPenal)
            .HasMaxLength(255)
            .IsUnicode(false);
        builder.Property(e => e.Cuit).HasColumnName("CUIT");
        builder.Property(e => e.EmpleadorDenominacion)
            .HasMaxLength(127)
            .IsUnicode(false)
            .HasColumnName("Empleador_Denominacion");
        builder.Property(e => e.EmpleadorDomicilioAltura)
            .HasMaxLength(31)
            .IsUnicode(false)
            .HasColumnName("Empleador_Domicilio_Altura");
        builder.Property(e => e.EmpleadorDomicilioCalle)
            .HasMaxLength(127)
            .IsUnicode(false)
            .HasColumnName("Empleador_Domicilio_Calle");
        builder.Property(e => e.EmpleadorDomicilioCp).HasColumnName("Empleador_Domicilio_CP");
        builder.Property(e => e.EmpleadorDomicilioDepto)
            .HasMaxLength(31)
            .IsUnicode(false)
            .HasColumnName("Empleador_Domicilio_Depto");
        builder.Property(e => e.EmpleadorDomicilioLocalidadCodigo).HasColumnName("Empleador_Domicilio_Localidad_Codigo");
        builder.Property(e => e.EmpleadorDomicilioLocalidadDescripcion)
            .HasMaxLength(127)
            .IsUnicode(false)
            .HasColumnName("Empleador_Domicilio_Localidad_Descripcion");
        builder.Property(e => e.EmpleadorDomicilioPiso)
            .HasMaxLength(31)
            .IsUnicode(false)
            .HasColumnName("Empleador_Domicilio_Piso");
        builder.Property(e => e.EmpleadorDomicilioProvinciaCodigo).HasColumnName("Empleador_Domicilio_Provincia_Codigo");
        builder.Property(e => e.EmpleadorDomicilioProvinciaDescripcion)
            .HasMaxLength(127)
            .IsUnicode(false)
            .HasColumnName("Empleador_Domicilio_Provincia_Descripcion");
        builder.Property(e => e.EmpleadorEmail)
            .HasMaxLength(63)
            .IsUnicode(false)
            .HasColumnName("Empleador_Email");
        builder.Property(e => e.EmpleadorMovil)
            .HasMaxLength(31)
            .IsUnicode(false)
            .HasColumnName("Empleador_Movil");
        builder.Property(e => e.EmpleadorTelefono)
            .HasMaxLength(31)
            .IsUnicode(false)
            .HasColumnName("Empleador_Telefono");
        builder.Property(e => e.EstadoCodigo).HasColumnName("Estado_Codigo");
        builder.Property(e => e.EstadoFecha)
            .HasColumnType("datetime")
            .HasColumnName("Estado_Fecha");
        builder.Property(e => e.FirmanteArtinterno).HasColumnName("FirmanteARTInterno");
        builder.Property(e => e.MovimientoCodigoOperacion).HasColumnName("Movimiento_CodigoOperacion");
        builder.Property(e => e.MovimientoFecha)
            .HasColumnType("datetime")
            .HasColumnName("Movimiento_Fecha");
        builder.Property(e => e.MovimientoPdmId).HasColumnName("Movimiento_PdmId");
        builder.Property(e => e.ReferenciaArt)
            .HasMaxLength(31)
            .IsUnicode(false)
            .HasColumnName("ReferenciaART");
        builder.Property(e => e.SRTComercializadorInterno).HasColumnName("SRTComercializadorInterno");
        builder.Property(e => e.VigenciaDesde).HasColumnName("Vigencia_Desde");
        builder.Property(e => e.VigenciaHasta).HasColumnName("Vigencia_Hasta");

        builder.HasOne(x => x.SRTComercializador)
            .WithMany()
            .HasForeignKey(x => x.SRTComercializadorInterno)
            .IsRequired(true);

        builder.HasOne(x => x.SRTComercializadorAsociado)
            .WithMany()
            .HasForeignKey(x => x.SRTComercializadorAsociadoInterno)
            .IsRequired(false);

        builder.HasOne(x => x.FirmanteArt)
            .WithMany()
            .HasForeignKey(x => x.FirmanteArtinterno)
            .HasPrincipalKey(x => x.SrtfirmantePolizaInterno)
            .IsRequired(false);

        builder.HasOne(x => x.FirmanteEmpleador)
            .WithMany()
            .HasForeignKey(x => x.FirmanteEmpleadorInterno)
            .HasPrincipalKey(x => x.SrtfirmantePolizaInterno)
            .IsRequired(false);
    }
}
