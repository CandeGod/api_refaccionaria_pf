package dev.av4a.proyecto_final.api_refaccionaria.services;

import java.math.BigDecimal;
import java.util.List;

import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Destino;

public interface MapasService {
    List<Destino> buscar(String texto);
    BigDecimal distanciaKm(Destino destino);
}
