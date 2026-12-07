using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TiendaApp.Models;
// SRP: esta clase representa exclusivamente los datos y validaciones del producto.
public class Producto {
 public int Id {get;set;}
 [Required(ErrorMessage="El nombre es obligatorio"), StringLength(100)] public string Nombre {get;set;} = string.Empty;
 [Range(0.01,10000,ErrorMessage="El precio debe estar entre 0.01 y 10000"), Column(TypeName="numeric(12,2)")] public decimal Precio {get;set;}
 [Range(0,int.MaxValue,ErrorMessage="El stock no puede ser negativo")] public int Stock {get;set;}
 [DataType(DataType.Date), Column(TypeName="date"), Display(Name="Fecha de vencimiento")] public DateTime FechaVencimiento {get;set;} = DateTime.Today;
}
