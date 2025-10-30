using System;
using System.Linq;
using palaciostarea;
using palaciostarea;

var productos = Producto.ListaProductos();


//  Los 3 productos más caros
Console.WriteLine(" Los top 3 productos más caros:");
var top3Caros = productos
    .OrderByDescending(p => p.Precio)
    .Take(3);

foreach (var p in top3Caros)
    Console.WriteLine($"{p.Nombre} - ${p.Precio}");

Separador();



// Cantidad de productos con precio menor a s/.500

int cantidadMenores500 = productos.Count(p => p.Precio < 500);
Console.WriteLine($" Cantidad de productos con precio menor a $500: {cantidadMenores500}");

Separador();



//  Productos con stock mayor a 20 

Console.WriteLine(" Productos con stock mayor a 20 :");
var stockMayor20 = productos
    .Where(p => p.Stock > 20)
    .OrderBy(p => p.Nombre);

foreach (var p in stockMayor20)
    Console.WriteLine($"{p.Nombre} - Stock: {p.Stock}");

Separador();



//  Stock total por categoría 

Console.WriteLine("Stock total por categoría:");
var stockPorCategoria = productos
    .GroupBy(p => p.Categoria)
    .Select(g => new
    {
        Categoria = g.Key,
        StockTotal = g.Sum(p => p.Stock)
    });

foreach (var cat in stockPorCategoria)
    Console.WriteLine($"{cat.Categoria}: {cat.StockTotal} unidades");

Separador();



// Productos cuyo nombre empieza con 'C'
Console.WriteLine("Productos cuyo nombre empieza con 'C':");
var productosConC = productos
    .Where(p => p.Nombre.StartsWith("C", StringComparison.OrdinalIgnoreCase));

foreach (var p in productosConC)
    Console.WriteLine($"{p.Nombre} - ${p.Precio}");

Separador();



// Consulta LINQ 

Console.WriteLine("Productos de la categoría 'Decoración':");
var decoracion =
    from p in productos
    where p.Categoria.ToLower() == "decoración"
    select p;

foreach (var p in decoracion)
    Console.WriteLine($"{p.Nombre} - ${p.Precio} - Stock: {p.Stock}");

Separador();

void Separador()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("---------------------------------------------");
    Console.ResetColor();
}
