package dev.av4a.proyecto_final.api_refaccionaria.models;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.ZoneOffset;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Pedido", schema = "dbo")
public class Pedido {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "IdPedido")
    private Integer id;

    @Column(name = "NombreCliente")
    private String nombreCliente;

    @Column(name = "FechaRegistro")
    private LocalDateTime fechaRegistro;

    @Enumerated(EnumType.STRING)
    @Column(name = "Estado")
    private Estado estado;

    @Enumerated(EnumType.STRING)
    @Column(name = "MetodoEntrega")
    private MetodoEntrega metodoEntrega;

    @Column(name = "Domicilio")
    private String domicilio;

    @Column(name = "Latitud")
    private BigDecimal latitud;

    @Column(name = "Longitud")
    private BigDecimal longitud;

    @Column(name = "DistanciaKm", precision = 9, scale = 3)
    private BigDecimal distanciaKm;

    @Column(name = "FechaCierre")
    private LocalDateTime fechaCierre;

    protected Pedido() {

    }

    public Pedido(String nombreCliente) {
        this.nombreCliente = nombreCliente;
        this.fechaRegistro = LocalDateTime.now(ZoneOffset.UTC).withNano(0);
        this.estado = Estado.PENDIENTE;
    }

    public void preparar(Estado etapa) {
        estado = etapa;
    }

    public void despachar(String domicilio, BigDecimal latitud,
                          BigDecimal longitud, BigDecimal distanciaKm) {
        this.domicilio = domicilio;
        this.latitud = latitud;
        this.longitud = longitud;
        this.distanciaKm = distanciaKm;
        this.metodoEntrega = MetodoEntrega.DOMICILIO;
        this.estado = Estado.EN_CAMINO;
    }

    public void cerrar(Estado estadoFinal, MetodoEntrega metodo) {
        this.estado = estadoFinal;
        this.metodoEntrega = metodo;
        this.fechaCierre = LocalDateTime.now(ZoneOffset.UTC).withNano(0);
    }

    public Integer getId() {
        return id;
    }

    public String getNombreCliente() {
        return nombreCliente;
    }

    public LocalDateTime getFechaRegistro() {
        return fechaRegistro;
    }

    public Estado getEstado() {
        return estado;
    }

    public MetodoEntrega getMetodoEntrega() {
        return metodoEntrega;
    }

    public String getDomicilio() {
        return domicilio;
    }

    public BigDecimal getLatitud() {
        return latitud;
    }

    public BigDecimal getLongitud() {
        return longitud;
    }

    public BigDecimal getDistanciaKm() {
        return distanciaKm;
    }

    public LocalDateTime getFechaCierre() {
        return fechaCierre;
    }
}
