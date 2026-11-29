package dev.av4a.proyecto_final.api_refaccionaria.repositories;

import java.util.List;
import java.util.Optional;

import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Lock;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

import dev.av4a.proyecto_final.api_refaccionaria.dto.RefaccionVista;
import dev.av4a.proyecto_final.api_refaccionaria.models.Refaccion;
import jakarta.persistence.LockModeType;

public interface RefaccionRepository extends JpaRepository<Refaccion, Integer> {

    @Query("""
            select new dev.av4a.proyecto_final.api_refaccionaria.dto.RefaccionVista(
                r.id, c.id, c.nombre, r.codigo, r.nombre, r.marca,
                r.descripcion, r.precio, r.existencias)
            from Refaccion r
            join r.categoria c
            where (:id is null or r.id = :id)
              and (:categoria is null or c.id = :categoria)
              and (:texto = '' or locate(lower(:texto), lower(r.nombre)) > 0
                               or locate(lower(:texto), lower(r.codigo)) > 0)
            order by r.codigo
            """)
    List<RefaccionVista> catalogo(@Param("id") Integer id,
            @Param("categoria") Integer categoria,
            @Param("texto") String texto);

    @Lock(LockModeType.PESSIMISTIC_WRITE)
    @Query("select r from Refaccion r where r.id = :id")
    Optional<Refaccion> bloquear(@Param("id") int id);
}
