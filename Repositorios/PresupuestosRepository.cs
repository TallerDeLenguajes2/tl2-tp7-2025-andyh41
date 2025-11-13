using Microsoft.Data.Sqlite;
using Models;

namespace Repositorios;

public class PresupuestosRepository
{
    string connectionString = "Data Source=Tienda.db;";

    public void Crear(Presupuestos presupuesto)
    {

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@Nombre, @Fecha)";

        using var command = new SqliteCommand(sqlQuery, connection);

        command.Parameters.AddWithValue("@Nombre", presupuesto.NombreDestinatario);
        command.Parameters.AddWithValue("@Fecha", presupuesto.FechaCreacion);

        command.ExecuteNonQuery();

    }

    public void AgregarDetalle(int idPres, int idPro, int cantidad)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"INSERT INTO PresupuestosDetalle  VALUES (@idPres, @idPro, @cantidad)";

        using var command = new SqliteCommand(sqlQuery, connection);

        command.Parameters.AddWithValue("@idPres", idPres);
        command.Parameters.AddWithValue("@idPro", idPro);
        command.Parameters.AddWithValue("@cantidad", cantidad);

        command.ExecuteNonQuery();
    }

    public List<Presupuestos> Listar()
    {
        var presupuestos = new List<Presupuestos>();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"SELECT * from Presupuestos";

        using var command = new SqliteCommand(sqlQuery, connection);

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var presupues = new Presupuestos
                (
                    reader.GetInt32(0), //  Primer columna: Id
                    reader.GetString(1), // Segunda columna: Descripcion
                    reader.GetDateTime(2) // Tercera columna: Precio
                );

                presupuestos.Add(presupues);
            }
        }

        return presupuestos;
    }
    
    public Presupuestos Detallar(int id)
    {
        Presupuestos presupuesto = null;

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"SELECT * from Presupuestos WHERE IdPresupuesto=@id";

        using var command = new SqliteCommand(sqlQuery, connection);

        command.Parameters.AddWithValue("@id", id);

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                presupuesto.IdPresupuesto = reader.GetInt32(0);
                presupuesto.NombreDestinatario = reader.GetString(1);
                presupuesto.FechaCreacion = reader.GetDateTime(2);

            }
        }

        if (presupuesto != null)
        {
            string sqlQuery2 = @"SELECT * from PresupuestosDetalle  JOIN Productos using(IdProducto) WHERE IdPresupuesto=@id";

            using var command2 = new SqliteCommand(sqlQuery2, connection);

            using (var reader2 = command2.ExecuteReader())
            {
                while (reader2.Read())
                {
                    var objeto = new Productos
                    (
                        reader2.GetInt32(3), // Cuarta columna: Id
                        reader2.GetString(4), // Quinta columna: Descripcion
                        reader2.GetInt32(5) // Sexta columna: Precio
                    );

                    var pdetalle = new PresupuestoDetalle
                    (
                        objeto,
                        reader2.GetInt32(2) // Tercer columna: cantidad de objeto
                    );

                    presupuesto.Detalle.Add(pdetalle);
                }
            }

        }

        return presupuesto;

    }

    public void Eliminar(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"DELETE from PresupuestosDetalle WHERE IdPresupuesto=@id";
        string sqlQuery2 = @"DELETE from Presupuestos WHERE IdPresupuesto=@id";

        using var command = new SqliteCommand(sqlQuery, connection);
        using var command2 = new SqliteCommand(sqlQuery2, connection);

        command.Parameters.AddWithValue("@id", id);
        command2.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
        command2.ExecuteNonQuery();
    }

}