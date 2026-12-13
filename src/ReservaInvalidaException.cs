using System;
using System.Collections.Generic;

namespace SistemaBiblioteca.src;

public class ReservaInvalidaException : Exception
{
    public ReservaInvalidaException(string mensagem) : base(mensagem)
    {
    }
}
