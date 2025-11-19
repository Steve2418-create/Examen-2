-- Crear base de datos
create database Facturacion
go
use Facturacion
go

-- Tabla de clientes
create table cliente
(
	id int primary key identity(100,100),
	nombre varchar(50) not null,
	telefono varchar(10)null,
	direccion varchar(200)
)

-- Tabla Factura
create table Factura
(
	id int primary key identity(1,1),
	fecha datetime default getdate(),
	cajero varchar(50) not null,
	idcliente int,
	CONSTRAINT FK_IDCLIENTE FOREIGN KEY (idcliente) REFERENCES cliente(id)
)

-- Tabla DetalleFactura
create table DetalleFactura
(
	idDetalle int primary key identity(1,1),
	idFactura int not null,
	articulo varchar(100),
	precio decimal(10,2) not null default 1,
	cantidad int not null default 1,
	subtotal decimal(10,2) not null default 1,
	CONSTRAINT FK_IDFACTURA FOREIGN KEY (idFactura) REFERENCES Factura(id),
	)