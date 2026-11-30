package dev.av4a.proyecto_final.api_refaccionaria.services.impl;

import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.*;
import dev.av4a.proyecto_final.api_refaccionaria.dto.LineaVista;
import dev.av4a.proyecto_final.api_refaccionaria.exceptions.Regla;
import dev.av4a.proyecto_final.api_refaccionaria.mappers.PedidoMapper;
import dev.av4a.proyecto_final.api_refaccionaria.models.*;
import dev.av4a.proyecto_final.api_refaccionaria.repositories.*;
import dev.av4a.proyecto_final.api_refaccionaria.services.*;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.transaction.support.TransactionTemplate;
import java.math.BigDecimal;
import java.util.List;
import java.util.TreeMap;

import static dev.av4a.proyecto_final.api_refaccionaria.models.Estado.*;
@Service
public class PedidoServiceImpl implements PedidoService {

    private final PedidoRepository pedidos;
    private final DetallePedidoRepository detalles;
    private final RefaccionRepository piezas;
    private final MapasService mapas;
    private final TransactionTemplate tx;

    public PedidoServiceImpl(PedidoRepository pedidos,
            DetallePedidoRepository detalles,
            RefaccionRepository piezas,
            MapasService mapas,
            TransactionTemplate tx) {
        this.pedidos = pedidos;
        this.detalles = detalles;
        this.piezas = piezas;
        this.mapas = mapas;
        this.tx = tx;
    }

    @Transactional(readOnly = true)
    public List<Cabecera> listar() {
        return pedidos.findAllByOrderByIdDesc().stream()
                .map(PedidoMapper::cabecera)
                .toList();
    }

    @Transactional 
    public PedidoVista obtener(int id) {
        Pedido p = pedidos.paraConsulta(id)
                .orElseThrow(() -> Regla.falta("Pedido", id));

        return PedidoMapper.completo(p, detalles.lineas(id));
    }

    @Transactional
    public PedidoVista crear(NuevoPedido datos) {
       
        var cantidades = new TreeMap<Integer, Integer>();

        for (Item item : datos.detalles()) {
            if (cantidades.putIfAbsent(item.idRefaccion(), item.cantidad()) != null) {
                throw new Regla(HttpStatus.BAD_REQUEST,
                        "Envía cada refacción una vez con su cantidad total.");
            }
        }

        Pedido p = pedidos.save(new Pedido(datos.nombreCliente().strip()));

        for (var item : cantidades.entrySet()) {
            Refaccion r = bloquearPieza(item.getKey());
            int cantidad = item.getValue();

            if (r.getExistencias() < cantidad) {
                throw Regla.conflicto("Existencias insuficientes para " + r.getCodigo());
            }

            r.setExistencias(r.getExistencias() - cantidad);
            detalles.save(new DetallePedido(p, r, cantidad));
        }

        return PedidoMapper.completo(p, detalles.lineas(p.getId()));
    }

    @Transactional
    public Cabecera preparar(int id, Estado destino) {
        Estado origen = switch (destino) {
            case RECOLECCION -> PENDIENTE;
            case VERIFICACION -> RECOLECCION;
            case EMPAQUETADO -> VERIFICACION;
            case LISTO -> EMPAQUETADO;
            default -> throw new Regla(HttpStatus.BAD_REQUEST,
                    "Selecciona una etapa de preparación.");
        };

        Pedido p = bloquearPedido(id);

        if (p.getEstado() != destino) {
            exigir(p, origen);
            p.preparar(destino);
        }

        return PedidoMapper.cabecera(p);
    }

    public Cabecera enviar(int id, Destino destino) {
        Pedido actual = pedidos.findById(id)
                .orElseThrow(() -> Regla.falta("Pedido", id));

        if (mismoEnvio(actual, destino)) {
            return PedidoMapper.cabecera(actual);
        }

        exigir(actual, LISTO);
        BigDecimal km = mapas.distanciaKm(destino);

        return tx.execute(transaccion -> {
            Pedido p = bloquearPedido(id);

            if (!mismoEnvio(p, destino)) {
                exigir(p, LISTO);
                p.despachar(destino.domicilio().strip(),
                        destino.latitud(), destino.longitud(), km);
            }

            return PedidoMapper.cabecera(p);
        });
    }

    @Transactional
    public Cabecera entregar(int id, MetodoEntrega metodo) {
        Pedido p = bloquearPedido(id);

        if (p.getEstado() == ENTREGADO && p.getMetodoEntrega() == metodo) {
            return PedidoMapper.cabecera(p);
        }

        Estado esperado = metodo == MetodoEntrega.SUCURSAL ? LISTO : EN_CAMINO;
        exigir(p, esperado);
        p.cerrar(ENTREGADO, metodo);

        return PedidoMapper.cabecera(p);
    }

    @Transactional
    public Cabecera cancelar(int id) {
        Pedido p = bloquearPedido(id);

        if (p.getEstado() == CANCELADO) {
            return PedidoMapper.cabecera(p);
        }

        if (p.getEstado() == ENTREGADO) {
            throw Regla.conflicto("El pedido ya fue entregado.");
        }

        for (LineaVista linea : detalles.lineas(id)) {
            Refaccion r = bloquearPieza(linea.idRefaccion());
            long nuevas = (long) r.getExistencias() + linea.cantidad();

            if (nuevas > Integer.MAX_VALUE) {
                throw Regla.conflicto("Se excede el límite de existencias.");
            }

            r.setExistencias((int) nuevas);
        }

        p.cerrar(CANCELADO, p.getMetodoEntrega());
        return PedidoMapper.cabecera(p);
    }

    private Pedido bloquearPedido(int id) {
        return pedidos.bloquear(id)
                .orElseThrow(() -> Regla.falta("Pedido", id));
    }

    private Refaccion bloquearPieza(int id) {
        return piezas.bloquear(id)
                .orElseThrow(() -> Regla.falta("Refacción", id));
    }

    private void exigir(Pedido p, Estado esperado) {
        if (p.getEstado() != esperado) {
            throw Regla.conflicto(
                    "Estado actual " + p.getEstado() + ". Se requiere " + esperado + ".");
        }
    }

    private boolean mismoEnvio(Pedido p, Destino d) {
        return p.getEstado() == EN_CAMINO
                && p.getMetodoEntrega() == MetodoEntrega.DOMICILIO
                && d.domicilio().strip().equals(p.getDomicilio())
                && d.latitud().compareTo(p.getLatitud()) == 0
                && d.longitud().compareTo(p.getLongitud()) == 0;
    }
}