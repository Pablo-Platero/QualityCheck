using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Http;
using QualityCheck.API.Data;
using QualityCheck.API.Models;

namespace QualityCheck.API.Services
{
    public class QualityService
    {
        private readonly AppDbContext _db;

        public QualityService(AppDbContext db)
        {
            _db = db;
        }

        
        // Procesa el CSV, crea el Upload, guarda Records y Errors, y devuelve (uploadId, resumen).
        public async Task<(int uploadId, object resumen)> ProcessCsvAsync(IFormFile file)
        {
            //Crear el Upload primero
            var upload = new Upload
            {
                FileName = file.FileName,
                UploadedAt = DateTime.UtcNow
            };
            _db.Uploads.Add(upload);
            await _db.SaveChangesAsync(); // para obtener upload.Id

            // Configuración de CsvHelper 
            var cfg = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ",",
                IgnoreBlankLines = true,
                TrimOptions = TrimOptions.Trim,
                BadDataFound = null,
                MissingFieldFound = null,
                HeaderValidated = null,
            };

            int total = 0;
            int validCount = 0;

            using (var reader = new StreamReader(file.OpenReadStream()))
            using (var csv = new CsvReader(reader, cfg))
            {
                // Leer encabezado
                csv.Read();
                csv.ReadHeader();

                // Por cada fila, crear Record y si corresponde ErrorEntry
                while (await csv.ReadAsync())
                {
                    total++;

                    // Leer campos por nombre
                    var lote = csv.GetField("Lote");
                    var fechaStr = csv.GetField("Fecha");
                    var cantStr = csv.GetField("Cantidad");
                    var defStr = csv.GetField("Defectos");

                    var record = new Record
                    {
                        Lote = lote,
                        UploadId = upload.Id,
                        Valid = true // asumimos válido hasta encontrar un error
                    };

                    var errorsForThisRecord = new List<ErrorEntry>();

                    // Validar Lote
                    if (string.IsNullOrWhiteSpace(lote))
                    {
                        record.Valid = false;
                        errorsForThisRecord.Add(new ErrorEntry
                        {
                            Field = "Lote",
                            Message = "Lote vacío",
                            Record = record
                        });
                    }

                    // Validar Fecha
                    if (!DateTime.TryParse(fechaStr, out var fechaParsed))
                    {
                        record.Valid = false;
                        errorsForThisRecord.Add(new ErrorEntry
                        {
                            Field = "Fecha",
                            Message = "Fecha inválida",
                            Record = record
                        });
                    }
                    else
                    {
                        // Guardar siempre con Kind Utc (tu tabla es timestamptz)
                        record.Fecha = DateTime.SpecifyKind(fechaParsed, DateTimeKind.Utc);
                    }

                    // Validar Cantidad
                    if (!int.TryParse(cantStr, out var cantidadParsed) || cantidadParsed < 0)
                    {
                        record.Valid = false;
                        errorsForThisRecord.Add(new ErrorEntry
                        {
                            Field = "Cantidad",
                            Message = "Cantidad inválida",
                            Record = record
                        });
                    }
                    else
                    {
                        record.Cantidad = cantidadParsed;
                    }

                    // Validar Defectos
                    if (!int.TryParse(defStr, out var defectosParsed) || defectosParsed < 0)
                    {
                        record.Valid = false;
                        errorsForThisRecord.Add(new ErrorEntry
                        {
                            Field = "Defectos",
                            Message = "Defectos inválidos",
                            Record = record
                        });
                    }
                    else
                    {
                        record.Defectos = defectosParsed;
                    }

                    // Agregar el record
                    _db.Records.Add(record);

                    // Agregar errores (usando la navegación Record = record para que EF ordene inserts)
                    if (errorsForThisRecord.Count > 0)
                        _db.Errors.AddRange(errorsForThisRecord);

                    if (record.Valid) validCount++;
                }
            }

            // Guardar todo (Records y Errors) en una sola 
            await _db.SaveChangesAsync();

            var resumen = new
            {
                total = total,
                valid = validCount,
                invalid = total - validCount,
                fileName = upload.FileName
            };

            return (upload.Id, resumen);
        }

        //endpoints que listan uploads o reportes
        public async Task<object> GetReportAsync(int uploadId)
        {
            // Campos en el reporte
            var data = _db.Records
                .Where(r => r.UploadId == uploadId)
                .Select(r => new
                {
                    r.Id,
                    r.Lote,
                    r.Fecha,
                    r.Cantidad,
                    r.Defectos,
                    r.Valid,
                    Errors = _db.Errors
                        .Where(e => e.RecordId == r.Id)
                        .Select(e => new { e.Field, e.Message })
                        .ToList()
                })
                .ToList();

            return await Task.FromResult<object>(new { records = data });
        }
    }
}
