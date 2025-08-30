using System;
using System.Collections.Generic;
using System.Linq;

namespace GerenciadorDeTarefas
{
    // Classe que representa uma tarefa
    public class Tarefa
    {
        public int Id { get; }
        public string Descricao { get; set; }
        public bool Concluida { get; private set; }

        public Tarefa(int id, string descricao)
        {
            Id = id;
            Descricao = descricao;
            Concluida = false;
        }

        public void Concluir()
        {
            Concluida = true;
        }

        public override string ToString()
        {
            string status = Concluida ? "✔ Concluída" : "✘ Pendente";
            return $"[{Id}] {Descricao} - {status}";
        }
    }

    // Classe que gerencia a lista de tarefas
    public class Gerenciador
    {
        private List<Tarefa> _tarefas = new List<Tarefa>();
        private int _contadorId = 1;

        public void Adicionar(string descricao)
        {
            _tarefas.Add(new Tarefa(_contadorId++, descricao));
        }

        public void Concluir(int id)
        {
            var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa != null)
            {
                tarefa.Concluir();
                Console.WriteLine("Tarefa concluída com sucesso!");
            }
            else
            {
                Console.WriteLine("Tarefa não encontrada.");
            }
        }

        public void Listar()
        {
            if (_tarefas.Count == 0)
            {
                Console.WriteLine("Nenhuma tarefa cadastrada.");
                return;
            }

            Console.WriteLine("\n--- Lista de Tarefas ---");
            foreach (var t in _tarefas)
            {
                Console.WriteLine(t);
            }
        }
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            Gerenciador gerenciador = new Gerenciador();
            string opcao;

            do
            {
                Console.WriteLine("\n===== GERENCIADOR DE TAREFAS =====");
                Console.WriteLine("1 - Adicionar Tarefa");
                Console.WriteLine("2 - Concluir Tarefa");
                Console.WriteLine("3 - Listar Tarefas");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");
                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Descrição da tarefa: ");
                        string desc = Console.ReadLine();
                        gerenciador.Adicionar(desc);
                        break;

                    case "2":
                        Console.Write("ID da tarefa para concluir: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                            gerenciador.Concluir(id);
                        else
                            Console.WriteLine("ID inválido!");
                        break;

                    case "3":
                        gerenciador.Listar();
                        break;

                    case "0":
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

            } while (opcao != "0");
        }
    }
}
