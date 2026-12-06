using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_Fernandez_Joaquin.Models;

public class Vehiculo
{
    public int Id { get; set; }
    [Required(ErrorMessage = "La placa es obligatoria.")]
    public string Placa { get; set; }
    [Required(ErrorMessage = "La marca es obligatoria.")]
    public string Marca { get; set; }
    [Required(ErrorMessage = "El modelo es obligatorio.")]
    public string Modelo { get; set; }
    [Range(1900, 2026, ErrorMessage = "Ingrese un año válido entre 1900 y 2026.")]
    public int Anio { get; set; }
    [Range(typeof(decimal), "0.01", "99999999.99",
        ErrorMessage = "El precio debe ser mayor a cero.")]
    public decimal Precio { get; set; }
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; }
}

