# Sistema de Órdenes - Reto 2 .NET 9

Un proyecto de práctica para manejar órdenes de compra usando .NET 9. Está organizado con Clean Architecture.

## Por qué estos nombres

**LmsR2.Commerce:**
- **LmsR2** = Learning Management System Reto 2 (parte de mi aprendizaje)
- **Commerce** = Comercio/órdenes (dice exactamente lo que hace)

**Los controladores actuales:**
- **OrdersController** - Crear y consultar órdenes
- **AddItemToOrderController** - Agregar productos a órdenes  
- **ProductsController** - Ver productos disponibles
 

## Qué hace
Este es un sistema que te permite crear órdenes, agregarles productos, y consultar tanto las órdenes que tienes como los productos.
 

## Qué usa

El proyecto está construido en .NET 9 en ASP.NET Core, xUnit para las pruebas, y Swagger para poder probar los endpoints.

## Cómo usarlo

```bash
# Compilar
dotnet build
 
# Ejecutar la aplicación
dotnet run --project src/LmsR2.Commerce.Api --launch-profile http

# La aplicación estará disponible en: http://localhost:5086/swagger
```
 

## Endpoints disponibles

| Método | URL | Qué hace |
|--------|-----|----------|
| POST | `/api/Commerce/Orders` | Crear una orden nueva |
| GET | `/api/Commerce/Orders` | Ver todas las órdenes |
| POST | `/api/Commerce/Orders/AddItem` | Agregar producto a orden (OrderId en JSON) |
| GET | `/api/Commerce/Products` | Ver productos disponibles |

## Ejemplo de uso

**1. Crear una orden:**
```json
POST /api/Commerce/Orders
{
  "customerId": "123e4567-e89b-12d3-a456-426614174000",
  "items": [
    {
      "productId": "550e8400-e29b-41d4-a716-446655440000",
      "quantity": 2,
      "unitPrice": 29.99
    }
  ]
}
```

**2. Agregar otro producto:**
```json
POST /api/Commerce/Orders/AddItem
{
  "orderId": "el-id-de-la-orden-creada",
  "productId": "550e8400-e29b-41d4-a716-446655440001", 
  "quantity": 1,
  "unitPrice": 19.99
}
```

## Qué patrones uso

- Repository: Los datos se guardan de forma que pueda cambiar fácilmente. Hoy memoria, mañana base de datos.
- Command: Cada acción tiene su propio objeto con todo lo que necesita.
- Result: En vez de errores que explotan, devuelvo un objeto que me dice si funcionó o no.
- Guard: Las validaciones en un solo lugar, no repetidas por todos lados.

## Las reglas

**Órdenes:**
- Empiezan como "activas" cuando se crean
- Puedes agregar productos mientras están activas
- No puedes agregar el mismo producto dos veces a la misma orden
- El diseño actual se enfoca en las operaciones básicas de creación y modificación

**Productos:** 
- Verificamos que el producto existe antes de agregarlo a cualquier orden

## Se cargan datos al iniciar la app de productos para facil registro 

Tiene 5 productos cargados:
- Laptop Gaming  
- Mouse Inalámbrico  
- Teclado Mecánico  
- Monitor 4K  
- Auriculares Gaming  
 
---

## Se cumple contra el reto

- Capas separadas: Domain, Application, Infrastructure, API - cada una en lo suyo.
- Patrones que ayudan: Repository, Command, Result, Guard.
- Funciona: Crear órdenes, agregar productos, consultar órdenes y productos. 

## Próximos pasos

El alcance actual cubre las operaciones básicas de un sistema de órdenes.  Los siguientes desarrollos dependerían de requerimientos específicos que no estaban incluidos en el alcance inicial , como sistemas de pago, estados avanzados de órdenes (cancelación, seguimiento), o funcionalidades de inventario más complejas.

