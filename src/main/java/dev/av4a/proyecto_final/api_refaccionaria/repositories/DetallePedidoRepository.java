package dev.av4a.proyecto_final.api_refaccionaria.repositories;

import java.util.List;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

import dev.av4a.proyecto_final.api_refaccionaria.dto.LineaVista;
import dev.av4a.proyecto_final.api_refaccionaria.models.DetallePedido;

public interface DetallePedidoRepository extends JpaRepository<DetallePedido, Integer> {
    boolean existsByRefaccion_Id(Integer id);

    @Query("""
            select new dev.av4a.proyecto_final.api_refaccionaria.dto.LineaVista(
                p.id, p.estado, r.id, r.codigo, r.nombre, d.cantidad,
                d.precioUnitario, d.precioUnitario * d.cantidad)
            from DetallePedido d
            join d.pedido p
            join d.refaccion r
            where p.id = :id
            order by r.id
            """)
    List<LineaVista> lineas(@Param("id") int id);
}
