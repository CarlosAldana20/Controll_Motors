USE Empres_WX;

--SE CREAR tb_Oficinas
CREATE TABLE oficinas (
    oficina  INT PRIMARY KEY,
    ciudad   VARCHAR(30),
    region   VARCHAR(30),
    dir      INT,
    objetivo DECIMAL(12,2),
    ventas   DECIMAL(12,2)
);
--SE INSERTAN DATOS EN LA TABLA tb_Oficinas
INSERT INTO oficinas (oficina, ciudad, region, objetivo, ventas) VALUES
(1, 'Huauchinango',        'Sierra Norte de Puebla', 500000.00, 486300.00),
(2, 'Xicotepec de Juárez', 'Sierra Norte de Puebla', 300000.00, 312500.00),
(3, 'Zacatlán',            'Sierra Norte de Puebla', 250000.00, 198750.00),
(4, 'Puebla',              'Puebla Centro',          800000.00, 754200.00);


--Se crea tabla RepVentas
CREATE TABLE repventas (
    num_empl    INT PRIMARY KEY,
    nombre      VARCHAR(50),
    edad        INT,
    oficina_rep INT REFERENCES oficinas(oficina),
    titulo      VARCHAR(30),
    contrato    DATE,
    director    INT REFERENCES repventas(num_empl),
    cuota       DECIMAL(12,2),
    ventas      DECIMAL(12,2)
);
--Se insertan datos en la tabla RepVentas
INSERT INTO repventas (num_empl, nombre, edad, oficina_rep, titulo, contrato, director, cuota, ventas) VALUES
(110, 'Fernando Islas Bautista',         52, 4, 'Vicepresidente de Ventas', '2010-03-01', NULL, 800000.00, 754200.00),
(101, 'Miguel Ángel Torres Ramírez',     45, 1, 'Gerente de Oficina',       '2014-06-15', 110,  500000.00, 486300.00),
(105, 'Laura Patricia Sánchez Domínguez',41, 2, 'Gerente de Oficina',       '2015-09-10', 110,  300000.00, 312500.00),
(108, 'José Luis Hernández Cruz',        47, 3, 'Gerente de Oficina',       '2013-01-20', 110,  250000.00, 198750.00),
(102, 'Ana Karen Martínez Flores',       29, 1, 'Representante de Ventas',  '2019-04-02', 101,  55000.00,  57100.00),
(103, 'Roberto Carlos Pérez Gómez',      34, 1, 'Representante de Ventas',  '2018-11-08', 101,  25000.00,  21200.00),
(104, 'Guadalupe Flores Rivera',         38, 1, 'Representante de Ventas',  '2017-02-14', 101,  18000.00,  18800.00),
(106, 'Claudia Ortega Salazar',          31, 2, 'Representante de Ventas',  '2020-05-20', 105,  15000.00,  14600.00),
(107, 'Iván Mendoza Reyes',              27, 2, 'Representante de Ventas',  '2021-08-01', 105,  8000.00,   7200.00),
(109, 'Diana Laura Contreras Vázquez',   36, 3, 'Representante de Ventas',  '2016-07-11', 108,  50000.00,  55350.00),
(111, 'Jorge Alberto Reyes Núñez',       33, 4, 'Representante de Ventas',  '2019-10-03', 110,  20000.00,  25400.00);

--Se crea tabla tb_Clientes
CREATE TABLE clientes (
    num_clie       INT PRIMARY KEY,
    empresa        VARCHAR(50),
    rep_clie       INT REFERENCES repventas(num_empl),
    limite_credito DECIMAL(12,2)
);

-- Se insertan datos en la tabla tb_Clientes
INSERT INTO clientes (num_clie, empresa, rep_clie, limite_credito) VALUES
(201, 'Beneficio de Café La Sierra',              102, 150000.00),
(202, 'Viveros y Orquídeas Huauchinango',         103, 90000.00),
(203, 'Ferretería La Huasteca',                   104, 120000.00),
(204, 'Hotel Mirador del Valle',                  102, 200000.00),
(205, 'Textiles y Bordados Xicotepec',            106, 80000.00),
(206, 'Restaurante El Portal Serrano',             107, 60000.00),
(207, 'Distribuidora de Abarrotes Zacatlán',       109, 175000.00),
(208, 'Artesanías La Cascada',                     109, 50000.00),
(209, 'Refaccionaria y Motopartes Sierra Norte',   111, 130000.00),
(210, 'Papelería y Librería Central Huauchinango', 103, 70000.00);

--Se crea la tabla tb_Productos
CREATE TABLE productos (
    id_fab      VARCHAR(10),
    id_producto VARCHAR(10),
    descripcion VARCHAR(50),
    precio      DECIMAL(12,2),
    existencias INT,
    PRIMARY KEY (id_fab, id_producto)
);

--Se insertan datos en la tabla tb_Productos
INSERT INTO productos (id_fab, id_producto, descripcion, precio, existencias) VALUES
('SNT', 'P001', 'Sistema de punto de venta básico',        8500.00,  15),
('SNT', 'P002', 'Impresora térmica de tickets',             1800.00,  25),
('SNT', 'P003', 'Lector de código de barras',                950.00,  40),
('COM', 'P001', 'Laptop 15" 8GB RAM',                      12500.00,  10),
('COM', 'P002', 'Computadora de escritorio para oficina',   9800.00,  12),
('COM', 'P003', 'Impresora multifuncional láser',           4200.00,  18),
('OFI', 'P001', 'Software de contabilidad (licencia anual)',3500.00, 999),
('OFI', 'P002', 'Sistema de inventarios para negocio',      5200.00, 999),
('OFI', 'P003', 'Router Wi-Fi para negocio',                 1200.00,  30);

--Se crea la tabla tb_Pedidos
CREATE TABLE pedidos (
    num_pedido   INT PRIMARY KEY,
    fecha_pedido DATE,
    clie         INT REFERENCES clientes(num_clie),
    rep          INT REFERENCES repventas(num_empl),
    fab          VARCHAR(10),
    producto     VARCHAR(10),
    cant         INT,
    importe      DECIMAL(12,2),
    FOREIGN KEY (fab, producto) REFERENCES productos(id_fab, id_producto)
);
-- Se insertan datos en la tabla tb_Pedidos
INSERT INTO pedidos (num_pedido, fecha_pedido, clie, rep, fab, producto, cant, importe) VALUES
(301, '2026-01-15', 201, 102, 'SNT', 'P001', 1, 8500.00),
(302, '2026-01-20', 202, 103, 'OFI', 'P002', 1, 5200.00),
(303, '2026-02-03', 203, 104, 'COM', 'P003', 2, 8400.00),
(304, '2026-02-10', 204, 102, 'COM', 'P001', 3, 37500.00),
(305, '2026-02-18', 205, 106, 'OFI', 'P003', 4, 4800.00),
(306, '2026-03-02', 206, 107, 'SNT', 'P002', 2, 3600.00),
(307, '2026-03-11', 207, 109, 'COM', 'P002', 5, 49000.00),
(308, '2026-03-25', 208, 109, 'SNT', 'P003', 3, 2850.00),
(309, '2026-04-05', 209, 111, 'COM', 'P003', 2, 8400.00),
(310, '2026-04-14', 210, 103, 'OFI', 'P001', 1, 3500.00),
(311, '2026-04-30', 201, 102, 'SNT', 'P002', 3, 5400.00),
(312, '2026-05-08', 202, 103, 'COM', 'P001', 1, 12500.00),
(313, '2026-05-19', 203, 104, 'OFI', 'P002', 2, 10400.00),
(314, '2026-06-02', 204, 102, 'SNT', 'P003', 6, 5700.00),
(315, '2026-06-15', 207, 109, 'OFI', 'P001', 1, 3500.00),
(316, '2026-07-01', 205, 106, 'COM', 'P002', 1, 9800.00),
(317, '2026-07-20', 209, 111, 'SNT', 'P001', 2, 17000.00),
(318, '2026-08-05', 206, 107, 'OFI', 'P003', 3, 3600.00);



--consultas 
--1. LISTADO DE LOS NOMBRE, OFICINAS, FECHAS DE CONTRATO DE TODOS LOS VENDEDORES.
SELECT * FROM RepVentas;
SELECT nombre, oficina_rep, contrato FROM RepVentas;

--2. CONSULTAR EL NOMBRE, CUOTA Y VENTAS DEL VENDEDORNUMERO 107
SELECT num_empl, nombre, cuota, ventas FROM RepVentas WHERE num_empl = 107;

--3. LISTA DE NOMBRES Y FECHA DE CONTRATO DE LOS VENDEDORES QUE TIENEN VENTAS SUPERIORES A 75.000.00
SELECT nombre, contrato , ventas FROM RepVentas WHERE ventas > 75000.00;

--4. LISTA DE LAS REGIONES DONDE SE UBICAN LAS OFICINAS
SELECT region FROM oficinas;

--5. LISTA DE LAS REGIONES QUE SE TIENEN FILTRANDO LOS NOMBRES REPETIDOS
SELECT DISTINCT region FROM oficinas;

--6. LISTA DE LA POBLACION, REGION Y VENTS DE CADA OFICINA DE VENTAS
SELECT ciudad, region, ventas FROM oficinas;

--7. LISTA DE LA CIUDAD, REGION Y EL RESULTADO DE LAS VENTAS PARA CADA OFICINA
SELECT ciudad, region, ventas - objetivo AS resultado FROM oficinas;

--8. RESULTADO DE ELEVAR LA CUOTA DE VENTAS UN 3% A CADA VENDEDOR
SELECT * FROM RepVentas;
SELECT nombre, cuota, ventas,(cuota +(cuota * 0.03)) AS nueva_cuota FROM RepVentas;

--9. VALOR DEL INVENTARIO DE CADA PRODUCTO
SELECT descripcion, precio, existencias, (precio * existencias) AS valor_inventario FROM productos;

--9.1 PROMEDIO TOTAL DE VENTAS
SELECT AVG(ventas) AS promedio_ventas FROM RepVentas;

--10. Mes y año de contrato de cada vendedor.
SELECT nombre, contrato(MONTH FROM contrato) AS mes_contrato, EXTRACT(YEAR FROM contrato) AS año_contrato FROM RepVentas;
SELECT nombre, contrato from repventas;
--11. LISTA DE VENTAS PARA CADA CIUDAD
SELECT ciudad,ventas AS total_ventas FROM oficinas;

--12. TODOS LOS DATOS PARA LA TABLA OFICINAS
SELECT * FROM oficinas;

--13. LISTA DE OFICINAS DONDE LAS VENTAS EXCEDAN EL OBJETIVO
SELECT ciudad, region, ventas, objetivo FROM oficinas WHERE ventas > objetivo;

--14. LISTA EL NOMBRE, VENTAS Y CUOTA DEL EMPLEADO 105
SELECT nombre, ventas, cuota FROM RepVentas WHERE num_empl = 105;

--15. LISTA DE EMPLEADOS QUE ESTAN DIRIGIDOS POR EL EMPLEADO NUMERO 104
SELECT nombre, director FROM RepVentas WHERE director = 104;

--16. LISTA DE LOS VENDEDORES CONTRATADOS ANTES DE 1998.
SELECT nombre, contrato FROM RepVentas WHERE contrato < '1998-01-01';

--17. Lista de las oficinas cuyas ventas estan por debajo del 75% del objetivo.
SELECT dir, ciudad, objetivo from Oficinas where ventas < (objetivo + .75);

--18. LISTA DE LAS OFICINAS QUE NO SE ENCUENTREN EN LA REGION CENTRO
SELECT ciudad, region
from oficinas
WHERE region != 'Centro';

--19. SELECCIONAR EL NOMBRE Y LIMITE DE CREDITO DEL CLIENTE 2107
SELECT num_clie, limite_credito from clientes where num_clie = 2107;

--20. Lista de vendedores que no superan sus cuotas
SELECT num_empl, nombre, cuota, ventas from RepVentas where ventas <= cuota;

--21 Lista de vendedores que superan sus cuotas
SELECT num_empl, nombre, cuota, ventas from RepVentas where ventas > cuota;

--22. Mostrar la relacion de pedidos entre 2 fechas (01/10/1999 y 31/12/1999)
SELECT num_pedido,fecha_pedido, importe from pedidos 
WHERE (fecha_pedido >= '01/10/1999'  AND fecha_pedido <= '31/12/1999');

SELECT num_pedido,fecha_pedido, importe from pedidos 
where fecha_pedido
BETWEEN '01/10/1999'  AND '31/12/1999';

--23. Mostrar las listas de pedidos en que el immporte se encuentra entre 20,000 y 29,999
SELECT num_pedido, importe from pedidos 
where importe
between 20000.00 AND 29999.00;

--24. Lista de vendedores cuyas ventas no estan entre el 75% y el 150% de su cuota
Select num_empl, nombre, ventas, cuota from repventas
where ventas
not BETWEEN (.75* cuota) AND (1.5 *cuota); 

--25. Mostrar los pedidos obtenidos por cuatro vendedores especificos 101, 103, 107,109
SELECT num_pedido, rep, importe from pedidos
where rep
in (101, 103, 107,109);

--26. lISTA DE LOS VENDEDORES DE LAS OFICINAS 11, 13 Y 22
SELECT num_empl, nombre, oficina_rep from repventas
where oficina_rep
in (11, 13, 22);

--27. LIMITE DEL CREDITO DE LA EMPRESA "AFS S.A." /  "S.A."
SELECT num_clie, empresa, limite_credito from clientes
where empresa = 'AFS S.A.';

SELECT num_clie, empresa, limite_credito from clientes --QUE SE PAREZCA AH
where empresa like '%S.A.%';

--28. LISTA DE VENDEDORES CON APELLIDO MARTINEZ .
SELECT num_empl, nombre from repventas
where nombre like '% Martinez';

--29. LISTA DE VENDEDORES QUE AUN NO TIENEN ASIGNADA UNA OFICINA
SELECT num_empl, nombre, oficina_rep from repventas
where oficina_rep is null;

--30. Lista de todos los vendedores que tienen asignada una oficina
SELECT num_empl, nombre, oficina_rep from repventas
where oficina_rep is not null;

--31. MOSTRAR LOS VENDEDORES QUE ESTAN POR DEBAJO DE LA CUOTA Y CON VENTAS INFERIORES A 20,000.00
SELECT num_empl, nombre, cuota, ventas from repventas
where ventas < cuota and ventas < 20000.00;

--32. mostrar los vendedores que estan por debajo de la cuota  o con ventas inferiores a 30,000.00
SELECT num_empl, nombre, cuota, ventas from repventas
where ventas < cuota or ventas < 30000.00;

--33. Mostrar los vendedores que estan por debajo de la cuota y con ventas no superiores a 5,000.00
SELECT num_empl, nombre, cuota, ventas from repventas
where ventas < cuota and ventas <= 5000.00;

-------------------TAREA
--34. LISTAR LOS VENDEDORES CON VENTAS INFERIORES A LA CUOTA Y CON LA EDAD MAYOR A 45 AÑOS
SELECT num_empl, nombre, cuota, ventas, edad from repventas
where ventas < cuota and edad > 45;

--35. MOSTRAR LAS VENTAS DE CADA OFICINA ORDENADAS EN ORDEN ALFABETICO POR REGION Y DENTRO DE CADA REGION POR CIUDAD EN QUE LAS VENTAS SEAN SUPERIORES A 50,000.00
SELECT ciudad, region, ventas from oficinas
where ventas > 50000.00
order by region, ciudad;

--36. LISTA DE LAS OFICINAS CLASIFICADAS EN ORDEN DESCENDENTE DE VENTAS
SELECT * from oficinas
order by ventas desc;

--37. LISTA DE LAS OFICINAS CLASIFICADAS EN ORDEN DESCENDENTE DE RENDIMIENTO DE VENTAS
SELECT ciudad, region, ventas, objetivo, (ventas - objetivo) AS rendimiento from oficinas
order by rendimiento desc;

--38. LISTA DE TODOS LOS PRODUCTOS DONDE EL PRECIO DEL PRODUCTO EXCEDA DE 2,000.00 
SELECT id_fab, id_producto, descripcion, precio from productos
where precio > 2000.00;

--39. LISTA DE TODOS LOS PRODUCTOS EN DONDE EL PRECIO DEL PRODUCTO EXCEDA DE 2,000.00 , 
--O EN DONDE MAS DE 30,000.00 DEL PRODUCTO HAYAN SIDO ORDENADOS EN UN SOLO PEDIDO
SELECT id_fab, id_producto, precio FROM productos
WHERE precio > 2000.00 OR id_producto 
IN (SELECT producto FROM pedidos GROUP BY producto HAVING SUM(cant) > 30000);

--40. LISTAS TODOS LOS PEDIDOS MOSTRANDO SU NUMERO, IMPORTE, NOMBRE DEL CLIENTE Y EL LIMITE DEL CLIENTE
SELECT num_pedido, importe, empresa, limite_credito
FROM pedidos, clientes
WHERE pedidos.clie = clientes.num_clie;



------------CONSULTAS "MULTITABLA"
--Como usar mas de una tabla
--41. LISTA DE TODOS LOS VENNDEDORES DE LAS OFICINAS CON EL OBJETIVO IGUAL O SUPEROR A 60,000.00 MOSTRANDO LA CIUDAD Y REGION DONDE TRABAJAN
SELECT nombre, ciudad, region, objetivo
FROM repventas, oficinas
WHERE repventas.oficina_rep = oficinas.oficina AND oficinas.objetivo >= 60000

--41.LISTA DE LOS VENDEDORES, LA CIUDAD Y REGION DONDE TRABAJAN
SELECT nombre, ciudad, region
FROM repventas, oficinas    
WHERE repventas.oficina_rep = oficinas.oficina;

--42. LISTA DE TODOS LOS PEDIDOS MOSTRANDO LOS IMPORTES Y LAS DESCRIPCIONES DEL PRODUCTO
SELECT num_pedido, importe, descripcion
FROM pedidos, productos
WHERE pedidos.fab = productos.id_fab AND pedidos.producto = productos.id_producto;

--44. lista de los pedidos superiores a 25,000.00 incluyendo el nombre del vededor que tomo el pedido y el cliente que lo solicito
SELECT num_pedido, importe, nombre, empresa
FROM pedidos, repventas, clientes
WHERE pedidos.rep = repventas.num_empl AND pedidos.clie = clientes.num_clie AND pedidos.importe > 25000.00;

--45. Lista de los ´pedidos superiores a 2500 incluyendo el nombre del cliente que remitio el pedido y el nombre del vendedor asignado a ese pedido o cliente
SELECT num_pedido, importe, empresa, nombre
FROM pedidos, clientes, repventas 
WHERE pedidos.clie = clientes.num_clie AND pedidos.rep = repventas.num_empl AND pedidos.importe > 2500.00;

--46. LISTA DE LOS PEDIDOS SUPERIORES A 25,000 , IINCLUYENDO EL NOMBRE DEL CLIENTE QUE REMITIO EL PEDIDO, EL VENDEDOR ASOCIADO AL CLIENTE Y LA OFICINA DODNE TRABAJA.
SELECT num_pedido, importe, empresa, nombre, ciudad, region
FROM pedidos, clientes, repventas, oficinas
WHERE pedidos.clie = clientes.num_clie 
AND pedidos.rep = repventas.num_empl 
AND repventas.oficina_rep = oficinas.oficina 
AND pedidos.importe > 25000.00;

--47. VER LOS PEDIDOS RECIBIDOS EN LOS DIAS EN QUE UN VENDEDOR FUE CONTRATADO.
SELECT num_pedido, importe, fecha_pedido, nombre, contrato
from pedidos, repventas
WHERE pedidos.fecha_pedido = repventas.contrato;

--48. LISTA LOS VENDEDORES Y OFICINAS DONDE LA CUOTA DEL VENDEDOR ES SUPERIOR AL 50% DEL OBJETIVO DE LA OFICINA
SELECT nombre, ciudad, cuota, objetivo
FROM repventas, oficinas
WHERE repventas.cuota > (0.5 * oficinas.objetivo) AND repventas.oficina_rep = oficinas.oficina; 

--49. LISTA DEL NOMBRE, LAS VENTAS Y LAS OFICINAS DE CADA VENDEDOR
SELECT nombre, repventas.ventas, ciudad, region
FROM repventas, oficinas
WHERE repventas.oficina_rep = oficinas.oficina;

--50. INFORME SOBRE TODOS LOS VENDEDORES Y LAS OFICINAS EN DONDE TRABAJAN.
SELECT nombre, ciudad, region, objetivo, repventas.ventas
FROM repventas, oficinas
where repventas.oficina_rep = oficinas.oficina;

--51. COMPRAS Y VENTAS TOTALES DE TODOS LOS VENDEDORES
select SUM(cuota) as TOTAL_CUENTAS, SUM(ventas) as TOTAL_VENTAS 
from repventas;

--53. TOTAL DE PEDIDOS ACEPTADOS POR UN EMPLEADO ESPECIFICO "Fernando Islas Bautista"
SELECT SUM(importe) as importe_Pedidos
FROM pedidos, repventas
WHERE nombre = 'Fernando Islas Bautista' and pedidos.rep = repventas.num_empl;

--54. Precio promedio de los productos de fabricantes 'ACI'
SELECT  AVG(precio) as PromedioProductos_ACI
FROM productos
WHERE id_fab = 'ACI'

--55. Cuotas minima y maxima asignadas a los vendedores.
select min(cuota), max(cuota) 
from repventas

--56. Fecha del pedido mas antiguo en la base de datos.
select min(fecha_pedido) from pedidos;

--57. Mejor rendimiento de todos los vendedores.
select max(100 * ventas/cuota) as Rendimiento_Ventas from repventas;

--58. Primer y ultimo vendedore por orden alfabetico
select min(nombre), max(nombre) from repventas

--COUNT--
--59. Cuantos clientes existen en el registo. (Numero de clientes)
select count(num_clie) from clientes;

--60. Numero de vendedores que supera su cuota
select count(num_empl) from repventas
where ventas>cuota;

--61. Numero de pedidos de mas de 25000
select count(importe) from pedido
where importe > 25000;

--62. Numero de pedidos de mas de 25000. (Reemplazar 'importe' por '*' el asterisco selecciona las filas afectadas)
select count(*) as Numero_Pedidos from pedido
where importe > 25000;

--GROUP BY
--63. Rango de cuotas asignadas a cada oficina.
select oficina_rep, min(cuota), max(cuota) from repventas
group by oficina_rep;

--64. Numero de vendedores asignados a cada oficina
select oficina_rep, count(*) from repventas
group by oficina_rep;

--65. Pedidos totales por cliente y vendedor
select rep, clie, sum(importe), count (*) from pdido
group by clie, rep;

--66. Pedidos totales por cada vendedor
select num_empl, nombre, sum(importe) from pedidos, repventas
group by num_empl, nombre;

--CLAUSULA HAVING

--67. Tamaño de pedido promedio por vendedor para vendedores con pedidos totales de mas de 3000
SELECT rep, AVG (importe), SUM(importe)
FROM pedidos
group by rep
HAVING SUM(importe)>30000;

--68. CUOTA TOTAL Y VENTAS TOTALES PARA TODOS LOS VENDEDORES DE UNA OFICINA EN OFICINAS CON 2 O MAS PERSONAS
SELECT ciudad, SUM(cuotas) , SUM(repventas.ventas)
FROM oficinas, repventas
WHERE oficinas.oficina = repventas.oficinas
GROUP BY count (*), >= 2;

--PRECIOS EXISTENCIAS Y CANTIDAD TOTAL DE LOS PEDIDOS DE CADA PRODUCTO PARA LOS CUALES LA CANTIDAD TOTAL PEDIDA ES SUPERIOR AL 75% DE LAS EXISTENCIAS
SELECT descripcion, precio, existencias, SUM(cantidad) as Total
FROM productos, pedidos
WHERE productos.id_fab = pedidps.productos
GROUP BY id_fab, id_producto, descripcion, precio, existencias
HAVING SUM(cantidad) > (.75 * existencias)
ORDER BY existencias desc

--SUBCONSULTAS Y SUBCONSULTAS ANIDADAS
--70. LISTA DE LAS OFICINAS EN DONDE LAS VENTAS DE LA OFICINAS ES INFERIOR AL 50% 
-- DE LA SUMA DE LAS CUOTAS DE LOS VENDEDORES DE LA OFICINA

SELECT oficinas, ciudad
FROM oficinas
WHERE ventas < (select SUM(cuotas) * 0.5 from repventas where repventas, oficinas, id_oficina

--71. LISTA DE LOS VENDEDORES CON CUOTA IGUAL O SUPERIOR AL OBJETIVO DE ALICANTE 
select nombre, cuota
from ventas
where cuota > (select objetivo;

select objetivo
from oficinas
where ciudad= 'ALICANTE');


--72. ciudades con ventas inferiores al 50% de la sua de las cuotas de los vendedores asignado a dicha ciudad
select ciudad
from oficinas
where ventas< (select .5 * SUM(cuota)
from repventas
where repventas.oficinas = oficinas.idOficina)

--73. lista de los clientes atendidos por belen aguirre
SELECT num_clie, empresa
FROM clientes
WHERE rep_clie = (SELECT num_empl
FROM repventas
 WHERE nombre = 'Ana Karen Martínez Flores');

--74. lisa de los productos del fabricante ACI para los cuales las existencias superan a las existencias del producto ACI_4104
SELECT id_fab, id_producto, descripcion, existencias
FROM productos
WHERE id_fab = 'SNT'
AND existencias > (SELECT existencias
FROM productos
 WHERE id_fab = 'SNT' AND id_producto = 'P001');

--75. LISTA DE LOS VENDEDORES QUE TRABAJAN EN OFICINAS QUE SUPERAN SU OBJETIVO DE VENTAS 
SELECT num_empl, nombre, oficina_rep
FROM repventas
WHERE oficina_rep IN (SELECT oficina
FROM oficinas
WHERE ventas > objetivo);

--76. LISTA DE LOS CLIENTES QUE HAN EMITIDO PEDIDOS DEL FABRICANTE ACI CON PRODUCTOS QUE EMPIEZAN POR 4100 ENTRE ENERO Y JUNIO DL 2000
SELECT num_clie, empresa
FROM clientes
WHERE num_clie IN (SELECT clie
FROM pedidos
WHERE fab = 'SNT'
AND producto LIKE 'P00%'
AND fecha_pedido BETWEEN '2026-01-01' AND '2026-06-30');

--77. LIOSTA DE LOS PRODUCTOS PARA LOS CUALES SE HAN RECIBIDO UN PEDIDO MAYOR O IGUAL A 25000
SELECT id_fab, id_producto, descripcion
FROM productos
WHERE EXISTS (SELECT 1
FROM pedidos
WHERE pedidos.fab = productos.id_fab
AND pedidos.producto = productos.id_producto
AND pedidos.importe >= 25000.00);

--81. Lista de los vendedores cuyo tamaño de pedido medio para productos fabricados con ACII es superior al tamaño de pedido MEDIO GLOBAL
 SELECT nombre, AVG(importe)
 FROM repventas, pedidos
 WHERE repventas.empleado = pedidos.rep and  pedidos.fab = 'ACI'
 GROUP BY nombre 
HAVING AVG(importe) >  (SELECT AVG(importe)
FROM pedidos)

---OPERADOR SET
--UPDATE nombre_tabla SET atributo, atributo WHERE

--modificar el limite de credito que tiene la empresa "PINO. S.L" y asignarle como vendedor representante el 109

SELECT * FROM clientes where empresa = 'PINO. S.L'

UPDATE clientes SET limite_credito = 60000, rep_clie. = 109
where empresa = 'PINO S.L';

--reducir la cuota de los representantes de ventas de la oficina un 10% y cambiarles de oficina para que pasen a ser miembros de la oficina 11

UPDATE repventas
SET oficina_rep=11, cuota = cuoota * 0.9 

--ah habido una confusion y los clientes de los empleados 105, 106 y 107 fueron en realidad atendidos por el empleado numero 102 modificar esta informacion en la base de datos
update clientes set rep_clie = 102
where rep_clie in()105,106,107;

--VISTAS, tabla virtual en la base de datos cuyo contenido esta definido poor la consulta
--CREATE VIEW nombre_de_lavista AS consulta;

--Un director de ventas vea solamente las filas de la tabla repventas correspondientes a los vendedores de la region del directoe


CREATE view VendedoresEste as select * from  repventas
where oficina_rep in(select oficina 
from oficinas
where region = 'ESTE')
GO
--Crear vistas 

--creacion de una vista que contiene unicamente las oficinas de la region ESTE

CREATE VIEW OficinasEste AS
SELECT * FROM oficinas
WHERE region = 'ESTE';
GO
SELECT * FROM OficinasEste;

--CREACION DE UNA VISTA PARA SOLEDAD MARTINEZ, EMPLEADA 102 QUE CONTIENE SOLAMENTE LOS PEDIDOS REMITIDOS POR CLIENTES ASIGNADOS A ELLA

CREATE VIEW PedidosSoledad AS
SELECT * FROM pedidos   
WHERE clie IN (SELECT num_clie FROM clientes
WHERE rep_clie = 102);
GO
SELECT * FROM PedidosSoledad;
-- CREACION DE UNA VISTA QUE MUESTRA AQUELLOS CLIENTES QUE TIENEN MAS DE 30000 EN PEDIDOS

CREATE VIEW ClientesPedidos AS
SELECT * FROM clientes
WHERE num_clie IN (SELECT clie FROM pedidos GROUP BY clie HAVING SUM(
importe) > 30000);
GO
SELECT * FROM ClientesPedidos;

--HACER QUE EL DEPARTAMENTO DE PROCESAMIENTO DE PEDIDOS SOLO PUEDAN ACCEDER AL NUMERO DE EMPLEADO SU NOMBRE Y ASIGNACION DE OFICINA DE CADA VENDEDOR, PUES ESA INFORMACION NECESARIA PARA PROCESAR CORRECTAMENTE AL PEDIDOS PERO NO HAY NECESIDAD DE QUE ACCEDA AL TOTAL DE VENTAS REALIZADAS O A LA CUOTA TOTAL

CREATE VIEW VendedoresPedidos AS
SELECT num_empl, nombre, oficina_rep FROM repventas;

SELECT * FROM VendedoresPedidos;

--CREACION DE UNA VISTA DE LA TABLA OFICINAS
CREATE VIEW OficinasVentas AS
SELECT ciudad, region, ventas FROM oficinas;

SELECT * FROM OficinasVentas;

--Creacion de una vista de la tabla pedidos con nombres en vez de codigos (NUMERO DE PEDIDO, EMPRESA(NOMBRE) Y VENDEDOR

CREATE VIEW vInfoPedidos (num_pedido, empresa, nombre, importe) AS
SELECT num_pedido,empresa, nombre,importe
FROM pedidos, clientes, repventas
where pedidos.clie = clientes.num_clie and pedidos.rep = repventas.num_empl;

select * from vInfoPedidos;

--MOSTRAR USUARIOS DE UNA BASE DE DATOS
GO 
SELECT * FROM sys.database_principals
--LOS UUSUARIOS PUEDEN TENER O PERTENECER A DIFERENTES ROLES. y todos los usuarios son miembros del rol, public, el ligin sa, esta asignado al usuario dbo en todas las bases de datos. 
USE Empres_WX
select * from sys.database_principals 

--que esquemas tenemos
SELECT * FROM sys.schemas

--crear esquema para administrar la base de datos
CREATE SCHEMA usuariosAdmin;

CREATE TABLE usuariosAdmin.tbUsuarios (
    idUsuario int PRIMARY KEY not null  identity(1,1),
    usuario nvarchar (10) not null unique,
    pass nvarchar (200) not null,
    nombre nvarchar (50) not null,
    apellidos nvarchar (50) not null,
    activo bit not null
);



--Hacer id usuario que sea identity.
ALTER TABLE usuariosAdmin.tbUsuarios
ALTER COLUMN idUsuario ADD IDENTITY(1,1);

--Crear registros id_usuarios=  identity    usuario= admin     pass= 12345     nombre= Administrador      apellidos=  Admin1    activo=true , asi con el 2 hasta 6 registros
INSERT INTO usuariosAdmin.tbUsuarios (usuario, pass, nombre, apellidos, activo) VALUES
('user1', 'password1', 'Usuario', 'Uno', 1),
('user2', 'password2', 'Usuario', 'Dos', 1),
('user3', 'password3', 'Usuario', 'Tres', 1),
('user4', 'password4', 'Usuario', 'Cuatro', 1),
('user5', 'password5', 'Usuario', 'Cinco', 1),
('user6', 'password6', 'Usuario', 'Seis', 1);

---LOGIN--- 
--GERENTE
use Empres_WX;
CREATE LOGIN AdminGerente
WITH PASSWORD = 'contraseñaGerente1';

--JEFE
CREATE LOGIN jefeOficina 
WITH PASSWORD = 'contraseñajefe1';

CREATE USER admin1 FOR LOGIN jefeOficina;

--Para provocar un error envia un dato fantasmam porejemplo el user8 pero 


use Empres_WX;

-- 1. Tabla de bitácora
CREATE TABLE usuariosAdmin.tbBitacoraUsuarios
(
    idBitacora        INT IDENTITY(1,1) PRIMARY KEY,
    idUsuarioAfectado INT NOT NULL,
    usuarioAfectado   NVARCHAR(50)  NOT NULL,
    AccionRealizada   NVARCHAR(15)  NOT NULL,
    detalleCambio     NVARCHAR(250) NOT NULL,
    fechaHora         DATETIME      NOT NULL DEFAULT GETDATE(),
    usuarioSistema    NVARCHAR(100) NOT NULL DEFAULT SUSER_SNAME() -- usuario de SQL que ejecutó la acción
);
GO

-- 2. Trigger
CREATE OR ALTER TRIGGER usuariosAdmin.tbAuditoriaUsuarios
ON usuariosAdmin.tbUsuarios
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT: hay filas en INSERTED y no en DELETED
    IF EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO usuariosAdmin.tbBitacoraUsuarios
            (idUsuarioAfectado, usuarioAfectado, AccionRealizada, detalleCambio)
        SELECT
            i.idUsuario,
            i.usuario,
            'Insertar',
            CONCAT('Se registró un nuevo usuario: ', i.nombre, ' ', i.apellidos)
        FROM inserted i;
    END

    -- DELETE: hay filas en DELETED y no en INSERTED
    IF EXISTS (SELECT 1 FROM deleted) AND NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        INSERT INTO usuariosAdmin.tbBitacoraUsuarios
            (idUsuarioAfectado, usuarioAfectado, AccionRealizada, detalleCambio)
        SELECT
            d.idUsuario,
            d.usuario,
            'Eliminar',
            CONCAT('Se eliminó definitivamente al usuario: ', d.nombre, ' ', d.apellidos)
        FROM deleted d;
    END

    -- UPDATE: hay filas en INSERTED y en DELETED
    IF EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO usuariosAdmin.tbBitacoraUsuarios
            (idUsuarioAfectado, usuarioAfectado, AccionRealizada, detalleCambio)
        SELECT
            i.idUsuario,
            i.usuario,
            'Actualizar',
            ISNULL(NULLIF(CONCAT(
                CASE WHEN d.activo <> i.activo
                     THEN 'Cambio estado activo: de '
                          + CASE d.activo WHEN 1 THEN 'Activo' ELSE 'Inactivo' END
                          + ' a '
                          + CASE i.activo WHEN 1 THEN 'Activo' ELSE 'Inactivo' END + '. '
                     ELSE '' END,
                CASE WHEN d.pass <> i.pass
                     THEN 'Actualizó su contraseña. '
                     ELSE '' END,
                CASE WHEN d.usuario <> i.usuario
                     THEN 'Cambio de usuario: de ' + d.usuario + ' a ' + i.usuario + '. '
                     ELSE '' END
            ), ''), 'Actualizó datos generales (Nombre/Apellido)')
        FROM inserted i
        INNER JOIN deleted d ON i.idUsuario = d.idUsuario;
    END
END;
--PRUEBA DEL DISPARADOR
EXEC usuariosAdmin.spInsInsertarUsuarioSeguro 'Admin88', 'Trigger', 'Apellidos', 'Admin';
--EJECUTAMOS EL PROCEDIMIENTO ALMACENADO SI EXISTE
SELECT * FROM usuariosAdmin.tbUsuarios;
SELECT * FROM usuariosAdmin.tbBitacoraUsuarios;


--ACTUALIZAR UN REGISTRO
UPDATE usuariosAdmin.tbUsuarios
set pass = '54321'
where usuario='Admin88';

--Prueba eliminar
delete from usuariosAdmin.tbUsuarios
where usuario ='admin88';
