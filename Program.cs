using System;
using SistemaBiblioteca.src;

namespace SistemaBiblioteca;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        Console.WriteLine("   SISTEMA DE GESTÃO DE BIBLIOTECA UNIVERSITÁRIA (TP2)");
        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~\n");

        // Membros ----- Herança + Polimorfismo
        Aluno discenteA = new Aluno("A123", "Ami", "ami.arvoremagica@gmail.com", "Sociologia");
        Professor docenteF = new Professor("P321", "Flávio", "flavio.arvoremagica@gmail.com", "Ciências Sociais");
        Funcionario servidorS = new Funcionario("S456", "Lurdes", "lurdinha@ufjf.edu.br", "Cozinha");

        Console.WriteLine($"- Limite de empréstimos da/o discente ({discenteA.Nome}): {discenteA.ObterLimiteEmprestimos()}");
        Console.WriteLine($"- Limite de empréstimos da/o docente ({docenteF.Nome}): {docenteF.ObterLimiteEmprestimos()}");
        Console.WriteLine($"- Limite de empréstimos da/o Funcionária/o ({servidorS.Nome}): {servidorS.ObterLimiteEmprestimos()}\n");

        // Criando um Livro e seus Exemplares ----- Composição
        Livro livro1 = new Livro("19840010001", "As Regras do Método Sociológico", "Emile Durkheim");
        livro1.AdicionarExemplar("Exemplar 001", "Com rasuras na capa.");
        livro1.AdicionarExemplar("Exemplar 002", "Em perfeito estado de conservação.");

        //// Teste de RESERVA INVÁLIDA ----- com Exceção
        Console.WriteLine("Validando o contrato de exceção para a reserva solicitada.");
        try
        {
            // livro com exemplares físicos disponíveis ----- com exceção customizada trhow
            Reserva novaReserva = CriarReserva(discenteA, livro1);
        }
        catch (ReservaInvalidaException excecao)
        {
            // tratamento do catch
            Console.WriteLine($"{excecao.Message}\n");
        }

        //// Teste do EMPRÉSTIMO CORRETO
        Console.WriteLine("Empréstimo do exemplar solicitado.");
        Exemplar exemplarEmprestar = livro1.Exemplares[0];

        Emprestimo emprestimoA = new Emprestimo(discenteA, exemplarEmprestar);
        exemplarEmprestar.AlterarDisponibilidade(false);

        Console.WriteLine($"- Empréstimo efetuado para {discenteA.Nome} | Item: {livro1.Titulo} (Patrimônio: {exemplarEmprestar.CodigoPatrimonio}) --> Estado: {exemplarEmprestar.EstadoConservacao}");
        Console.WriteLine($"- Exemplar disponível após empréstimo? {exemplarEmprestar.Disponivel}");
    }

    // Método auxiliar da validação de reserva
    static Reserva CriarReserva(Membro membro, Livro livro)
    {
        foreach (var exemplar in livro.Exemplares)
        {
            if (exemplar.Disponivel)
            {
                throw new ReservaInvalidaException(
                    $"- Reserva recusada: O livro '{livro.Titulo}' possui exemplares disponíveis para empréstimo."
                );
            }
        }
        return new Reserva(membro, livro);
    }
}