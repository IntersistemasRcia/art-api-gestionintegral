using core.Contracts;
using core.Exceptions;
using core.Models;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using WkHtmlToPdfDotNet;

namespace core.Features.Presentaciones.Commands.GetConstancia;

public class PresentacionGetConstanciaHandler : IRequestHandler<PresentacionGetConstanciaCommand, byte[]>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private readonly IWkHtmlToPdfService _pdfService;

    public PresentacionGetConstanciaHandler(IUnitOfWork unitOfWork, IConfiguration configuration, IWkHtmlToPdfService pdfService)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
        _pdfService = pdfService;
    }

    public async Task<byte[]> Handle(
        PresentacionGetConstanciaCommand request, CancellationToken cancellationToken)
    {
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (presentacion == null)
            throw new NotFoundException("Presentación no encontrada");

        if (presentacion.ConstanciaArchivo == null)
        {
            GenerateConstancia(presentacion);
            await _unitOfWork.Repository<SvccPresentacion>().UpdateAsync(presentacion);                
        }

        return presentacion.ConstanciaArchivo;
    }

    private void GenerateConstancia(SvccPresentacion record)
    {
        if (string.IsNullOrEmpty(record.ConstanciaGUID))
        {
            record.ConstanciaGUID = Guid.NewGuid().ToString();
        }

        string html = GenerateConstanciaHTML(record);

        record.ConstanciaArchivo = _pdfService
            .GlobalSettings(ApplyGlobalSettings)
            .CreatePdf(html);
    }

    private string GenerateConstanciaHTML(SvccPresentacion record)
    {
        string modelo = LoadTemplate();

        return Regex.Replace(modelo, "{{(.*?)}}", (m) =>
        {
            return m.Groups[1].Value switch
            {
                "Hoy" => DateTime.Now.ToString("dd/MM/yyyy") ?? "__/__/____",
                "ARTLogoSRC" => _configuration["Parametros:ARTLogoSRC"],
                "ARTDireccionCalleNombre" => _configuration["Parametros:ARTDireccionCalleNombre"] ?? "San Martin",
                "ARTDireccionCalleAltura" => _configuration["Parametros:ARTDireccionCalleAltura"] ?? "588",
                "ARTDireccionLocalidad" => _configuration["Parametros:ARTDireccionLocalidad"] ?? "C.A.B.A.",
                "ARTDireccionProvincia" => _configuration["Parametros:ARTDireccionProvincia"] ?? "Buenos Aires",
                "ARTAtencionClientesTelefono" => _configuration["Parametros:ARTAtencionClientesTelefono"] ?? "0800-333-2786",
                "ARTAtencionClientesCorreo" => _configuration["Parametros:ARTAtencionClientesCorreo"] ?? "atencion.clientes@artmutualrural.org.ar",
                "SRTPaginaSRC" => _configuration["Parametros:SRTPaginaSRC"],
                "SRTTelefonoSRC" => _configuration["Parametros:SRTTelefonoSRC"],
                "SRTLogoSRC" => _configuration["Parametros:SRTLogoSRC"],
                "IdProgramaMuestra" => record.IdProgramaMuestra?.ToString("D", CultureInfo.CreateSpecificCulture("es-AR")) ?? "__",
                "PresentacionFecha" => record.PresentacionFecha?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "__/__/____",
                "ConstanciaGUID" => record.ConstanciaGUID ?? "",
                _ => "",
            };
        });
    }

    private string LoadTemplate()
    {
        try
        {
            string modeloPath = _configuration["Parametros:ModeloConstanciaSVCC"];
            if (!Path.IsPathRooted(modeloPath))
            {
                string wwwrootPath = FindWwwrootPath();
                modeloPath = Path.Combine(wwwrootPath, modeloPath);
            }

            if (File.Exists(modeloPath))
            {
                return File.ReadAllText(modeloPath, Encoding.UTF8);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading template: {ex.Message}");
        }

        return GetDefaultTemplate();
    }



    private void ApplyGlobalSettings(GlobalSettings settings)
    {
        settings.PaperSize = PaperKind.A4;
        settings.Orientation = Orientation.Portrait;
        settings.Margins = new(5, 5, 5, 5) { Unit = WkHtmlToPdfDotNet.Unit.Millimeters };
    }

    private string FindWwwrootPath()
    {
        List<string> possiblePaths = new()
        {
            Path.Combine(AppContext.BaseDirectory, "wwwroot"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "api", "wwwroot"),
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"),
            Path.Combine(Environment.CurrentDirectory, "wwwroot"),
        };

        return possiblePaths.FirstOrDefault(p => Directory.Exists(p)) ?? possiblePaths[0];
    }

    private string GetDefaultTemplate()
    {
        return @"<html>
            <head>
                <meta charset=""UTF-8"">
                <style>
                    html { font-size: 12px; }
                    body { margin: 0; }
                    .flex { display: -webkit-box; }
                    .column { -webkit-box-orient: vertical; }
                    .row { -webkit-box-orient: horizontal; }
                    .end { -webkit-box-pack: end; }
                    .center { -webkit-box-pack: center; }
                    .between { -webkit-box-pack: justify; }
                    .grow { -webkit-box-flex: 1; }
                    .content { height: 100%; font-family: ""Inter"", ""Outfit"", sans-serif; font-size: 1.5rem; }
                    .title { text-align: center; color: #b66400; font-size: 2rem; font-weight: 700; margin: 3rem 0; }
                    .pie-srt { margin: .25cm .85cm; min-height: 1.5cm; }
                    .note { font-size: 0.95rem; color: gray; }
                </style>
            </head>
            <body>
                <div class=""flex column content"">
                    <div class=""flex column"">
                        <div class=""flex row between"">
                            <img src=""{{ARTLogoSRC}}"" width=""160"" height=""75""/>
                            <div class=""flex column"">
                                <div class=""flex row end"">{{ARTDireccionCalleNombre}} {{ARTDireccionCalleAltura}}</div>
                                <div class=""flex row end"">{{ARTDireccionLocalidad}} – {{ARTDireccionProvincia}}</div>
                                <div class=""flex row end"">Tel: {{ARTAtencionClientesTelefono}}</div>
                                <div class=""flex row end"">{{ARTAtencionClientesCorreo}}</div>
                            </div>
                        </div>
                        <div class=""flex row center"">
                            <div class=""title"">SISTEMA DE VIGILANCIA Y CONTROL DE SUSTANCIAS Y AGENTES CANCERÍGENOS</div>
                        </div>
                    </div>
                    <div class=""flex row grow"">
                        <div class=""column"">
                            <p>Ref.: SVCC – Muestra N° {{IdProgramaMuestra}}</p>
                            <p>Presentación enviada el {{PresentacionFecha}}</p>
                            <p>Se deja constancia que la Declaración Jurada (DDJJ) fue cargada y enviada, quedando registrada con la fecha y hora indicada.</p>
                            <p>Esta constancia confirma la acción realizada por el empleador y constituye prueba de la presentación efectuada.</p>
                        </div>
                    </div>
                    <div class=""flex column end"">
                        <div class=""flex row end"">
                            <div class=""note"">Codigo de generación: {{ConstanciaGUID}}</div>
                        </div>
                        <div class=""flex row between pie-srt"">
                            <div class=""flex column center""><img src=""{{SRTPaginaSRC}}"" width=""221"" height=""16""/></div>
                            <div class=""flex column center""><img src=""{{SRTTelefonoSRC}}"" width=""126"" height=""12""/></div>
                            <div class=""flex column center""><img src=""{{SRTLogoSRC}}"" width=""162"" height=""38""/></div>
                        </div>
                    </div>
                </div>
            </body>
        </html>";
    }
}
