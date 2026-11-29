package dev.av4a.proyecto_final.api_refaccionaria.services;

import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.CategoriaVista;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.RefaccionForm;

import java.util.List;

import dev.av4a.proyecto_final.api_refaccionaria.dto.RefaccionVista;

public interface CatalogoService {
    List<CategoriaVista> categorias();

    List<RefaccionVista> buscar(String texto, Integer idCategoria);

    RefaccionVista obtener(int id);

    RefaccionVista crear(RefaccionForm datos);

    RefaccionVista editar(int id, int existenciasEsperadas, RefaccionForm datos);

    void eliminar(int id);
}
