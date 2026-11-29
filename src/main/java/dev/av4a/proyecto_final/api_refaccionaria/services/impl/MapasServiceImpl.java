package dev.av4a.proyecto_final.api_refaccionaria.services.impl;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.Duration;
import java.util.List;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.HttpStatus;
import org.springframework.http.client.SimpleClientHttpRequestFactory;
import org.springframework.stereotype.Service;
import org.springframework.web.client.RestClient;
import org.springframework.web.client.RestClientException;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;

import dev.av4a.proyecto_final.api_refaccionaria.dto.Datos.Destino;
import dev.av4a.proyecto_final.api_refaccionaria.exceptions.Regla;
import dev.av4a.proyecto_final.api_refaccionaria.services.MapasService;

@Service
public class MapasServiceImpl implements MapasService {

    private final RestClient http;
    private final String clave;
    private final BigDecimal latOrigen;
    private final BigDecimal lonOrigen;

    public MapasServiceImpl(RestClient.Builder builder,
            @Value("${mapas.clave}") String clave,
            @Value("${mapas.origen-lat}") BigDecimal latOrigen,
            @Value("${mapas.origen-lon}") BigDecimal lonOrigen) {
        this.clave = clave;
        this.latOrigen = latOrigen;
        this.lonOrigen = lonOrigen;

        var factory = new SimpleClientHttpRequestFactory();
        factory.setConnectTimeout(Duration.ofSeconds(4));
        factory.setReadTimeout(Duration.ofSeconds(10));

        this.http = builder.baseUrl("https://api.geoapify.com")
                .requestFactory(factory).build();
    }

    @JsonIgnoreProperties(ignoreUnknown = true)
    private record Lugar(String formatted, BigDecimal lat, BigDecimal lon) {
    }

    @JsonIgnoreProperties
    private record Busqueda(List<Lugar> results) {
    }

    @JsonIgnoreProperties
    private record Propiedades(BigDecimal distance) {
    }

    @JsonIgnoreProperties
    private record Ruta(Propiedades properties) {
    }

    @JsonIgnoreProperties
    private record Rutas(List<Ruta> features) {
    }

    @Override
    public List<Destino> buscar(String texto) {
        if (texto.isBlank()) {
            throw new Regla(HttpStatus.BAD_REQUEST, "Escribe un domicilio");
        }

        Busqueda respuesta = consultar(Busqueda.class,
                "/v1/geocode/search?text={t}&filter=countrycode:mx&lang=es&limit=5&format=json&apiKey={k}",
                texto.strip(), clave);

        List<Lugar> lugares = respuesta.results() == null ? List.of() : respuesta.results();

        List<Destino> destinos = lugares.stream().filter(l -> l.formatted() != null && !l.formatted().isBlank()
                && l.formatted.length() <= 250
                && l.lat() != null && l.lon() != null)
                .map(l -> new Destino(l.formatted(), l.lat().setScale(6, RoundingMode.HALF_UP),
                        l.lon().setScale(6, RoundingMode.HALF_UP)))
                .toList();
        if (destinos.isEmpty()) {
            throw new Regla(HttpStatus.NOT_FOUND, "No se encontro nada,  probar otra cosa");
        }
        return destinos;
    }

    public BigDecimal distanciaKm(Destino d) {
        if (latOrigen.compareTo(d.latitud()) == 0
                && lonOrigen.compareTo(d.longitud()) == 0) {
            return BigDecimal.ZERO.setScale(3);
        }

        String puntos = latOrigen + "," + lonOrigen + "|"
                + d.latitud() + "," + d.longitud();

        Rutas respuesta = consultar(Rutas.class,
                "/v1/routing?waypoints={p}&mode=drive&units=metric&apiKey={k}",
                puntos, clave);

        if (respuesta.features() == null || respuesta.features().isEmpty()
                || respuesta.features().getFirst().properties() == null) {
            throw new Regla(HttpStatus.valueOf(422),
                    "No se encontro una ruta viable.");
        }

        BigDecimal metros = respuesta.features().getFirst().properties().distance();

        if (metros == null || metros.signum() < 0) {
            throw new Regla(HttpStatus.BAD_GATEWAY,
                    "fallo la respuesta con el provedor");
        }

        return metros.movePointLeft(3).setScale(3, RoundingMode.HALF_UP);
    }

    private <T> T consultar(Class<T> tipo, String ruta, Object... valores) {
        if (clave.isBlank()) {
            throw new Regla(HttpStatus.SERVICE_UNAVAILABLE,
                    "Falta configurar GEOAPIFY_KEY.");
        }

        try {
            T respuesta = http.get().uri(ruta, valores).retrieve().body(tipo);

            if (respuesta == null) {
                throw new Regla(HttpStatus.BAD_GATEWAY,
                        "El proveedor respondia con algo vacio.");
            }

            return respuesta;
        } catch (RestClientException e) {
            throw new Regla(HttpStatus.BAD_GATEWAY,
                    "No se pudo consultar el servicio de mapas. Vuelve a intentar.");
        }
    }
}