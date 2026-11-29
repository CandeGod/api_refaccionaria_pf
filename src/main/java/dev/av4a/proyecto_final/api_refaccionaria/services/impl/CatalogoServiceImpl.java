package dev.av4a.proyecto_final.api_refaccionaria.services.impl;

import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import dev.av4a.proyecto_final.api_refaccionaria.dto.RefaccionVista;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.CategoriaVista;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.RefaccionForm;
import dev.av4a.proyecto_final.api_refaccionaria.exceptions.Regla;
import dev.av4a.proyecto_final.api_refaccionaria.models.Categoria;
import dev.av4a.proyecto_final.api_refaccionaria.models.Refaccion;
import dev.av4a.proyecto_final.api_refaccionaria.repositories.CategoriaRepository;
import dev.av4a.proyecto_final.api_refaccionaria.repositories.DetallePedidoRepository;
import dev.av4a.proyecto_final.api_refaccionaria.repositories.RefaccionRepository;
import dev.av4a.proyecto_final.api_refaccionaria.services.CatalogoService;

@Service
@Transactional(readOnly = true)
public class CatalogoServiceImpl implements CatalogoService {

    private final CategoriaRepository categorias;
    private final RefaccionRepository piezas;
    private final DetallePedidoRepository detalles;

    public CatalogoServiceImpl(CategoriaRepository categorias,
            RefaccionRepository piezas,
            DetallePedidoRepository detalles) {
        this.categorias = categorias;
        this.piezas = piezas;
        this.detalles = detalles;
    }

    public List<CategoriaVista> categorias() {
        return categorias.findAllByOrderByNombreAsc().stream()
                .map(c -> new CategoriaVista(c.getId(), c.getNombre()))
                .toList();
    }

    public List<RefaccionVista> buscar(String texto, Integer idCategoria) {
        return piezas.catalogo(null, idCategoria, texto.strip());
    }

    public RefaccionVista obtener(int id) {
        return piezas.catalogo(id, null, "").stream().findFirst()
                .orElseThrow(() -> Regla.falta("Refacción", id));
    }

    @Transactional
    public RefaccionVista crear(RefaccionForm datos) {
        Refaccion r = new Refaccion();
        aplicar(r, datos);
        return obtener(piezas.saveAndFlush(r).getId());
    }

    @Transactional
    public RefaccionVista editar(int id, int existenciasEsperadas, RefaccionForm datos) {
        Refaccion r = bloquear(id);

        if (r.getExistencias() != existenciasEsperadas) {
            throw Regla.conflicto(
                    "Las existencias cambiaron. Recarga la refacción antes de guardar.");
        }

        aplicar(r, datos);
        piezas.flush();
        return obtener(id);
    }

    @Transactional
    public void eliminar(int id) {
        Refaccion r = bloquear(id);

        if (detalles.existsByRefaccion_Id(id)) {
            throw Regla.conflicto(
                    "La refacción aparece en un pedido y se debe conservar.");
        }

        piezas.delete(r);
        piezas.flush();
    }

    private Refaccion bloquear(int id) {
        return piezas.bloquear(id)
                .orElseThrow(() -> Regla.falta("Refacción", id));
    }

    private void aplicar(Refaccion r, RefaccionForm d) {
        Categoria categoria = categorias.findById(d.idCategoria())
                .orElseThrow(() -> Regla.falta("Categoría", d.idCategoria()));

        r.editar(categoria, d.codigo().strip(), d.nombre().strip(),
                d.marca().strip(), d.descripcion(), d.precio(), d.existencias());
    }
}