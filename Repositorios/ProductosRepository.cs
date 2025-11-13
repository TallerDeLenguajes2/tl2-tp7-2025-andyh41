using Microsoft.Data.Sqlite;
using Models;

namespace Repositorios;

public class ProductosRepository
{
    string connectionString = "Data Source=Tienda.db;";

    public void Crear(Productos producto)
    {

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"INSERT INTO Productos (Descripcion, Precio) VALUES (@Descripcion, @Precio)";

        using var command = new SqliteCommand(sqlQuery, connection);

        command.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
        command.Parameters.AddWithValue("@Precio", producto.Precio);

        command.ExecuteNonQuery();

    }


    public void Modificar(int id, Productos producto)
    {

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"UPDATE Productos SET Descripcion=@Descripcion, Precio=@Precio where IdProducto=@id";

        using var command = new SqliteCommand(sqlQuery, connection);

        command.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
        command.Parameters.AddWithValue("@Precio", producto.Precio);
        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();

    }



    public List<Productos> Listar()
    {
        var productos = new List<Productos>();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"SELECT * from Productos";

        using var command = new SqliteCommand(sqlQuery, connection);

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                var producto = new Productos
                (
                    reader.GetInt32(0), // Primer columna: Id
                    reader.GetString(1), // Segunda columna: Descripcion
                    reader.GetInt32(2) // Tercera columna: Precio
                );

                productos.Add(producto);
            }
        }

        return productos;
    }


    public Productos Detallar(int id)
    {
        Productos producto = null;

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"SELECT * from Productos WHERE IdProducto=@id";

        using var command = new SqliteCommand(sqlQuery, connection);

        command.Parameters.AddWithValue("@id", id);

        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                producto.IdProducto = reader.GetInt32(0);
                producto.Descripcion = reader.GetString(1);
                producto.Precio = reader.GetInt32(2);

            }
        }

        return producto;

    }

    public void Eliminar(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        string sqlQuery = @"DELETE from Productos WHERE IdProducto=@id";

        using var command = new SqliteCommand(sqlQuery, connection);

        command.Parameters.AddWithValue("@id", id);

        command.ExecuteNonQuery();
    }











}