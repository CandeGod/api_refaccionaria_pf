package dev.av4a.proyecto_final.api_refaccionaria.dto;

import java.math.BigDecimal;

public record RefaccionVista(
    Integer idRefaccion,
    Integer idCategoria,
    String categoria,
    String codigo,
    String nombre,
    String marca,
    String descripcion,
    BigDecimal precio,
    int existencias
) {}
