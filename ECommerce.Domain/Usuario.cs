using System.ComponentModel.DataAnnotations;

using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Domain
{
    public class Usuario
    {
        public Guid IdUsuario { get; private  set; }
        public string Nombres { get; private set; }
        public string Apellidos { get; private set; }
        public string Correo {get; private set; }
        public byte[] HashPassword { get; private set; }

        public string Salt { get ; private set; }

        public Usuario(string nombre, string apellidos, string correo, string password)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentNullException("El nombre no puede estar vacio");
            }
            if (string.IsNullOrWhiteSpace(apellidos))
            {
                throw new ArgumentException("Los apellidos no pueden estar vacios");
            }
            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El correo es obligatorio");
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Tener una contraseña es obligatorio.");
            }
            ValidateCorreo(correo);
            ValidatePassword(password);

            IdUsuario = Guid.NewGuid();
            Nombres = nombre;
            Apellidos = apellidos;
            Correo = correo;
            Salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            HashPassword = HashPasssword(password, Salt);
        }

        // Generacion de la contrseña hasheada
        private byte[] HashPasssword (string password, string Salt)
        {

            string saltedPassword = password + Salt;          // combinamos el password con el salt

            byte[] bytes = Encoding.UTF8.GetBytes(saltedPassword); // convertimos en bytes la variable
            byte[] hash = SHA256.HashData(bytes);                   // luego lo convertimos en criptografia usanod el SHA256

            return hash;
        }
        private void ValidateCorreo(string correo)
        {
            if (!new EmailAddressAttribute().IsValid(correo) )
            {
                throw new ArgumentException("El correo no es valido");
            }
        }

        private void ValidatePassword(string password)
        {
            if (password.Length < 8)
            {
                throw new ArgumentException("La contrseña debe contener como minimo 8 caracteres");


            }
        }

    }
}
