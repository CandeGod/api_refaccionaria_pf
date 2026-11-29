package dev.av4a.proyecto_final.api_refaccionaria.repositories;

import java.util.List;

import org.springframework.data.jpa.repository.JpaRepository;

import dev.av4a.proyecto_final.api_refaccionaria.models.Categoria;

public interface CategoriaRepository extends JpaRepository<Categoria, Integer> {
    List<Categoria> findAllByOrderByNombreAsc();
}
