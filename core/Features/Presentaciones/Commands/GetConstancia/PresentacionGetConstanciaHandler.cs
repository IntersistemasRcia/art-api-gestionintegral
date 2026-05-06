using core.Contracts;
using core.Exceptions;
using core.Models;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text;

namespace core.Features.Presentaciones.Commands.GetConstancia;

public class PresentacionGetConstanciaHandler : IRequestHandler<PresentacionGetConstanciaCommand, byte[]>
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IConfiguration _configuration;

	public PresentacionGetConstanciaHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
	{
		_unitOfWork = unitOfWork;
		_configuration = configuration;
	}

	public async Task<byte[]> Handle(
		PresentacionGetConstanciaCommand request, CancellationToken cancellationToken)
	{
		var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
			.GetFirstOrDefaultAsync(x => x.Interno == request.Id);

		if (presentacion == null)
			throw new NotFoundException("Presentación no encontrada");

		return await GenerateConstanciaPdfAsync(presentacion, cancellationToken);
	}

	private async Task<byte[]> GenerateConstanciaPdfAsync(SvccPresentacion presentacion, CancellationToken cancellationToken)
	{
		// Generar GUID único de constancia
		var constanciaGuid = Guid.NewGuid().ToString();

		// Generar contenido simple sin HTML complejo
		var pdfContent = new StringBuilder();
		pdfContent.AppendLine("SISTEMA DE VIGILANCIA Y CONTROL");
		pdfContent.AppendLine("DE SUSTANCIAS Y AGENTES CANCERÍGENOS");
		pdfContent.AppendLine("");
		pdfContent.AppendLine("CONSTANCIA DE PRESENTACIÓN");
		pdfContent.AppendLine("");
		pdfContent.AppendLine($"Ref.: SVCC - Muestra N° {presentacion.IdProgramaMuestra:D}");
		pdfContent.AppendLine($"Presentación enviada el: {FormatFechaPresentacion(presentacion.PresentacionFecha)}");
		pdfContent.AppendLine("");
		pdfContent.AppendLine("Se deja constancia que la Declaración Jurada (DDJJ) fue");
		pdfContent.AppendLine("cargada y enviada, quedando registrada con la fecha y");
		pdfContent.AppendLine("hora indicada.");
		pdfContent.AppendLine("");
		pdfContent.AppendLine("Esta constancia confirma la acción realizada por el");
		pdfContent.AppendLine("empleador y constituye prueba de la presentación efectuada.");
		pdfContent.AppendLine("");
		pdfContent.AppendLine("---");
		pdfContent.AppendLine($"Código de generación: {constanciaGuid}");
		pdfContent.AppendLine($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");

		// Convertir contenido a PDF
		return await ConvertToPdfAsync(pdfContent.ToString(), cancellationToken);
	}

	private async Task<byte[]> ConvertToPdfAsync(string content, CancellationToken cancellationToken)
	{
		var pdfBytes = GeneratePdfFromText(content);
		return await Task.FromResult(pdfBytes);
	}

	private async Task<byte[]> ConvertHtmlToPdfAsync(string htmlContent, CancellationToken cancellationToken)
	{
		try
		{
			// Generar PDF sin dependencias externas complicadas
			var pdfBytes = GeneratePdfFromText(htmlContent);
			return await Task.FromResult(pdfBytes);
		}
		catch (Exception ex)
		{
			throw new BadRequestException($"Error al generar PDF: {ex.Message}");
		}
	}

	private byte[] GeneratePdfFromText(string content)
	{
		// Generar PDF a partir de texto plano
		using (var ms = new MemoryStream())
		{
			WritePdfHeader(ms);
			int objCount = WritePdfObjects(ms, content.Split(new[] { "\n" }, StringSplitOptions.None).ToList());
			WritePdfFooter(ms, objCount);

			return ms.ToArray();
		}
	}

	private void WritePdfHeader(MemoryStream ms)
	{
		var header = "%PDF-1.4\n";
		ms.Write(Encoding.ASCII.GetBytes(header), 0, header.Length);
	}

	private int WritePdfObjects(MemoryStream ms, List<string> lines)
	{
		var positions = new Dictionary<int, long>();

		// Object 1: Catalog
		positions[1] = ms.Position;
		WriteObject(ms, 1, "<< /Type /Catalog /Pages 2 0 R >>");

		// Object 2: Pages
		positions[2] = ms.Position;
		WriteObject(ms, 2, "<< /Type /Pages /Kids [3 0 R] /Count 1 >>");

		// Object 3: Page
		positions[3] = ms.Position;
		WriteObject(ms, 3, "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>");

		// Object 4: Content stream
		positions[4] = ms.Position;
		var contentStream = GenerateContentStream(lines);
		WriteContentObject(ms, 4, contentStream);

		// Object 5: Font
		positions[5] = ms.Position;
		WriteObject(ms, 5, "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>");

		// Store positions for xref
		WriteXrefTable(ms, positions);

		return positions.Count;
	}

	private void WriteObject(MemoryStream ms, int objNum, string content)
	{
		var objStart = $"{objNum} 0 obj\n";
		var objEnd = "\nendobj\n";

		ms.Write(Encoding.ASCII.GetBytes(objStart), 0, objStart.Length);
		ms.Write(Encoding.ASCII.GetBytes(content), 0, content.Length);
		ms.Write(Encoding.ASCII.GetBytes(objEnd), 0, objEnd.Length);
	}

	private void WriteContentObject(MemoryStream ms, int objNum, byte[] content)
	{
		var objStart = $"{objNum} 0 obj\n<< /Length {content.Length} >>\nstream\n";
		var objEnd = "\nendstream\nendobj\n";

		ms.Write(Encoding.ASCII.GetBytes(objStart), 0, objStart.Length);
		ms.Write(content, 0, content.Length);
		ms.Write(Encoding.ASCII.GetBytes(objEnd), 0, objEnd.Length);
	}

	private byte[] GenerateContentStream(List<string> lines)
	{
		var sb = new StringBuilder();
		sb.AppendLine("BT");
		sb.AppendLine("/F1 12 Tf");
		sb.AppendLine("50 750 Td");

		foreach (var line in lines.Take(50))
		{
			var escaped = EscapePdfString(line);
			sb.AppendLine($"({escaped}) Tj");
			sb.AppendLine("0 -18 Td");
		}

		sb.AppendLine("ET");
		return Encoding.ASCII.GetBytes(sb.ToString());
	}

	private void WriteXrefTable(MemoryStream ms, Dictionary<int, long> positions)
	{
		var xrefPos = ms.Position;

		var xref = "xref\n0 6\n";
		xref += "0000000000 65535 f \n";

		for (int i = 1; i <= 5; i++)
		{
			if (positions.ContainsKey(i))
			{
				xref += $"{positions[i]:D10} 00000 n \n";
			}
		}

		ms.Write(Encoding.ASCII.GetBytes(xref), 0, xref.Length);

		var trailer = $"trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF";
		ms.Write(Encoding.ASCII.GetBytes(trailer), 0, trailer.Length);
	}

	private void WritePdfFooter(MemoryStream ms, int objCount)
	{
		// Footer is written in WriteXrefTable
	}

	private string EscapePdfString(string input)
	{
		if (string.IsNullOrEmpty(input))
			return string.Empty;

		var sb = new StringBuilder();
		foreach (char c in input)
		{
			if (c == '(' || c == ')' || c == '\\')
				sb.Append('\\');

			if (c >= 32 && c <= 126)
				sb.Append(c);
			else
				sb.Append('?');
		}

		return sb.ToString();
	}

	private byte[] GenerateSimplePdf(string htmlContent)
	{
		// Este método no se usa
		return new byte[0];
	}



	private string FormatFechaPresentacion(DateOnly? fecha)
	{
		var cultureInfo = CultureInfo.GetCultureInfo("es-AR");

		if (fecha == null)
		{
			return DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", cultureInfo);
		}

		return fecha.Value.ToString("dd/MM/yyyy", cultureInfo);
	}
}
