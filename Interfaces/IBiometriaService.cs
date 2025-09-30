using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiHybridBiometria2025.Interfaces;

public interface IBiometriaService
{
    bool PodeAutenticar();
    Task<bool> AutenticarAsync(string titulo = "Autenticação", string descricao = "Confirme sua identidade");
}
