using DSW1_T2_AguilarRomeroDaniel.Models;

namespace DSW1_T2_AguilarRomeroDaniel.Repositories;

public interface IVehiculoRepository
{
    IEnumerable<Vehiculo> recuperarDatos(string storeProcedure, Dictionary<string, object>? parametros = null);
    int ejecutarComando(string storeProcedure, Dictionary<string, object> parametros);
}
