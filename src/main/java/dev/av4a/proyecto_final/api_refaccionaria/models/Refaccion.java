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
@Table(name = "Refaccion", schema = "dbo")
public class Refaccion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "IdRefaccion")
    private Integer id;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "IdCategoria")
    private Categoria categoria;

    @Column(name = "Codigo")
    private String codigo;

    @Column(name = "Nombre")
    private String nombre;

    @Column(name = "Marca")
    private String marca;

    @Column(name = "Descripcion")
    private String descripcion;

    @Column(name = "Precio", precision = 12, scale = 2)
    private BigDecimal precio;

    @Column(name = "Existencias")
    private int existencias;

    public void editar(Categoria categoria, String codigo, String nombre, String marca, String descripcion,
            BigDecimal precio, int existencias) {
        this.categoria = categoria;
        this.codigo = codigo;
        this.nombre = nombre;
        this.marca = marca;
        this.descripcion = descripcion;
        this.precio = precio;
        this.existencias = existencias;
    }

    public Integer getId() {
        return id;
    }

    public String getCodigo() {
        return codigo;
    }

    public BigDecimal getPrecio() {
        return precio;
    }

    public int getExistencias() {
        return existencias;
    }

    public void setExistencias(int existencias) {
        this.existencias = existencias;
    }
}
