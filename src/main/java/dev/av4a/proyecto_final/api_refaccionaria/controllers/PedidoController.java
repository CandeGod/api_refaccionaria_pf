package dev.av4a.proyecto_final.api_refaccionaria.controllers;

import java.util.List;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.http.HttpStatus;

import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Cabecera;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Destino;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.NuevoPedido;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Paso;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.PedidoVista;
import dev.av4a.proyecto_final.api_refaccionaria.models.MetodoEntrega;
import dev.av4a.proyecto_final.api_refaccionaria.services.PedidoService;
import jakarta.validation.Valid;

@RestController
@RequestMapping("/api/pedidos")
public class PedidoController {

    private final PedidoService servicio;

    public PedidoController(PedidoService servicio) {
        this.servicio = servicio;
    }

    @GetMapping
    public List<Cabecera> listar() {
        return servicio.listar();
    }

    @GetMapping("/{id}")
    public PedidoVista obtener(@PathVariable int id) {
        return servicio.obtener(id);
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    public PedidoVista crear(@Valid @RequestBody NuevoPedido datos) {
        return servicio.crear(datos);
    }

    @PutMapping("/{id}/preparacion")
    public Cabecera preparar(@PathVariable int id, @Valid @RequestBody Paso paso) {
        return servicio.preparar(id, paso.estado());
    }

    @PutMapping("/{id}/sucursal")
    public Cabecera sucursal(@PathVariable int id) {
        return servicio.entregar(id, MetodoEntrega.SUCURSAL);
    }

    @PutMapping("/{id}/domicilio")
    public Cabecera enviar(@PathVariable int id, @Valid @RequestBody Destino destino) {
        return servicio.enviar(id, destino);
    }

    @PutMapping("/{id}/entrega")
    public Cabecera entrega(@PathVariable int id) {
        return servicio.entregar(id, MetodoEntrega.DOMICILIO);
    }

    @PutMapping("/{id}/cancelacion")
    public Cabecera cancelar(@PathVariable int id) {
        return servicio.cancelar(id);
    }
}