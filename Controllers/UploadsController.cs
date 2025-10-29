using Microsoft.AspNetCore.Mvc;
using QualityCheck.API.Services;

namespace QualityCheck.API.Controllers
{
    // Controlador encargado de manejar la carga y consulta de archivos CSV 
    // utilizados en el modulo de verificacion de calidad (QualityCheck).
    [ApiController]
    [Route("api/[controller]")]
    public class UploadsController : ControllerBase
    {
        private readonly QualityService _svc;
          //Inyecto la dependencia del servicio encargado de manejar 
            // la lógica de negocio relacionada con los archivos CSV.
        public UploadsController(QualityService svc)
        {  
            _svc = svc;
        }
           // Endpoint para subir un archivo CSV al servidor.
        [HttpPost]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> UploadCsv([FromForm] IFormFile file)
        {
            // Valido que reciba un archivo
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No se envió ningún archivo." });
            //Proceso el archivo y obtengo el id de carga junto con el resumen 
            var (uploadId, resumen) = await _svc.ProcessCsvAsync(file);
            // Devuelvo el resultado en formato JSON
            return Ok(new { uploadId, resumen, success = true });
        }

        [HttpGet("{id}/report")]
        public async Task<IActionResult> GetReport(int id)
        {
            //Recupero el reporte correspondiente al ID solicitado
            var report = await _svc.GetReportAsync(id);
            return Ok(report);
        }
    }
}
