using Microsoft.EntityFrameworkCore;
using QualityCheck.API.Models;

namespace QualityCheck.API.Data
{
     
        //gestiona el acceso a la base de datos

    //Defino las entidades del sistema 
    public class AppDbContext : DbContext
    {
        //Constructor que recibe las opciones de configuracion
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        //Tabla la tabla que almacena la informacion de los archivos
        public DbSet<Upload> Uploads { get; set; }
        //Tabla que obtiene registros validos procesados
        public DbSet<Record> Records { get; set; }
        
        //Tabla que guarde errores detectados(CSV)
        public DbSet<ErrorEntry> Errors { get; set; }
    }
}
