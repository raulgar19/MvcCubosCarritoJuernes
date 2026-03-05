using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJuernes.Data;
using MvcCubosCarritoJuernes.Models;

namespace MvcCubosCarritoJuernes.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;

        public RepositoryCubos(CubosContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            var consulta = from datos in this.context.Cubos
                           select datos;

            return await consulta.ToListAsync();
        }

        public async Task<Cubo> FindCuboAsync(int id)
        {
            var consulta = from datos in this.context.Cubos
                           where datos.IdCubo == id
                           select datos;

            return await consulta.FirstOrDefaultAsync();
        }

        public async Task AddCuboAsync(string nombre, string modelo, string marca, string imagen, int precio)
        {

            var consulta = from datos in this.context.Cubos
                           select datos;

            int id = consulta.Max(z => z.IdCubo) + 1;

            Cubo cubo = new Cubo
            {
                IdCubo = id,
                Nombre = nombre,
                Modelo = modelo,
                Marca = marca,
                Imagen = imagen,
                Precio = precio
            };

            await this.context.Cubos.AddAsync(cubo);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateCuboAsync(int id, string nombre, string modelo, string marca, string imagen, int precio)
        {
            Cubo cubo = await this.FindCuboAsync(id);

            if (cubo != null)
            {
                cubo.Nombre = nombre;
                cubo.Modelo = modelo;
                cubo.Marca = marca;
                cubo.Imagen = imagen;
                cubo.Precio = precio;

                await this.context.SaveChangesAsync();
            }
        }

        public async Task<List<Cubo>> GetCubosCarritoAsync(List<int> idsCubos)
        {
            var consulta = from datos in this.context.Cubos
                           where idsCubos.Contains(datos.IdCubo)
                           select datos;

            return await consulta.ToListAsync();
        }

        public async Task AddCompraAsync(int idCubo, int cantidad, int precio)
        {
            var consulta = from datos in this.context.Compras
                           select datos;

            int id = 1;
            if (await consulta.AnyAsync())
            {
                id = await consulta.MaxAsync(z => z.IdCompra) + 1;
            }

            Compra compra = new Compra
            {
                IdCompra = id,
                IdCubo = idCubo,
                Cantidad = cantidad,
                Precio = precio,
                FechaPedido = DateTime.Now
            };

            await this.context.Compras.AddAsync(compra);
            await this.context.SaveChangesAsync();
        }
    }
}