package dev.av4a.proyecto_final.api_refaccionaria.dto;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

import dev.av4a.proyecto_final.api_refaccionaria.models.Estado;
import dev.av4a.proyecto_final.api_refaccionaria.models.MetodoEntrega;
import jakarta.validation.Valid;
import jakarta.validation.constraints.DecimalMax;
import jakarta.validation.constraints.DecimalMin;
import jakarta.validation.constraints.Digits;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotEmpty;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.PositiveOrZero;
import jakarta.validation.constraints.Size;

public final class Datos {

        private Datos() {
        }

        public record CategoriaVista(int idCategoria, String nombre) {
        }

        public record RefaccionForm(
                        @NotNull @Positive Integer idCategoria,
                        @NotBlank @Size(max = 30) String codigo,
                        @NotBlank @Size(max = 120) String nombre,
                        @NotBlank @Size(max = 80) String marca,
                        @Size(max = 200) String descripcion,
                        @NotNull @PositiveOrZero @Digits(integer = 10, fraction = 2) BigDecimal precio,
                        @NotNull @PositiveOrZero Integer existencias) {
        }

        public record Item(
                        @NotBlank @Size(max = 120) String nombreCliente,
                        @NotEmpty List<@NotNull @Valid Item> detalles) {
        }

        public record NuevoPedido(
                        @NotBlank @Size(max = 120) String nombreCliente,
                        @NotEmpty List<@NotNull @Valid Item> detalles) {
        }

        public record Paso(@NotNull Estado estado) {
        }

        public record Destino(
                        @NotBlank @Size(max = 250) String domicilio,
                        @NotNull @DecimalMin("-90") @DecimalMax("90") @Digits(integer = 3, fraction = 6) BigDecimal latitud,
                        @NotNull @DecimalMin("-180") @DecimalMax("180") @Digits(integer = 3, fraction = 6) BigDecimal longitud) {
        }

        public record Cabecera(
                        int idPedido, String nombreCliente, LocalDateTime fechaRegistro, Estado estado,
                        MetodoEntrega metodoEntrega, String domicilio, BigDecimal latitud, BigDecimal longitud,
                        BigDecimal distanciaKm, Integer duracionEnvioSegundos, LocalDateTime fechaCierre) {
        }

        public record PedidoVista(Cabecera pedido, List<LineaVista> detalles, BigDecimal total) {
        }

}
