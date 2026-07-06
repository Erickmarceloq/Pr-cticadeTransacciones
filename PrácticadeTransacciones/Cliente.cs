using System;
using System.Collections.Generic;
using System.Text;

namespace PrácticadeTransacciones
{
    // Cambiamos 'internal' a 'public' para que el Contexto pueda ver la clase
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Saldo { get; set; }
    }
}