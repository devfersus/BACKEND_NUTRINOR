namespace NutriNor.Api.Login_.Web.Aplicacion.Ports;

public interface IJwtTokenGenerator
{
    string GenerarToken(int idUsuario, string nombre, string nombreUsuario, string perfil);
}
