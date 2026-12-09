using ProjetoMedicamentos.Models;

namespace ProjetoMedicamentos.Services
{
    public class Medicamentos
    {
        public List<Medicamento> ListaMedicamentos { get; set; }

        public Medicamentos()
        {
            ListaMedicamentos = new List<Medicamento>();
        }

        public void Adicionar(Medicamento medicamento)
        {
            ListaMedicamentos.Add(medicamento);
        }

        public bool Deletar(Medicamento medicamento)
        {
            Medicamento encontrado = Pesquisar(medicamento);
            if (encontrado.Id == 0)
            {
                return false;
            }

            if (encontrado.QtdeDisponivel() != 0)
            {
                return false;
            }

            return ListaMedicamentos.Remove(encontrado);
        }

        public Medicamento Pesquisar(Medicamento medicamento)
        {
            Medicamento? encontrado = ListaMedicamentos.FirstOrDefault(m => m.Equals(medicamento));
            return encontrado ?? new Medicamento();
        }
    }
}
