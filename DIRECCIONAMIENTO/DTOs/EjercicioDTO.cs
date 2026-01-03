namespace DIRECCIONAMIENTO.DTOs
{
    public class EjercicioDTO
    {
        public int Id { get; set; }
        public string IpBase { get; set; } = null!;
        public int Cidr { get; set; }
        public int Subredes { get; set; }
    }
}
