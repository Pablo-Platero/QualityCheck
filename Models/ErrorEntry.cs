namespace QualityCheck.API.Models
{
    //Tabla errores con sus respectivos atributos
    public class ErrorEntry
    {
        public int Id { get; set; }
        public int RecordId { get; set; }
        public Record Record { get; set; }
        //Nombre del campo del registro donde se detecto el error.
        public string Field { get; set; } = "";
        // Explicacion del error encontrado en el campo.
        public string Message { get; set; } = "";
    }
}
