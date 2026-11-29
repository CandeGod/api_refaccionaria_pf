package dev.av4a.proyecto_final.api_refaccionaria.dto;

import java.math.BigDecimal;

import dev.av4a.proyecto_final.api_refaccionaria.models.Estado;

public record LineaVista(
    Integer idPedido,
    Estado estado,
    Integer idRefaccion,
    String codigo,
    String nombre,
    int cantidad,
    BigDecimal precioUnitario,
    BigDecimal subtotal
) {}
