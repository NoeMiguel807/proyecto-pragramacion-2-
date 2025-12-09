using System;
using System.IO;

namespace VentasBlender.Servicios
{
    public static class ServicioSuscripciones
    {
        static readonly string dataFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                                       "VentasBlender", "suscripciones.txt");

        public static void Suscribir(string email)
        {
            var dir = Path.GetDirectoryName(dataFile);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.AppendAllText(dataFile, email + Environment.NewLine);
        }
    }
}
