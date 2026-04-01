using System.ComponentModel.DataAnnotations;

namespace Consultorio.Mvc.Models
{
    public class ConsultorioView
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O Cep é obrigatório.")]
        public string CEP { get; set; }

        [Required(ErrorMessage = "O Locgradouro é obrigatório.")]
        public string Logradouro { get; set; }

        [Required(ErrorMessage = "O Bairro é obrigatório.")]
        public string Bairro { get; set; }

        [Required(ErrorMessage = "A localidade é obrigatória.")]
        public string Localidade { get; set; }

        [Required(ErrorMessage = "A UF é obrigatória.")]
        public string UF { get; set; }

        [Required(ErrorMessage = "O Numero é obrigatório.")]
        public string Numero { get; set; }
    }
}