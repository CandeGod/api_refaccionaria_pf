package dev.av4a.proyecto_final.api_refaccionaria.controllers;

import java.util.List;

import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.http.HttpStatus;

import dev.av4a.proyecto_final.api_refaccionaria.dto.RefaccionVista;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.CategoriaVista;
import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.RefaccionForm;
import dev.av4a.proyecto_final.api_refaccionaria.services.CatalogoService;
import jakarta.validation.Valid;

@RestController
@RequestMapping("/api")
public class CatalogoController {

    private final CatalogoService servicio;

    public CatalogoController(CatalogoService servicio) {
        this.servicio = servicio;
    }

    @GetMapping("/categorias")
    public List<CategoriaVista> categorias() {
        return servicio.categorias();
    }

    @GetMapping("/refacciones")
    public List<RefaccionVista> listar(
            @RequestParam(defaultValue = "") String texto,
            @RequestParam(required = false) Integer idCategoria) {
        return servicio.buscar(texto, idCategoria);
    }

    @GetMapping("/refacciones/{id}")
    public RefaccionVista obtener(@PathVariable int id) {
        return servicio.obtener(id);
    }

    @PostMapping("/refacciones")
    @ResponseStatus(HttpStatus.CREATED)
    public RefaccionVista crear(@Valid @RequestBody RefaccionForm datos) {
        return servicio.crear(datos);
    }

    @PutMapping("/refacciones/{id}")
    public RefaccionVista editar(@PathVariable int id,
            @RequestParam int existenciasEsperadas,
            @Valid @RequestBody RefaccionForm datos) {
        return servicio.editar(id, existenciasEsperadas, datos);
    }

    @DeleteMapping("/refacciones/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    public void eliminar(@PathVariable int id) {
        servicio.eliminar(id);
    }
}