namespace NutriNor.Bancos.Catalogos_.Web.Aplicacion.DTOs;

public record ConceptoDTO(int Id, string Nombre, short IdTipoConcepto, string Pide, bool EsSistema, bool Activo);

public record RegistrarConceptoDTO(string Nombre, short IdTipoConcepto, string Pide = "GLOSA", bool EsSistema = false);

public record ActualizarConceptoDTO(string Nombre, short IdTipoConcepto, string Pide, bool Activo);
