using System;
using System.Threading.Tasks;

namespace PrácticadeTransacciones
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("--- Sistema de Gestión de Clientes ---");

            // 1. Asegurar que la base de datos exista
            using (var context = new AppDbContext())
            {
                await context.Database.EnsureCreatedAsync();
            }

            // 2. Probar las funciones
            await TransferirSaldo(1, 2, 50.00m);
            await EliminarCliente(3);

            Console.WriteLine("Operaciones finalizadas. Presiona cualquier tecla para salir.");
            Console.ReadKey();
        }

        static async Task TransferirSaldo(int idOrigen, int idDestino, decimal monto)
        {
            using var context = new AppDbContext();
            // Inicia la transacción
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var origen = await context.Clientes.FindAsync(idOrigen);
                var destino = await context.Clientes.FindAsync(idDestino);

                if (origen == null || destino == null) throw new Exception("Cliente no encontrado.");
                if (origen.Saldo < monto) throw new Exception("Saldo insuficiente.");

                origen.Saldo -= monto;
                destino.Saldo += monto;

                await context.SaveChangesAsync();
                // Si todo sale bien, guardamos los cambios
                await transaction.CommitAsync();
                Console.WriteLine("Transferencia realizada con éxito.");
            }
            catch (Exception ex)
            {
                // Si algo falla, revertimos todo a su estado original
                await transaction.RollbackAsync();
                Console.WriteLine($"Error en transferencia: {ex.Message}");
            }
        }

        static async Task EliminarCliente(int idCliente)
        {
            using var context = new AppDbContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var cliente = await context.Clientes.FindAsync(idCliente);

                if (cliente == null) throw new Exception("Cliente no existe.");
                if (cliente.Saldo != 0) throw new Exception("No se puede eliminar: el saldo debe ser 0.");

                context.Clientes.Remove(cliente);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
                Console.WriteLine("Cliente eliminado correctamente.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Error al eliminar: {ex.Message}");
            }
        }
    }
}