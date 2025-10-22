using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
        internal class ExportarExcel : Exportar
        {
            public ExportarExcel(string nombreArchivo, string contenido) 
                : base(nombreArchivo, contenido)
            {
            }

            public override void ExportarArchivo()
            {
                string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{NombreArchivo}.xlsx");
                File.WriteAllText(ruta, Contenido);
                Console.WriteLine($"Archivo Excel exportado en: {ruta}");
            }
        }
}
