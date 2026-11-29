package dev.av4a.proyecto_final.api_refaccionaria.exceptions;

import org.springframework.dao.DataIntegrityViolationException;
import org.springframework.dao.PessimisticLockingFailureException;
import org.springframework.http.HttpStatus;
import org.springframework.http.ProblemDetail;
import org.springframework.http.converter.HttpMessageNotReadableException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestController;

@RestController 
public class ErroresApi {
    
    @ExceptionHandler(Regla.class)
    public ProblemDetail negocio(Regla e) {
        return ProblemDetail.forStatusAndDetail(e.estado, e.getMessage());
    }

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public ProblemDetail validacion(MethodArgumentNotValidException e) {
        var campo = e.getBindingResult().getFieldError();
        String mensaje = campo == null
                ? "Datos enviados invalidos."
                : campo.getField() + " " + campo.getDefaultMessage();

        return ProblemDetail.forStatusAndDetail(HttpStatus.BAD_REQUEST, mensaje);
    }

    @ExceptionHandler(HttpMessageNotReadableException.class)
    public ProblemDetail json() {
        return ProblemDetail.forStatusAndDetail(HttpStatus.BAD_REQUEST,
                "Valores del estado y del json incorrectos");
    }

    @ExceptionHandler(DataIntegrityViolationException.class)
    public ProblemDetail integridad() {
        return ProblemDetail.forStatusAndDetail(HttpStatus.CONFLICT,
                "ese codigo ya existe");
    }

    @ExceptionHandler(PessimisticLockingFailureException.class)
    public ProblemDetail bloqueo() {
        return ProblemDetail.forStatusAndDetail(HttpStatus.CONFLICT,
                "Algo fallo, intenta de nuevo");
    }
}
