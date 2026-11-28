package dev.av4a.proyecto_final.api_refaccionaria.models;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "DetallePedido", schema = "dbo")
public class DetallePedido {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "IdDetallePedido")
    private Integer id;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "IdPedido")
    private Pedido pedido;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "IdRefaccion")
    private Refaccion refaccion;

    @Column(name = "Cantidad")
    private int cantidad;

    @Column(name = "PrecioUnitario", precision = 12, scale = 2)
    private BigDecimal precioUnitario;

    protected DetallePedido() {
    }

    public DetallePedido(Pedido pedido, Refaccion refaccion, int cantidad) {
        this.pedido = pedido;
        this.refaccion = refaccion;
        this.cantidad = cantidad;
        this.precioUnitario = refaccion.getPrecio();
    }
}
