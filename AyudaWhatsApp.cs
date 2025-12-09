using System;

namespace VentasBlender.Utilidades
{
    public static class AyudaWhatsApp
    {
        const string telefono = "59168592868";
        public static void AbrirChat(string mensaje)
        {
            var texto = Uri.EscapeDataString(mensaje);
            var url = $"https://wa.me/{telefono}?text={texto}";
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
    }
}
