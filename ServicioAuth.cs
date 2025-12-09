using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace VentasBlender.Servicios
{
    public class Usuario
    {
        public string Email { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public static class ServicioAuth
    {
        static readonly string dataFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                                       "VentasBlender", "usuarios.json");

        static List<Usuario>? usuarios = null;

        static void EnsureLoaded()
        {
            var dir = Path.GetDirectoryName(dataFile);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            if (usuarios != null) return;
            if (!File.Exists(dataFile)) { usuarios = new List<Usuario>(); return; }
            var txt = File.ReadAllText(dataFile);
            usuarios = JsonSerializer.Deserialize<List<Usuario>>(txt) ?? new List<Usuario>();
        }

        public static bool Registrar(string nombre, string email, string password)
        {
            EnsureLoaded();
            if (usuarios!.Exists(u=>u.Email==email)) return false;
            usuarios.Add(new Usuario{Nombre=nombre, Email=email, Password=password});
            File.WriteAllText(dataFile, JsonSerializer.Serialize(usuarios));
            return true;
        }

        public static bool Login(string email, string password)
        {
            EnsureLoaded();
            return usuarios!.Exists(u=>u.Email==email && u.Password==password);
        }
    }
}
