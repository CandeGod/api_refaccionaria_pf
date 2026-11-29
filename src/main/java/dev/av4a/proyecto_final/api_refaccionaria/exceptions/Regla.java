package dev.av4a.proyecto_final.api_refaccionaria.exceptions;

import org.springframework.http.HttpStatus;

public class Regla extends RuntimeException {

    public final HttpStatus estado;

    public Regla(HttpStatus estado, String mensaje) {
        super(mensaje);
        this.estado = estado;
    }

    public static Regla falta(String tipo, int id) {
        return new Regla(HttpStatus.NOT_FOUND,
                tipo + " con ID " + id + " inexistente.");
    }

    public static Regla conflicto(String mensaje) {
        return new Regla(HttpStatus.CONFLICT, mensaje);
    }
}
