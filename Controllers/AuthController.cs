using EparkAPI.Data;
using EparkAPI.DTOs;
using EparkAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EparkAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Inyectamos la base de datos en el controlador
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            // 1. Validar que el correo o el teléfono no existan ya
            bool userExists = await _context.Users.AnyAsync(u =>
                u.Email == request.Email || u.PhoneNumber == request.PhoneNumber);

            if (userExists)
            {
                return BadRequest(new { message = "El correo electrónico o número de teléfono ya están registrados." });
            }

            // 2. Mapear los datos del DTO (lo que manda Flutter) al Modelo (la tabla de MySQL)
            var newUser = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Role = "driver",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // 3. Guardar en la base de datos
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario registrado con éxito." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            if (request == null || string.IsNullOrEmpty(request.Identifier))
            {
                return BadRequest(new { message = "El identificador es requerido." });
            }

            // 1. Buscar al usuario por correo O por número de teléfono
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email == request.Identifier || u.PhoneNumber == request.Identifier);

            // Si no existe, rechazamos la petición por seguridad
            if (user == null)
            {
                return NotFound(new { message = "El usuario no está registrado." });
            }

            // 2. Generar un código aleatorio de 4 dígitos (OTP)
            var random = new Random();
            string generatedOtp = random.Next(1000, 9999).ToString();

            // 3. Guardar el código y su expiración (ej. 5 minutos a partir de ya)
            user.CurrentOtpCode = generatedOtp;
            user.OtpExpiration = DateTime.UtcNow.AddMinutes(5);

            // 4. Impactar los cambios en MySQL
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // 5. Responder éxito (En producción aquí se dispararía el SMS/Correo)
            // Dejamos el OTP en la respuesta de manera temporal para que lo veas en la consola si quieres
            return Ok(new
            {
                message = "Código enviado con éxito de manera local.",
                debug_otp = generatedOtp // <--- Esto es solo para ayudarnos a desarrollar rápido
            });
        }

        [HttpPost("verify")]
        public async Task<IActionResult> Verify([FromBody] VerifyOtpDto request)
        {
            // 1. Buscar al usuario
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email == request.Identifier || u.PhoneNumber == request.Identifier);

            if (user == null)
            {
                return NotFound(new { message = "Usuario no encontrado." });
            }

            // 2. Verificar que el código sea correcto
            if (user.CurrentOtpCode != request.Code)
            {
                return BadRequest(new { message = "El PIN ingresado es incorrecto." });
            }

            // 3. Verificar que el código no esté vencido
            if (user.OtpExpiration < DateTime.UtcNow)
            {
                return BadRequest(new { message = "El PIN ha expirado. Por favor solicitá uno nuevo." });
            }

            // 4. Si todo es exitoso, limpiamos el código por seguridad (un solo uso)
            user.CurrentOtpCode = null;
            user.OtpExpiration = null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // En el futuro, aquí generaremos el Token JWT, por ahora mandamos éxito.
            return Ok(new { message = "Autenticación exitosa. ¡Bienvenido!" });
        }
    }
}