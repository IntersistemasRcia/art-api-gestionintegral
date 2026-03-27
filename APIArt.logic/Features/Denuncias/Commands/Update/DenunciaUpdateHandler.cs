using APIArt.core.Contracts;
using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using APIArt.logic.Features.Denuncias.Commands.Create;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Models.Denuncias;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArtApiGestionIntegral.logic.Features.Denuncias.Commands.Update;

public class DenunciaUpdateHandler : IRequestHandler<DenunciaUpdateCommand, DenunciaVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciaUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<DenunciaVm> Handle(DenunciaUpdateCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var record = await unitOfWork.Repository<Denuncia>().GetFirstOrDefaultAsync(request.Interno);
            if (record == null)
            {
                throw new KeyNotFoundException($"Denuncia no encontrada {request.Interno}");
            }

            mapper.Map(request, record);

            //record.DenunciaNro = request.DenunciaNro;

            //Denuncia Siniestro
            

            record.DenunciaSiniestros = (await unitOfWork.Repository<DenunciaSiniestro>().GetAllAsync(d => d.Denuncia == record.DenunciaNro)).ToList();
            if (record.DenunciaSiniestros.Any())
            {
                var denunciaSiniestro = record.DenunciaSiniestros.FirstOrDefault()!;
                denunciaSiniestro.Descripcion = request.Descripcion;
                denunciaSiniestro.SiniestroFecha = request.FechaHoraSiniestro.HasValue ? DateTimeHelper.ToClarionDate(request.FechaHoraSiniestro.Value) : (int?)null;
                denunciaSiniestro.SiniestroHora = request.FechaHoraSiniestro.HasValue ? DateTimeHelper.ToClarionTime(request.FechaHoraSiniestro.Value) : (int?)null;
                denunciaSiniestro.EnViaPublica = request.EnViaPublica;
                denunciaSiniestro.Roam = request.Roam;
                denunciaSiniestro.RoamNumero = request.RoamNumero;
                denunciaSiniestro.RoamAnio = (short)request.RoamAnio;
                denunciaSiniestro.RoamInterno = (short)request.RoamInterno;
                denunciaSiniestro.Estado = request.EstadoDenunciaSiniestro;
                denunciaSiniestro.TomaConocimientoFecha = request.FechaHoraTomaConocimientoSiniestro.HasValue ? DateTimeHelper.ToClarionDate(request.FechaHoraTomaConocimientoSiniestro.Value.Date) : (int?)null;
            }
            else
            {
                var denunciaSiniestro = new DenunciaSiniestro
                {
                    Descripcion = request.Descripcion,
                    SiniestroFecha = request.FechaHoraSiniestro.HasValue ? DateTimeHelper.ToClarionDate(request.FechaHoraSiniestro.Value) : (int?)null,
                    SiniestroHora = request.FechaHoraSiniestro.HasValue ? DateTimeHelper.ToClarionTime(request.FechaHoraSiniestro.Value) : (int?)null,
                    EnViaPublica = request.EnViaPublica,
                    Roam = request.Roam,
                    RoamNumero = request.RoamNumero,
                    RoamAnio = (short)request.RoamAnio,
                    RoamInterno = (short)request.RoamInterno,
                    Estado = request.EstadoDenunciaSiniestro,
                    TomaConocimientoFecha = request.FechaHoraTomaConocimientoSiniestro.HasValue ? DateTimeHelper.ToClarionDate(request.FechaHoraTomaConocimientoSiniestro.Value.Date) : (int?)null,
                };

                record.DenunciaSiniestros.Add(denunciaSiniestro);
            }

            //Contacto inicial
            record.DenunciaContactoInicial = await unitOfWork.Repository<DenunciaContactoInicial>().GetFirstOrDefaultAsync(x => x.InternoDenuncia == record.Interno);
            if (record.DenunciaContactoInicial != null)
            {
                record.DenunciaContactoInicial.Telefono = request.ConIniTelefono;
                record.DenunciaContactoInicial.ApellidoNombres = request.ConIniApellidoNombres;
                record.DenunciaContactoInicial.RelacionConFamiliar = request.ConIniRelacionConFamiliar;
                record.DenunciaContactoInicial.TipoDenuncia = request.ConIniTipoDenuncia;
                record.DenunciaContactoInicial.TipoSiniestro = request.ConIniTipoSiniestro;
                record.DenunciaContactoInicial.CodLocalidad = request.ConIniCodLocalidad;
                record.DenunciaContactoInicial.CodPostal = request.ConIniCodPostal;
                record.DenunciaContactoInicial.Localidad = request.ConIniLocalidad;
                record.DenunciaContactoInicial.DomicilioCalle = request.ConIniDomicilioCalle;
                record.DenunciaContactoInicial.DomicilioNumero = request.ConIniDomicilioNumero;
                record.DenunciaContactoInicial.DomicilioPiso = request.ConIniDomicilioPiso;
                record.DenunciaContactoInicial.DomicilioDepartamento = request.ConIniDomicilioDepartamento;
                record.DenunciaContactoInicial.DomicilioEntreCalle = request.ConIniDomicilioEntreCalle;
                record.DenunciaContactoInicial.DomicilioYCalle = request.ConIniDomicilioYCalle;
            }


            //Estado Trabajador
            record.DenunciaEstadoTrabajador = await unitOfWork.Repository<DenunciaEstadoTrabajador>().GetFirstOrDefaultAsync(x => x.InternoDenuncia == record.Interno);
            if (record.DenunciaEstadoTrabajador != null)
            {
                record.DenunciaEstadoTrabajador.ContextoDenuncia = request.EstTrabContextoDenuncia;
                record.DenunciaEstadoTrabajador.EstaConsciente = request.EstTrabEstaConsciente;
                record.DenunciaEstadoTrabajador.Color = request.EstTrabColor;
                record.DenunciaEstadoTrabajador.Habla = request.EstTrabHabla;
                record.DenunciaEstadoTrabajador.Gravedad = request.EstTrabGravedad;
                record.DenunciaEstadoTrabajador.Respira = request.EstTrabRespira;
                record.DenunciaEstadoTrabajador.Observaciones = request.EstTrabObservaciones;
                record.DenunciaEstadoTrabajador.TieneHemorragia = request.EstTrabTieneHemorragia;
                record.DenunciaEstadoTrabajador.VerificaContactoInicial = request.EstTrabVerificaContactoInicial;
                record.DenunciaEstadoTrabajador.PrestadorTraslado = request.EstTrabPrestadorTraslado;
            }



            //Denuncia INstancia a imagenes
            record.DenunciaInstancia = (List<DenunciaInstancia>?)await unitOfWork.Repository<DenunciaInstancia>().GetAllAsync(x => x.Denuncia == record.DenunciaNro);
            record.DenunciaInstancia[0].DenunciaInstanciaImagenes = (List<DenunciaInstanciaImagen>?)await unitOfWork.Repository<DenunciaInstanciaImagen>().GetAllAsync(x => x.InternoDenInst == record.DenunciaInstancia[0].Interno);

            var existingRecords = record.DenunciaInstancia[0].DenunciaInstanciaImagenes;
            var existingRecordIds = existingRecords.Select(r => r.Interno).ToHashSet();

            foreach (var incomingRecord in request.DenunciaInstanciaImagenes)
            {
                if (existingRecordIds.Contains(incomingRecord.Interno))
                {
                    //Actualizo registro existente
                    var recordToUpdate = existingRecords.First(r => r.Interno == incomingRecord.Interno);
                    recordToUpdate.ArchivoNombre = incomingRecord.ArchivoNombre;
                    recordToUpdate.TipoDocumentacion = incomingRecord.TipoDocumentacion;
                    recordToUpdate.Imagen = Convert.FromBase64String(incomingRecord.Imagen);

                    var indexOf = existingRecords.IndexOf(recordToUpdate);
                    record.DenunciaInstancia[0].DenunciaInstanciaImagenes[indexOf] = recordToUpdate;
                }
                else
                {
                    //Genero nuevos registros
                    var denunciaInstanciaImagen = mapper.Map<DenunciaInstanciaImagen>(incomingRecord);
                    denunciaInstanciaImagen.Imagen = Convert.FromBase64String(incomingRecord.Imagen);
                    record.DenunciaInstancia[0].DenunciaInstanciaImagenes.Add(denunciaInstanciaImagen);
                }
            }

            //Manejo el borrado de Internos que no vienen en el request
            var incomingRecordIds = request.DenunciaInstanciaImagenes.Select(r => r.Interno).ToHashSet();
            var recordsToDelete = existingRecords.Where(r => !incomingRecordIds.Contains(r.Interno)).ToList();
            foreach (var recordToDelete in recordsToDelete)
            {
                record.DenunciaInstancia[0].DenunciaInstanciaImagenes.Remove(recordToDelete);
                unitOfWork.Repository<DenunciaInstanciaImagen>().Delete(recordToDelete);
            }

            await unitOfWork.Repository<Denuncia>().UpdateAsync(record);

            await unitOfWork.CommitAsync();

            var data = mapper.Map<DenunciaVm>(record);

            //data.DenunciaInstanciaImagenes = mapper.Map<List<DenunciaInstanciaImagenVm>>(request.DenunciaInstanciaImagenes);

            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.InnerException?.Message);
            throw;
        }


    }
}
