using System;

namespace SistemaBiblioteca.src;

public class Exemplar
{
    public string CodigoPatrimonio { get; private set; }
    public string EstadoConservacao { get; private set; }
    public bool Disponivel { get; private set; }

    public Exemplar(string codigoPatrimonio, string estadoConservacao)
    {
        CodigoPatrimonio = codigoPatrimonio;
        EstadoConservacao = estadoConservacao;
        Disponivel = true; // todo novo exemplar deverá começar como disponível
    }

    public void AlterarDisponibilidade(bool disponivel)
    {
        Disponivel = disponivel;
    }
}
