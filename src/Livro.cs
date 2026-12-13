using System;
using System.Collections.Generic;

namespace SistemaBiblioteca.src;

public class Livro
{
    public string Isbn { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public List<Exemplar> Exemplares { get; private set; }

    public Livro(string isbn, string titulo, string autor)
    { 
        Isbn = isbn; 
        Titulo = titulo; 
        Autor = autor; 
        Exemplares = new List<Exemplar>();
    }

    // método com lógica de composição
    public void AdicionarExemplar(string codigoPatrimonio, string estadoConservacao)
    {
        Exemplar novoExemplar = new Exemplar(codigoPatrimonio, estadoConservacao);

        Exemplares.Add(novoExemplar);

        // Exemplares.Add(new Exemplar(codigoPatrimonio, estadoConservacao));
    }

    public Reserva CriarReserva(Membro membro, Livro livro)
    {
        // Verifica se existe algum exemplar disponível na estante
        foreach (var exemplar in livro.Exemplares)
        {
            if (exemplar.Disponivel)
            {
                // Se encontrar algum exemplar livre, INTERROMPE com a exceção
                throw new ReservaInvalidaException(
                    $"Não é possível reservar o livro '{livro.Titulo}'. Há exemplares disponíveis na estante!"
                );
            }
        }

        // Se todos estiverem ocupados, a reserva é criada com sucesso!
        return new Reserva(membro, livro);
    }
}
