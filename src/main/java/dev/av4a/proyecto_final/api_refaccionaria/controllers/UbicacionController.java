package dev.av4a.proyecto_final.api_refaccionaria.controllers;

import java.util.List;

import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Destino;
import dev.av4a.proyecto_final.api_refaccionaria.services.MapasService;

@RestController
@RequestMapping("/api/ubicaciones")
public class UbicacionController {
    private final MapasService mapas;

    public UbicacionController(MapasService mapas) {
        this.mapas = mapas;
    }

    @GetMapping
    public List<Destino> buscar(@RequestParam String texto) {
        return mapas.buscar(texto);
    }
}
