package dev.av4a.proyecto_final.api_refaccionaria.repositories;

import java.util.List;
import java.util.Optional;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Lock;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

import dev.av4a.proyecto_final.api_refaccionaria.models.Pedido;
import jakarta.persistence.LockModeType;

public interface PedidoRepository extends JpaRepository<Pedido, Integer> {
    List<Pedido> findAllByOrderByIdDesc();

    @Lock(LockModeType.PESSIMISTIC_READ)
    @Query("select p from Pedido p where p.id = :id")
    Optional<Pedido> paraConsulta(@Param("id") int id);

    @Lock(LockModeType.PESSIMISTIC_WRITE)
    @Query("select p from Pedido p where p.id = :id")
    Optional<Pedido> bloquear(@Param("id") int id);
}
