using System;
using System.ComponentModel.DataAnnotations;

namespace ParqueaderoApp.Models
{
    public enum TipoVehiculo
    {
        Carro = 2000,
        Moto = 1500
    }

    public class Vehiculo
    {
        [Key]
        [Required]
        public string Placa { get; set; }

        [Required]
        public TipoVehiculo Tipo { get; set; }

        
    }
}

