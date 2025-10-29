using System;
using System.Collections.Generic;

namespace QualityCheck.API.Models
{
    //Tabla Record con sus respectivos atributos
    public class Record
    {
        public int Id { get; set; }
        // Codigo o nombre del lote al que pertenece este registro
        public string? Lote { get; set; }
        public DateTime? Fecha { get; set; }
        public int Cantidad { get; set; }
        //Numero de unidades defectuosas encontradas
        public int Defectos { get; set; }
        public bool Valid { get; set; }
        //Identificador del archivo CSV 
        public int UploadId { get; set; }
        public Upload Upload { get; set; }
        //Errores asociados al registro durante la validacion
        public ICollection<ErrorEntry> Errors { get; set; } = new List<ErrorEntry>();
    }
}
