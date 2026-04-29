using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite.Clases;

namespace SQLite.Repositories
{

    public class ClienteRepository
    {
        SQLiteConnection connection;

        public string StatusMessage { get; set; }

        public ClienteRepository()
        {
            connection = new SQLiteConnection(Constants.DatabasePath, Constants.Flags);
            connection.CreateTable<Cliente>();
            DisplayDatabasePath();
            //ExportDatabaseForSQLiteBrowser();
        }

        public void InsertarOrActualizar(Cliente cliente)
        {
            int result = 0;
            try
            {
                if (cliente.Id != 0)
                {
                    result = connection.Update(cliente);
                    if (result > 0)
                    {
                        StatusMessage = string.Format("{0} registro(s) actualizado(s)", result);
                    }
                    return;
                }
                else
                {
                    result = connection.Insert(cliente);
                    if (result > 0)
                    {
                        StatusMessage = string.Format("{0} registro(s) agregado(s)", result);
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Error: {0}", ex.Message);
            }

        }

        public List<Cliente> ObtenerTodos()
        {

            try
            {

                return connection.Table<Cliente>().ToList();

            }
            catch (Exception ex)
            {

                StatusMessage = string.Format("Error: {0}", ex.Message);
            }

            return null;
        }

        public Cliente ObtenerPorId(int id)
        {
            try
            {

                return connection.Table<Cliente>().FirstOrDefault(c => c.Id == id);

            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Error: {0}", ex.Message);
            }
            return null;
        }

        public void Actualizar(Cliente cliente)
        {
            int result = 0;
            try
            {
                result = connection.Update(cliente);
                if (result > 0)
                {
                    StatusMessage = string.Format("{0} registros(s) actualizado(s)", result);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Error: {0}", ex.Message);
            }

        }

        public void Eliminar(int Id)
        {
            var result = 0;
            try
            {
                var cliente = ObtenerPorId(Id);
                if (cliente != null)
                {
                    result = connection.Delete(cliente);
                    if (result > 0)
                        StatusMessage = string.Format("{0} registros(s) eliminado(s)", result);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = string.Format("Error: {0}", ex.Message);
            }

        }

#if DEBUG
        private void DisplayDatabasePath()
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, Constants.DbFile);

            // Aparece en la ventana Output de Visual Studio
            System.Diagnostics.Debug.WriteLine("");
            System.Diagnostics.Debug.WriteLine("=== SQLiteDemo DEBUG INFO ===");
            System.Diagnostics.Debug.WriteLine($"Database: {Constants.DbFile}");
            System.Diagnostics.Debug.WriteLine($"Full Path: {path}");
            System.Diagnostics.Debug.WriteLine($"Directory: {FileSystem.AppDataDirectory}");
            System.Diagnostics.Debug.WriteLine("==============================");
            System.Diagnostics.Debug.WriteLine("");

            // Para copiar fácilmente la ruta
            Clipboard.SetTextAsync(path);
        }
#endif

    }
}