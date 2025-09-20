using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TiendaAPI.Models;

namespace TiendaAPI.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedido { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configurar tabla de usuarios
            builder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
            });

            // Configurar Categoría
            builder.Entity<Categoria>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.HasIndex(e => e.Nombre).IsUnique();
            });

            // Configurar Producto
            builder.Entity<Producto>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Descripcion).HasMaxLength(1000);
                entity.Property(e => e.Precio).HasColumnType("decimal(10,2)");
                entity.Property(e => e.ImagenUrl).HasMaxLength(500);

                // Relación con Categoría
                entity.HasOne(e => e.Categoria)
                      .WithMany(c => c.Productos)
                      .HasForeignKey(e => e.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configurar Pedido
            builder.Entity<Pedido>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NumeroOrden).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Total).HasColumnType("decimal(12,2)");
                entity.Property(e => e.Estado).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Observaciones).HasMaxLength(1000);
                entity.HasIndex(e => e.NumeroOrden).IsUnique();

                // Relación con Usuario
                entity.HasOne(e => e.Usuario)
                      .WithMany(u => u.Pedidos)
                      .HasForeignKey(e => e.UsuarioId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configurar DetallePedido
            builder.Entity<DetallePedido>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10,2)");
                entity.Property(e => e.Subtotal).HasColumnType("decimal(12,2)");

                // Relación con Pedido
                entity.HasOne(e => e.Pedido)
                      .WithMany(p => p.Detalles)
                      .HasForeignKey(e => e.PedidoId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relación con Producto
                entity.HasOne(e => e.Producto)
                      .WithMany(p => p.DetallesPedido)
                      .HasForeignKey(e => e.ProductoId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Índice único para evitar duplicados
                entity.HasIndex(e => new { e.PedidoId, e.ProductoId }).IsUnique();
            });

            // Configurar tablas de Identity
            builder.Entity<IdentityRole<int>>().ToTable("Roles");
            builder.Entity<IdentityUserRole<int>>().ToTable("UsuarioRoles");
            builder.Entity<IdentityUserClaim<int>>().ToTable("UsuarioClaims");
            builder.Entity<IdentityUserLogin<int>>().ToTable("UsuarioLogins");
            builder.Entity<IdentityUserToken<int>>().ToTable("UsuarioTokens");
            builder.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");

            // Datos iniciales
            SeedInitialData(builder);
        }

        private void SeedInitialData(ModelBuilder builder)
        {
            // Seed Categorías
            builder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Electrónicos", Descripcion = "Dispositivos electrónicos y tecnología" },
                new Categoria { Id = 2, Nombre = "Ropa", Descripcion = "Vestimenta y accesorios" },
                new Categoria { Id = 3, Nombre = "Hogar", Descripcion = "Artículos para el hogar" },
                new Categoria { Id = 4, Nombre = "Deportes", Descripcion = "Equipos y artículos deportivos" },
                new Categoria { Id = 5, Nombre = "Libros", Descripcion = "Libros y material educativo" }
            );

            // Seed Productos
            builder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Smartphone Galaxy", Descripcion = "Teléfono inteligente de alta gama", Precio = 599.99m, Stock = 50, CategoriaId = 1, ImagenUrl = "https://example.com/smartphone.jpg", Activo = true, FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Producto { Id = 2, Nombre = "Laptop Dell", Descripcion = "Laptop para uso profesional", Precio = 899.99m, Stock = 30, CategoriaId = 1, ImagenUrl = "https://example.com/laptop.jpg", Activo = true, FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Producto { Id = 3, Nombre = "Camiseta Nike", Descripcion = "Camiseta deportiva de algodón", Precio = 29.99m, Stock = 100, CategoriaId = 2, ImagenUrl = "https://example.com/camiseta.jpg", Activo = true, FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Producto { Id = 4, Nombre = "Sofá de Cuero", Descripcion = "Sofá de 3 plazas en cuero genuino", Precio = 1299.99m, Stock = 15, CategoriaId = 3, ImagenUrl = "https://example.com/sofa.jpg", Activo = true, FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Producto { Id = 5, Nombre = "Pelota de Fútbol", Descripcion = "Pelota oficial FIFA", Precio = 45.99m, Stock = 80, CategoriaId = 4, ImagenUrl = "https://example.com/pelota.jpg", Activo = true, FechaCreacion = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        }
    }

    // Clase para inicializar datos de prueba
    public static class SeedData
    {
        public static async Task InitializeAsync(UserManager<Usuario> userManager, ApplicationDbContext context)
        {
            // Crear usuario administrador
            if (await userManager.FindByEmailAsync("admin@tienda.com") == null)
            {
                var admin = new Usuario
                {
                    UserName = "admin@tienda.com",
                    Email = "admin@tienda.com",
                    EmailConfirmed = true,
                    Nombre = "Administrador",
                    Apellido = "Sistema"
                };

                await userManager.CreateAsync(admin, "Admin123!");
            }

            // Crear usuario de prueba
            if (await userManager.FindByEmailAsync("usuario@test.com") == null)
            {
                var usuario = new Usuario
                {
                    UserName = "usuario@test.com",
                    Email = "usuario@test.com",
                    EmailConfirmed = true,
                    Nombre = "Usuario",
                    Apellido = "Prueba"
                };

                await userManager.CreateAsync(usuario, "Usuario123!");
            }

            await context.SaveChangesAsync();
        }
    }
}
