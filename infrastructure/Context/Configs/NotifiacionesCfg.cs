using core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace infrastructure.Context.Configs;

public class NotifiacionesCfg : IEntityTypeConfiguration<Notificacion>
{
    public void Configure(EntityTypeBuilder<Notificacion> builder)
    {
        builder.Property(n => n.Interno).HasColumnName("Interno");

        //relaciones
        builder
             .HasOne(m => m.Modulos)
             .WithMany()
             .HasForeignKey(n => n.ModuloInterno);

    }
}
