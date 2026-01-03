using DIRECCIONAMIENTO.DTOs;
using DIRECCIONAMIENTO.Models.Entities;
using DIRECCIONAMIENTO.Repositories;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System.Text.Json;

namespace DIRECCIONAMIENTO.Service
{
    public class DireccionamientoService(Repository<Ejercicios> repos)
    {
        Repository<Ejercicios> repos = repos;

        public (EjercicioDTO ejercicio, string resultado) ObtenerEjercicio()
        {
            var ej = repos.GetAll().AsQueryable().OrderBy(x => EF.Functions.Random()).First();

            var ejercicio = new EjercicioDTO
            {
                Id = ej.Id,
                IpBase = ej.Ip,
                Cidr = ej.Cidr,
                Subredes = ej.Subredes,
            };

            return (ejercicio, ej.Resultado);
        }

        public bool ValidarRespuesta(string respuestaUsuario, string resultadoCorrecto)
        {
            var usuario = JsonSerializer.Deserialize<object>(respuestaUsuario);
            var correcto = JsonSerializer.Deserialize<object>(resultadoCorrecto);

            return JsonSerializer.Serialize(usuario) == JsonSerializer.Serialize(correcto);
        }
    }
}
