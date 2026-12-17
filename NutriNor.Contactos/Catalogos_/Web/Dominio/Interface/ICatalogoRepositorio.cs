using NutriNor.Contactos.Catalogos_.Web.Dominio.Entidad;

namespace NutriNor.Contactos.Catalogos_.Web.Dominio.Interface;

public interface ICatalogoRepositorio
{
    // TipoDocumento
    Task<List<TipoDocumento>>      ListarTiposDocumentoAsync(bool soloActivos = true,  CancellationToken ct = default);

    // Ubigeo
    Task<List<Ubigeo>>             BuscarUbigeoAsync(string termino,                   CancellationToken ct = default);

    // CategoriaCliente
    Task<List<CategoriaCliente>>   ListarCategoriasClienteAsync(                       CancellationToken ct = default);
    Task<CategoriaCliente>         ObtenerCategoriaClienteAsync(int id,                CancellationToken ct = default);
    Task                           AgregarCategoriaClienteAsync(CategoriaCliente cat,  CancellationToken ct = default);
    Task                           ActualizarCategoriaClienteAsync(CategoriaCliente cat, CancellationToken ct = default);

    // CategoriaProveedor
    Task<List<CategoriaProveedor>> ListarCategoriasProveedorAsync(                     CancellationToken ct = default);
    Task<CategoriaProveedor>       ObtenerCategoriaProveedorAsync(int id,              CancellationToken ct = default);
    Task                           AgregarCategoriaProveedorAsync(CategoriaProveedor cat, CancellationToken ct = default);
    Task                           ActualizarCategoriaProveedorAsync(CategoriaProveedor cat, CancellationToken ct = default);

    // Rol
    Task<List<Rol>>                ListarRolesAsync(                                   CancellationToken ct = default);
    Task<Rol>                      ObtenerRolAsync(int id,                             CancellationToken ct = default);
    Task                           AgregarRolAsync(Rol rol,                            CancellationToken ct = default);
    Task                           ActualizarRolAsync(Rol rol,                         CancellationToken ct = default);
}
