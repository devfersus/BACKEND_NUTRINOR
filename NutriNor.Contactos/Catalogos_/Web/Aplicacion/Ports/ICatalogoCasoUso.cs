using NutriNor.Contactos.Catalogos_.Web.Aplicacion.DTOs;

namespace NutriNor.Contactos.Catalogos_.Web.Aplicacion.Ports;

public interface ICatalogoCasoUso
{
    // TipoDocumento
    Task<List<TipoDocumentoDTO>>      ListarTiposDocumentoAsync(bool soloActivos = true,            CancellationToken ct = default);

    // Ubigeo
    Task<List<UbigeoDTO>>             BuscarUbigeoAsync(string termino,                             CancellationToken ct = default);

    // CategoriaCliente
    Task<List<CategoriaClienteDTO>>   ListarCategoriasClienteAsync(                                 CancellationToken ct = default);
    Task<int>                         RegistrarCategoriaClienteAsync(RegistrarCategoriaClienteDTO r, CancellationToken ct = default);
    Task                              ActualizarCategoriaClienteAsync(int id, ActualizarCategoriaClienteDTO r, CancellationToken ct = default);

    // CategoriaProveedor
    Task<List<CategoriaProveedorDTO>> ListarCategoriasProveedorAsync(                               CancellationToken ct = default);
    Task<int>                         RegistrarCategoriaProveedorAsync(RegistrarCategoriaProveedorDTO r, CancellationToken ct = default);
    Task                              ActualizarCategoriaProveedorAsync(int id, ActualizarCategoriaProveedorDTO r, CancellationToken ct = default);

    // Rol
    Task<List<RolDTO>>                ListarRolesAsync(                                             CancellationToken ct = default);
    Task<int>                         RegistrarRolAsync(RegistrarRolDTO r,                          CancellationToken ct = default);
    Task                              ActualizarRolAsync(int id, ActualizarRolDTO r,                CancellationToken ct = default);
}
