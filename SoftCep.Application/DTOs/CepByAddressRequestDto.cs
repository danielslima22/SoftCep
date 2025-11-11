namespace SoftCep.Application.DTOs
{
    public class CepByAddressRequestDto
    {
        public string? Uf { get; set; }      // ex: "CE"
        public string? City { get; set; }    // ex: "Fortaleza"
        public string? Street { get; set; }  // ex: "Rua Francisco Calaça"
    }
}
