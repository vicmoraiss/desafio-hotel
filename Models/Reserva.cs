namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            //Verificar se a capacidade é maior ou igual ao número de hóspedes sendo recebido

            if (Suite.Capacidade >= hospedes.Count)
            {
                Hospedes = hospedes;
            }
            else
            {
                // Retornar uma exception caso a capacidade seja menor que o número de hóspedes recebido
                throw new Exception("Capacidade da suíte insuficiente");
            }
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return Hospedes.Count;
        }

        public decimal CalcularValorDiaria()
        {
            // Retorna o valor da diária

            decimal valorTotal = DiasReservados * Suite.ValorDiaria;
            decimal valor = 0;
            valor = valorTotal;

            // Regra: Caso os dias reservados forem maior ou igual a 10, conceder um desconto de 10%
            if (DiasReservados >= 10)
            {
                valorTotal = DiasReservados * Suite.ValorDiaria * 0.9m;
                Console.WriteLine($"O valor das diárias ficará em R$ {valorTotal} com 10% de desconto");
            }
            else
            {
                valorTotal = DiasReservados * Suite.ValorDiaria;
                Console.WriteLine($"O valor das diárias ficará em R$ {valorTotal}");
            }

            return valorTotal;
        }
    }
}