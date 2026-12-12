using System;
using System.Collections.Generic;

namespace Proyecto_Final
{
    public class Movimiento
    {
        private DateTime fecha;
        public DateTime Fecha
        {
            get { return fecha; }
            set { fecha = value; }
        }

        private string categoria;
        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        private double monto;
        public double Monto
        {
            get { return monto; }
            set { monto = value; }
        }

        private string descripcion;
        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        private string tipo;
        public string Tipo
        {
            get { return tipo; }
            set { tipo = value; }
        }

    }

    public static class Registro
    {
        private static List<Movimiento> movimientos = new List<Movimiento>();

        public static void Agregar(Movimiento movimiento)
        {
            movimientos.Add(movimiento);
        }

        public static List<Movimiento> ObtenerMovimientos()
        {
            return movimientos;
        }
    }
}
