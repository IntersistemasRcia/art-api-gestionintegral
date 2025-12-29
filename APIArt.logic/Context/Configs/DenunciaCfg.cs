using APIArt.core.Models.Denuncias;
using ArtApiGestionIntegral.core.Models.Denuncias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APIArt.logic.Context.Configs;

public class DenunciaCfg : IEntityTypeConfiguration<Denuncia>
{
    public void Configure(EntityTypeBuilder<Denuncia> builder)
    {
        builder.HasKey(e => e.Interno).HasName("PorInternoDenuncia");

        builder.Property(e => e.AfiCodLocalidad)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.AfiCuil).HasColumnName("AfiCUIL");
        builder.Property(e => e.AfiDocTipo)
            .HasMaxLength(5)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.AfiDomicilioCalle)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.AfiDomicilioDpto)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.AfiDomicilioEntreCalle1)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.AfiDomicilioEntreCalle2)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.AfiDomicilioNro)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.AfiDomicilioPiso)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.AfiEstadoCivil)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.AfiNombre)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.AfiObraSocial)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.AfiSexo)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.AfiTelefono)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.AfieMail)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.Comentario)
            .HasMaxLength(501)
            .IsFixedLength();
        builder.Property(e => e.EmpCiiu).HasColumnName("EmpCIIU");
        builder.Property(e => e.EmpCodLocalidad)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpDomicilioCalle)
            .HasMaxLength(500)
            .IsFixedLength();
        builder.Property(e => e.EmpDomicilioDpto)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpDomicilioEntreCalle1)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpDomicilioEntreCalle2)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpDomicilioNro)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpDomicilioPiso)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpEstCiiu).HasColumnName("EmpEstCIIU");
        builder.Property(e => e.EmpEstCodLocalidad)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpEstCuit).HasColumnName("EmpEstCUIT");
        builder.Property(e => e.EmpEstDomicilioCalle)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpEstDomicilioDpto)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpEstDomicilioEntreCalle1)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpEstDomicilioEntreCalle2)
            .HasMaxLength(20)
            .IsFixedLength();
        builder.Property(e => e.EmpEstDomicilioNro)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpEstDomicilioPiso)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpEstEstablecimiento)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.EmpEstRazonSocial)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.EmpEstTelefonos)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpEsteMail)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpOcCiiu).HasColumnName("EmpOcCIIU");
        builder.Property(e => e.EmpOcCodLocalidad)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpOcCuit).HasColumnName("EmpOcCUIT");
        builder.Property(e => e.EmpOcDomicilioCalle)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpOcDomicilioDpto)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpOcDomicilioEntreCalle1)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpOcDomicilioEntreCalle2)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpOcDomicilioNro)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpOcDomicilioPiso)
            .HasMaxLength(10)
            .IsFixedLength();
        builder.Property(e => e.EmpOcEstablecimiento)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.EmpOcRazonSocial)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.EmpOcSubContrato)
            .HasMaxLength(1)
            .IsUnicode(false)
            .IsFixedLength();
        builder.Property(e => e.EmpOcTelefonos)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpOceMail)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.EmpRazonSocial)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.EmpTelefonos)
            .HasMaxLength(100)
            .IsFixedLength();
        builder.Property(e => e.EmpeMail)
            .HasMaxLength(50)
            .IsFixedLength();
        builder.Property(e => e.OrigenIngreso)
            .HasMaxLength(30)
            .IsFixedLength();
        builder.Property(e => e.PrestadorCuit).HasColumnName("PrestadorCUIT");
        builder.Property(e => e.SiniestroTipo)
            .HasMaxLength(30)
            .IsFixedLength();
        builder.Property(e => e.TrasladoTipo)
            .HasMaxLength(30)
            .IsFixedLength();

        builder.HasMany(e => e.DenunciaSiniestros)
            .WithOne()
            .HasForeignKey(e => e.Denuncia)
            .HasPrincipalKey(e => e.DenunciaNro)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(builder => builder.DenunciaContactoInicial)
            .WithOne()
            .HasForeignKey<DenunciaContactoInicial>(builder => builder.InternoDenuncia)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(builder => builder.DenunciaEstadoTrabajador)
            .WithOne()
            .HasForeignKey<DenunciaEstadoTrabajador>(builder => builder.InternoDenuncia)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(e => e.DenunciaInstancia)
            .WithOne()
            .HasForeignKey(e => e.Denuncia)
            .HasPrincipalKey(e => e.DenunciaNro)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
