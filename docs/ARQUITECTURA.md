# 🏗️ Arquitectura de Microservicios - E-Commerce

## ¿Qué son los Microservicios?

Los **microservicios** son un estilo de arquitectura donde una aplicación se divide en 
**servicios pequeños e independientes**, cada uno ejecutándose en su propio proceso 
y comunicándose entre sí a través de HTTP (APIs REST).

### Diferencia con la Arquitectura Monolítica

| Característica | Monolito | Microservicios |
|----------------|----------|----------------|
| Despliegue | Todo junto | Cada servicio por separado |
| Base de datos | Una sola | Una por servicio |
| Escalabilidad | Todo o nada | Individual por servicio |
| Tecnología | Una sola | Puede variar por servicio |
| Equipo | Un equipo grande | Equipos pequeños por servicio |

---

## 📐 Diagrama de Arquitectura

```
                    ┌─────────────────────┐
                    │     CLIENTE          │
                    │  (Navegador / App)   │
                    └──────────┬──────────┘
                               │
                               ▼
                    ┌─────────────────────┐
                    │    API GATEWAY       │
                    │   Puerto: 5000      │
                    │                     │
                    │  Punto de entrada   │
                    │  único para todos   │
                    │  los microservicios │
                    └──┬──────┬──────┬────┘
                       │      │      │
            ┌──────────┘      │      └──────────┐
            ▼                 ▼                  ▼
  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐
  │  PRODUCTO    │  │   CLIENTE    │  │   PEDIDO     │
  │  SERVICE     │  │   SERVICE    │  │   SERVICE    │
  │  Puerto:5001 │  │  Puerto:5002 │  │  Puerto:5003 │
  │              │  │              │  │              │
  │ ┌──────────┐ │  │ ┌──────────┐ │  │ ┌──────────┐ │
  │ │ Models   │ │  │ │ Models   │ │  │ │ Models   │ │
  │ │ Data     │ │  │ │ Data     │ │  │ │ Data     │ │
  │ │ Services │ │  │ │ Services │ │  │ │ Services │ │
  │ │Controllers│ │  │ │Controllers│ │  │ │Controllers│ │
  │ └──────────┘ │  │ └──────────┘ │  │ └──────────┘ │
  │              │  │              │  │              │
  │ [BD Propia]  │  │ [BD Propia]  │  │ [BD Propia]  │
  └──────────────┘  └──────────────┘  └──────────────┘
```

---

## 🔄 Flujo de Comunicación

1. El **Cliente** envía una petición al **API Gateway** (puerto 5000)
2. El **Gateway** identifica a qué microservicio redirigir
3. El **Microservicio** procesa la petición y responde
4. El **Gateway** devuelve la respuesta al cliente

### Comunicación entre Microservicios

El **PedidoService** se comunica con los otros servicios:
- Consulta **ClienteService** para verificar que el cliente existe
- Consulta **ProductoService** para verificar stock disponible

```
PedidoService ──HTTP GET──► ClienteService
     │                        (¿Existe el cliente?)
     │
     └────────HTTP GET──► ProductoService
                            (¿Hay stock?)
```

---

## 📋 Estructura de Capas (por microservicio)

Cada microservicio sigue el patrón de **capas**:

```
┌─────────────────────────────┐
│      Controllers            │  ← Recibe peticiones HTTP (API REST)
│   (Capa de Presentación)    │
├─────────────────────────────┤
│      Services               │  ← Lógica de negocio y validaciones
│   (Capa de Negocio)         │
├─────────────────────────────┤
│      Data / Repository      │  ← Acceso a datos (consultas LINQ)
│   (Capa de Datos)           │
├─────────────────────────────┤
│      Models                 │  ← Clases de dominio (entidades)
│   (Capa de Dominio)         │
└─────────────────────────────┘
```

---

## 🔍 LINQ - Operaciones Usadas en este Ejemplo

### Métodos de LINQ

| Método | Descripción | Ejemplo en el proyecto |
|--------|-------------|----------------------|
| `Where()` | Filtrar elementos | Filtrar productos por categoría |
| `Select()` | Proyectar/transformar | Crear catálogo simplificado |
| `FirstOrDefault()` | Primer elemento o null | Buscar producto por ID |
| `OrderBy()` | Ordenar ascendente | Ordenar por nombre |
| `OrderByDescending()` | Ordenar descendente | Productos más caros |
| `GroupBy()` | Agrupar elementos | Estadísticas por categoría |
| `Sum()` | Sumar valores | Total de inventario |
| `Average()` | Promedio | Precio promedio |
| `Count()` | Contar elementos | Cantidad de productos |
| `Min()` / `Max()` | Mínimo/Máximo | Precio mínimo/máximo |
| `Any()` | ¿Existe alguno? | Verificar stock |
| `Distinct()` | Eliminar duplicados | Categorías únicas |
| `Take()` | Tomar N primeros | Top 5 más caros |
| `SelectMany()` | Aplanar listas | Todos los detalles de pedidos |
| `ThenBy()` | Orden secundario | Ordenar por apellido, luego nombre |
| `Contains()` | Contiene texto | Búsqueda por nombre |

### Dos Sintaxis de LINQ

```csharp
// 1. SINTAXIS DE MÉTODO (Method Syntax) - La más común
var resultado = productos
    .Where(p => p.Precio > 100)
    .OrderBy(p => p.Nombre)
    .Select(p => new { p.Nombre, p.Precio })
    .ToList();

// 2. SINTAXIS DE CONSULTA (Query Syntax) - Estilo SQL
var resultado = from p in productos
                where p.Precio > 100
                orderby p.Nombre
                select new { p.Nombre, p.Precio };
```

---

## 🚀 Cómo Ejecutar

### Prerequisitos
- .NET 8 SDK o superior

### Paso 1: Compilar todo
```bash
cd c:\MICROSERVICIOS
dotnet build MicroserviciosEcommerce.slnx
```

### Paso 2: Ejecutar cada microservicio (en terminales separadas)

**Terminal 1 - Productos:**
```bash
dotnet run --project src/ProductoService
```

**Terminal 2 - Clientes:**
```bash
dotnet run --project src/ClienteService
```

**Terminal 3 - Pedidos:**
```bash
dotnet run --project src/PedidoService
```

**Terminal 4 - API Gateway:**
```bash
dotnet run --project src/ApiGateway
```

### Paso 3: Probar los endpoints

Abre tu navegador y prueba:

| URL | Qué hace |
|-----|----------|
| `http://localhost:5001/api/productos` | Lista productos (LINQ Where + OrderBy) |
| `http://localhost:5001/api/productos/estadisticas` | Estadísticas (LINQ GroupBy + Sum + Average) |
| `http://localhost:5001/api/productos/categoria/Electrónica` | Filtro (LINQ Query Syntax) |
| `http://localhost:5001/api/productos/buscar?termino=laptop` | Búsqueda (LINQ Contains) |
| `http://localhost:5001/api/productos/precio?min=50&max=200` | Rango de precios |
| `http://localhost:5001/api/productos/top/3` | Top 3 más caros (LINQ Take) |
| `http://localhost:5002/api/clientes` | Lista clientes |
| `http://localhost:5002/api/clientes/estadisticas` | Clientes por ciudad (LINQ GroupBy) |
| `http://localhost:5003/api/pedidos` | Lista pedidos |
| `http://localhost:5003/api/pedidos/productos-mas-vendidos` | LINQ SelectMany + GroupBy |
| `http://localhost:5003/api/pedidos/resumen-clientes` | Resumen por cliente |
| `http://localhost:5003/api/pedidos/estadisticas` | Estadísticas completas |
| `http://localhost:5003/api/pedidos/cliente/1/completo` | **Comunicación entre servicios** |
| `http://localhost:5000/api/gateway/salud` | Estado de todos los servicios |
| `http://localhost:5000/api/gateway/productos` | Acceso vía Gateway |
