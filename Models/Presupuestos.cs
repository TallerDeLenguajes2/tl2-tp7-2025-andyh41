
namespace Models;

public class Presupuestos
{
    public static float IVA = 0.21f;

    // private static int autoincremento = 1;
    private int idPresupuesto;
    
    private string nombreDestinatario;

    private List<PresupuestoDetalle> detalle= new List<PresupuestoDetalle>();

    DateTime fechaCreacion;


    public int IdPresupuesto { get => idPresupuesto; set => idPresupuesto = value; }
    public string NombreDestinatario { get => nombreDestinatario; set => nombreDestinatario = value; }
    public List<PresupuestoDetalle> Detalle { get => detalle; set => detalle = value; }
    public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }

    public Presupuestos(int id, string nombreDestinatario, DateTime fech)
    {
        IdPresupuesto = id;
        this.NombreDestinatario = nombreDestinatario;
        FechaCreacion = fech;
    }
    public Presupuestos(){
        IdPresupuesto = 0;
        NombreDestinatario = string.Empty;
        FechaCreacion = DateTime.Today;
    }

    public int MontoPresupuesto() {
        return this.Detalle.Sum(d=> d.Producto.Precio * d.Cantidad);
    }

    public double MontoPresupuestoConIva() {
        return  this.MontoPresupuesto()* (1 + IVA);
    }

    public int CantidadProductos() {
        return this.Detalle.Sum(d=> d.Cantidad);
    }
    
}