using System;
using System.IO;

namespace Polimorfismo
{
    internal class Exportar
    {
        public Exportar(string nombreArchivo, string contenido)
        {
            NombreArchivo = nombreArchivo;
            Contenido = contenido;
        }

        public string NombreArchivo { get; }
        public string Contenido { get; }

        public virtual void ExportarArchivo()
        {
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{NombreArchivo}.txt");
            File.WriteAllText(ruta, Contenido);
            Console.WriteLine($"Archivo exportado como TXT en: {ruta}");
        }
    }
}
