package dev.av4a.proyecto_final.api_refaccionaria.services;

import java.util.List;

import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Cabecera;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Destino;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.NuevoPedido;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.PedidoVista;
import dev.av4a.proyecto_final.api_refaccionaria.models.Estado;
import dev.av4a.proyecto_final.api_refaccionaria.models.MetodoEntrega;

public interface PedidoService {
    List<Cabecera> listar();
    PedidoVista obtener(int id);
    PedidoVista crear(NuevoPedido datos);
    Cabecera preparar(int id, Estado destino);
    Cabecera enviar(int id, Destino destino);
    Cabecera entregar(int id, MetodoEntrega metodo);
    Cabecera cancelar(int id);
}
