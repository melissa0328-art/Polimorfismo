using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Menu");
            Console.WriteLine("1. Exportar como TXT");
            Console.WriteLine("2. Exportar como Excel");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();
            Exportar exportador;
            switch (opcion)
            {
                case "1":
                    exportador = new Exportar("DocumentoTXT", "Contenido del archivo TXT");
                    break;
                case "2":
                    exportador = new ExportarExcel("DocumentoExcel", "Contenido del archivo Excel");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    return;
            }
            exportador.ExportarArchivo();
            Console.ReadLine();
        }
    }
}


            