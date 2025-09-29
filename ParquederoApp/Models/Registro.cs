using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParqueaderoApp.Models
{
    public class Registro
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Vehiculo")]
        public string Placa { get; set; }

        public Vehiculo Vehiculo { get; set; }

        [Required]
        public DateTime HoraEntrada { get; set; } = DateTime.Now;

        public DateTime? HoraSalida { get; set; }

        [Required]
        public int Tarifa { get; set; }

        public int? TotalPagar { get; set; }
    }
}

