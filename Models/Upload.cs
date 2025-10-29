using System;
using System.Collections.Generic;

namespace QualityCheck.API.Models
{ 
    //Tabla Upload con sus respectivos atributos
    public class Upload
    {
        public int Id { get; set; }
        //Nombre original del archivo CSV
        public string FileName { get; set; } = "";
        //Fecha y hora en que el archivo fue cargado
        public DateTime UploadedAt { get; set; }
        //registros procesados pertenecientes a este archivo
        public ICollection<Record> Records { get; set; } = new List<Record>();
    }
}

