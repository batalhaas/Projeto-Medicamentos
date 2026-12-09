using System.Globalization;
using ProjetoMedicamentos.Models;
using ProjetoMedicamentos.Services;

namespace ProjetoMedicamentos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Medicamentos medicamentos = new Medicamentos();
            bool executando = true;

            while (executando)
            {
                ExibirMenu(medicamentos);
                int opcao = LerInteiro("Escolha uma opção: ");
                Console.WriteLine();

                switch (opcao)
                {
                    case 0:
                        executando = false;
                        Console.WriteLine("Finalizando processo...");
                        break;
                    case 1:
                        CadastrarMedicamento(medicamentos);
                        break;
                    case 2:
                        ConsultarMedicamentoSintetico(medicamentos);
                        break;
                    case 3:
                        ConsultarMedicamentoAnalitico(medicamentos);
                        break;
                    case 4:
                        ComprarMedicamento(medicamentos);
                        break;
                    case 5:
                        VenderMedicamento(medicamentos);
                        break;
                    case 6:
                        ListarMedicamentos(medicamentos);
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Informe um número entre 0 e 6.");
                        break;
                }

                if (executando)
                {
                    Console.WriteLine();
                    Console.WriteLine("Pressione ENTER para continuar...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        private static void ExibirMenu(Medicamentos medicamentos)
        {
            Console.WriteLine("=================================================================");
            Console.WriteLine("           SISTEMA DE CONTROLE DE MEDICAMENTOS POR LOTES         ");
            Console.WriteLine("=================================================================");
            Console.WriteLine($"Medicamentos cadastrados: {medicamentos.ListaMedicamentos.Count}");
            Console.WriteLine("-----------------------------------------------------------------");
            Console.WriteLine("0. Finalizar processo");
            Console.WriteLine("1. Cadastrar medicamento");
            Console.WriteLine("2. Consultar medicamento (sintético)");
            Console.WriteLine("3. Consultar medicamento (analítico)");
            Console.WriteLine("4. Comprar medicamento (cadastrar lote)");
            Console.WriteLine("5. Vender medicamento (abater do lote mais antigo)");
            Console.WriteLine("6. Listar medicamentos (informando dados sintéticos)");
            Console.WriteLine("=================================================================");
        }

        private static void CadastrarMedicamento(Medicamentos medicamentos)
        {
            Console.WriteLine("--- CADASTRAR MEDICAMENTO ---");
            int id = LerInteiroPositivo("Informe o ID do medicamento: ");

            Medicamento existente = medicamentos.Pesquisar(new Medicamento(id, string.Empty, string.Empty));
            if (existente.Id != 0)
            {
                Console.WriteLine("Já existe um medicamento cadastrado com este ID.");
                return;
            }

            string nome = LerTextoObrigatorio("Informe o nome do medicamento: ");
            string laboratorio = LerTextoObrigatorio("Informe o laboratório: ");

            Medicamento novoMedicamento = new Medicamento(id, nome, laboratorio);
            medicamentos.Adicionar(novoMedicamento);

            Console.WriteLine($"Medicamento cadastrado com sucesso: {novoMedicamento}");
        }

        private static void ConsultarMedicamentoSintetico(Medicamentos medicamentos)
        {
            Console.WriteLine("--- CONSULTAR MEDICAMENTO (SINTÉTICO) ---");
            Medicamento? medicamento = BuscarMedicamentoPorEntrada(medicamentos);
            if (medicamento == null)
            {
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Dados Sintéticos: {medicamento}");
            Console.WriteLine($"ID: {medicamento.Id} | Nome: {medicamento.Nome} | Laboratório: {medicamento.Laboratorio} | Quantidade Disponível: {medicamento.QtdeDisponivel()}");
        }

        private static void ConsultarMedicamentoAnalitico(Medicamentos medicamentos)
        {
            Console.WriteLine("--- CONSULTAR MEDICAMENTO (ANALÍTICO) ---");
            Medicamento? medicamento = BuscarMedicamentoPorEntrada(medicamentos);
            if (medicamento == null)
            {
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Dados Sintéticos: {medicamento}");
            Console.WriteLine($"ID: {medicamento.Id} | Nome: {medicamento.Nome} | Laboratório: {medicamento.Laboratorio} | Quantidade Disponível: {medicamento.QtdeDisponivel()}");
            Console.WriteLine();
            Console.WriteLine($"Lotes na fila (do mais antigo para o mais recente - Total: {medicamento.Lotes.Count}):");

            if (medicamento.Lotes.Count == 0)
            {
                Console.WriteLine(" - Nenhum lote disponível em estoque.");
                return;
            }

            int ordem = 1;
            foreach (Lote lote in medicamento.Lotes)
            {
                Console.WriteLine($" {ordem}º da fila -> {lote} (Lote ID: {lote.Id} | Qtde: {lote.Qtde} | Vencimento: {lote.Venc:dd/MM/yyyy})");
                ordem++;
            }
        }

        private static void ComprarMedicamento(Medicamentos medicamentos)
        {
            Console.WriteLine("--- COMPRAR MEDICAMENTO (CADASTRAR LOTE) ---");
            Medicamento? medicamento = BuscarMedicamentoPorEntrada(medicamentos);
            if (medicamento == null)
            {
                return;
            }

            int idLote = LerInteiroPositivo("Informe o ID do lote: ");
            if (medicamento.Lotes.Any(l => l.Id == idLote))
            {
                Console.WriteLine("Já existe um lote ativo com este ID para este medicamento.");
                return;
            }

            int quantidade = LerInteiroPositivo("Informe a quantidade de unidades do lote: ");
            DateTime vencimento = LerData("Informe a data de vencimento (dd/MM/yyyy): ");

            Lote novoLote = new Lote(idLote, quantidade, vencimento);
            medicamento.Comprar(novoLote);

            Console.WriteLine($"Lote '{novoLote}' adicionado ao final da fila de '{medicamento.Nome}'. Saldo atual: {medicamento.QtdeDisponivel()}.");
        }

        private static void VenderMedicamento(Medicamentos medicamentos)
        {
            Console.WriteLine("--- VENDER MEDICAMENTO (FIFO - LOTE MAIS ANTIGO) ---");
            Medicamento? medicamento = BuscarMedicamentoPorEntrada(medicamentos);
            if (medicamento == null)
            {
                return;
            }

            int saldoAnterior = medicamento.QtdeDisponivel();
            Console.WriteLine($"Saldo disponível atual de '{medicamento.Nome}': {saldoAnterior} unidade(s).");

            if (saldoAnterior == 0)
            {
                Console.WriteLine("Não há estoque disponível para realizar vendas deste medicamento.");
                return;
            }

            int quantidadeVenda = LerInteiroPositivo("Informe a quantidade a vender: ");
            bool sucesso = medicamento.Vender(quantidadeVenda);

            if (sucesso)
            {
                Console.WriteLine($"Venda de {quantidadeVenda} unidade(s) realizada com sucesso!");
                Console.WriteLine($"Saldo restante: {medicamento.QtdeDisponivel()} unidade(s) | Lotes restantes na fila: {medicamento.Lotes.Count}.");
            }
            else
            {
                Console.WriteLine($"Venda não realizada: saldo insuficiente (solicitado: {quantidadeVenda}, disponível: {saldoAnterior}).");
            }
        }

        private static void ListarMedicamentos(Medicamentos medicamentos)
        {
            Console.WriteLine("--- LISTAR MEDICAMENTOS (DADOS SINTÉTICOS) ---");
            if (medicamentos.ListaMedicamentos.Count == 0)
            {
                Console.WriteLine("Nenhum medicamento cadastrado.");
                return;
            }

            foreach (Medicamento medicamento in medicamentos.ListaMedicamentos)
            {
                Console.WriteLine($" - {medicamento}");
            }
        }

        private static Medicamento? BuscarMedicamentoPorEntrada(Medicamentos medicamentos)
        {
            if (medicamentos.ListaMedicamentos.Count == 0)
            {
                Console.WriteLine("Nenhum medicamento cadastrado no sistema.");
                return null;
            }

            int id = LerInteiro("Informe o ID do medicamento: ");
            Medicamento encontrado = medicamentos.Pesquisar(new Medicamento(id, string.Empty, string.Empty));

            if (encontrado.Id == 0)
            {
                Console.WriteLine("Medicamento não encontrado.");
                return null;
            }

            return encontrado;
        }

        private static string LerTextoObrigatorio(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(entrada))
                {
                    return entrada.Trim();
                }

                Console.WriteLine("Entrada inválida. O campo não pode ficar vazio.");
            }
        }

        private static int LerInteiro(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int valor))
                {
                    return valor;
                }

                Console.WriteLine("Entrada inválida. Digite um número inteiro válido.");
            }
        }

        private static int LerInteiroPositivo(string mensagem)
        {
            while (true)
            {
                int valor = LerInteiro(mensagem);
                if (valor > 0)
                {
                    return valor;
                }

                Console.WriteLine("O valor deve ser maior que zero.");
            }
        }

        private static DateTime LerData(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(entrada) &&
                    DateTime.TryParseExact(entrada.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime data))
                {
                    return data;
                }

                Console.WriteLine("Data inválida. Utilize o formato dd/MM/yyyy (ex.: 31/12/2027).");
            }
        }
    }
}
