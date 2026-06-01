namespace GestaoFunc.Models
{
    public class Funcionario
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public decimal Salario { get; set; }
        public bool Ativo { get; set; }

        public string NivelSalarial()
        {
            if (Salario < 3000)
            {
                return "Júnior";
            } else if (Salario <= 6000)
            {
                return "Pleno";
            } else
            {
                return "Sênior";
            }
        }
    }
}
