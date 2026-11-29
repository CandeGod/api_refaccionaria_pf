package dev.av4a.proyecto_final.api_refaccionaria.mappers;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.util.List;

import dev.av4a.proyecto_final.api_refaccionaria.dto.LineaVista;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Cabecera;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.PedidoVista;
import dev.av4a.proyecto_final.api_refaccionaria.models.Pedido;

public final class PedidoMapper {

    private PedidoMapper() {
    }

    public static Cabecera cabecera(Pedido p) {
        BigDecimal km = p.getDistanciaKm();
        Integer segundos = km == null ? null : km.setScale(0, RoundingMode.CEILING).intValueExact();

        return new Cabecera(
                p.getId(), p.getNombreCliente(), p.getFechaRegistro(),
                p.getEstado(), p.getMetodoEntrega(), p.getDomicilio(),
                p.getLatitud(), p.getLongitud(), km, segundos, p.getFechaCierre());
    }

    public static PedidoVista completo(Pedido p, List<LineaVista> lineas) {
        BigDecimal total = lineas.stream()
                .map(LineaVista::subtotal)
                .reduce(BigDecimal.ZERO, BigDecimal::add);

        return new PedidoVista(cabecera(p), lineas, total);
    }
}
