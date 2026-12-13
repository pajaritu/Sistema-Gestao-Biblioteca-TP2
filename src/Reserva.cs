using System;
using System.Collections.Generic;

namespace SistemaBiblioteca.src;

public class Reserva
{
    public Membro Solicitante { get; private set; }
    public Livro Obra { get; private set; }
    public DateTime DataReserva { get; private set; }
    public bool Ativa { get; private set; }

    public Reserva(Membro solicitante, Livro obra)
    {
        Solicitante = solicitante;
        Obra = obra;
        DataReserva = DateTime.Now;
        Ativa = true;
    }

    public void CancelarReserva()
    {
        Ativa = false;
    }

}
