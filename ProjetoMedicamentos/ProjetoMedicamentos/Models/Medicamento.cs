namespace ProjetoMedicamentos.Models
{
    public class Medicamento
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Laboratorio { get; set; }
        public Queue<Lote> Lotes { get; set; }

        public Medicamento()
        {
            Id = 0;
            Nome = string.Empty;
            Laboratorio = string.Empty;
            Lotes = new Queue<Lote>();
        }

        public Medicamento(int id, string nome, string laboratorio)
        {
            Id = id;
            Nome = nome;
            Laboratorio = laboratorio;
            Lotes = new Queue<Lote>();
        }

        public int QtdeDisponivel()
        {
            return Lotes.Sum(lote => lote.Qtde);
        }

        public void Comprar(Lote lote)
        {
            Lotes.Enqueue(lote);
        }

        public bool Vender(int qtde)
        {
            if (qtde <= 0 || QtdeDisponivel() < qtde)
            {
                return false;
            }

            int restante = qtde;

            while (restante > 0 && Lotes.Count > 0)
            {
                Lote loteAtual = Lotes.Peek();

                if (loteAtual.Qtde <= restante)
                {
                    restante -= loteAtual.Qtde;
                    loteAtual.Qtde = 0;
                    Lotes.Dequeue();
                }
                else
                {
                    loteAtual.Qtde -= restante;
                    restante = 0;
                }
            }

            return true;
        }

        public override string ToString()
        {
            return $"{Id}-{Nome}-{Laboratorio}-{QtdeDisponivel()}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Medicamento outro)
            {
                return Id == outro.Id;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
