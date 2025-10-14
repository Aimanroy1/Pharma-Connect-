    using Microsoft.EntityFrameworkCore;
    using Project.Models;
    using System;

    namespace Project.Data
    {
        public class CandidateContext : DbContext
        {
            public CandidateContext(DbContextOptions<CandidateContext> options)
                : base(options)
            {
            }

            public DbSet<CandidateRegistration> Candidates { get; set; }
            public DbSet<AdminLogin> AdminLogins { get; set; }
            public DbSet<Contact> Contacts { get; set; }
            public DbSet<Quote> Quotes { get; set; }
            public DbSet<Category> Categories { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<Notification> Notifications { get; set; }
            public DbSet<ShopKeeper> ShopKeepers { get; set; }
            public DbSet<Cart> Carts { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderItem> OrderItems { get; set; }
            public DbSet<MedicalStoreRegistration> MedicalStoreRegistrations { get; set; }
            public DbSet<Prescription> Prescriptions { get; set; }
            public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
            public DbSet<MedicineInteraction> MedicineInteractions { get; set; }
            public DbSet<InventoryAlert> InventoryAlerts { get; set; }
            public DbSet<ReturnRequest> ReturnRequests { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Configure decimal precision for Product
                modelBuilder.Entity<Product>()
                    .Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");

                // Configure decimal precision for Cart
                modelBuilder.Entity<Cart>()
                    .Property(c => c.Price)
                    .HasColumnType("decimal(18,2)");

                // Configure decimal precision for Order
                modelBuilder.Entity<Order>()
                    .Property(o => o.TotalAmount)
                    .HasColumnType("decimal(18,2)");

                modelBuilder.Entity<Order>()
                    .Property(o => o.TaxAmount)
                    .HasColumnType("decimal(18,2)");

                modelBuilder.Entity<Order>()
                    .Property(o => o.FinalAmount)
                    .HasColumnType("decimal(18,2)");

                // Configure decimal precision for OrderItem
                modelBuilder.Entity<OrderItem>()
                    .Property(oi => oi.UnitPrice)
                    .HasColumnType("decimal(18,2)");

                modelBuilder.Entity<OrderItem>()
                    .Property(oi => oi.TotalPrice)
                    .HasColumnType("decimal(18,2)");

                // Configure Product approval relationship
                modelBuilder.Entity<Product>()
                    .HasOne(p => p.ApprovedByAdmin)
                    .WithMany()
                    .HasForeignKey(p => p.ApprovedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                // Configure decimal precision for MedicalStoreRegistration
                modelBuilder.Entity<MedicalStoreRegistration>()
                    .Property(m => m.AnnualTurnover)
                    .HasColumnType("decimal(18,2)");

                // Configure Prescription relationships
                modelBuilder.Entity<PrescriptionItem>()
                    .HasOne(pi => pi.Prescription)
                    .WithMany(p => p.PrescriptionItems)
                    .HasForeignKey(pi => pi.PrescriptionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Configure InventoryAlert relationships
                modelBuilder.Entity<InventoryAlert>()
                    .HasOne(ia => ia.Product)
                    .WithMany()
                    .HasForeignKey(ia => ia.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Configure MedicineInteraction indexes
                modelBuilder.Entity<MedicineInteraction>()
                    .HasIndex(mi => new { mi.Medicine1Name, mi.Medicine2Name })
                    .IsUnique();

                // Configure Prescription indexes
                modelBuilder.Entity<Prescription>()
                    .HasIndex(p => p.CustomerEmail);

                modelBuilder.Entity<Prescription>()
                    .HasIndex(p => p.Status);

                // Configure InventoryAlert indexes
                modelBuilder.Entity<InventoryAlert>()
                    .HasIndex(ia => ia.AlertType);

                modelBuilder.Entity<InventoryAlert>()
                    .HasIndex(ia => ia.IsResolved);

                // Configure Notification relationships
                modelBuilder.Entity<Notification>()
                    .HasOne(n => n.Admin)
                    .WithMany()
                    .HasForeignKey(n => n.AdminId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                modelBuilder.Entity<Notification>()
                    .HasOne(n => n.Candidate)
                    .WithMany()
                    .HasForeignKey(n => n.CandidateId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                // Configure Notification indexes
                modelBuilder.Entity<Notification>()
                    .HasIndex(n => n.AdminId);

                modelBuilder.Entity<Notification>()
                    .HasIndex(n => n.CandidateId);

                // Configure ReturnRequest
                modelBuilder.Entity<ReturnRequest>()
                    .HasOne(rr => rr.Order)
                    .WithMany()
                    .HasForeignKey(rr => rr.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
            }

            public void SeedData()
            {
                // Seed Categories
                if (!Categories.Any())
                {
                    var categories = new List<Category>
                    {
                        new Category { Name = "Pain Relief", Products = new List<Product>() },
                        new Category { Name = "Antibiotics", Products = new List<Product>() },
                        new Category { Name = "Vitamins", Products = new List<Product>() },
                        new Category { Name = "Cold & Flu", Products = new List<Product>() },
                        new Category { Name = "Digestive Health", Products = new List<Product>() },
                        new Category { Name = "Heart Health", Products = new List<Product>() },
                        new Category { Name = "Diabetes", Products = new List<Product>() },
                        new Category { Name = "Skin Care", Products = new List<Product>() }
                    };
                    Categories.AddRange(categories);
                }

                // Seed Admin Users
                if (!AdminLogins.Any(a => a.Email == "admin@pharma.com"))
                {
                    var defaultAdmin = new AdminLogin
                    {
                        Name = "Super Admin",
                        Email = "admin@pharma.com",
                        Phone = "03001234567",
                        Password = HashPassword("Admin@123"),
                        Address = "123 Admin Street, Karachi",
                        Role = "SuperAdmin",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    AdminLogins.Add(defaultAdmin);
                }

                if (!AdminLogins.Any(a => a.Email == "manager@pharma.com"))
                {
                    var managerAdmin = new AdminLogin
                    {
                        Name = "Manager Admin",
                        Email = "manager@pharma.com",
                        Phone = "03007654321",
                        Password = HashPassword("Manager@123"),
                        Address = "456 Manager Avenue, Lahore",
                        Role = "Manager",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    AdminLogins.Add(managerAdmin);
                }

                SaveChanges();

                // Seed ShopKeepers (Medical Stores)
                if (!ShopKeepers.Any())
                {
                    var shopKeepers = new List<ShopKeeper>
                    {
                        new ShopKeeper
                        {
                            StoreName = "HealthPlus Pharmacy",
                            OwnerName = "Dr. Ahmad Khan",
                            Email = "healthplus@example.com",
                            Phone = "03001111111",
                            Password = "password123",
                            Address = "123 Main Street, Block 6",
                            City = "Karachi",
                            LicenseNumber = "PH-KHI-001",
                            Status = "Approved",
                            CreatedAt = DateTime.Now
                        },
                        new ShopKeeper
                        {
                            StoreName = "MediCare Store",
                            OwnerName = "Dr. Fatima Sheikh",
                            Email = "medicare@example.com",
                            Phone = "03002222222",
                            Password = "password123",
                            Address = "456 Health Avenue, Gulberg",
                            City = "Lahore",
                            LicenseNumber = "PH-LHR-002",
                            Status = "Approved",
                            CreatedAt = DateTime.Now
                        },
                        new ShopKeeper
                        {
                            StoreName = "City Medical Center",
                            OwnerName = "Dr. Muhammad Ali",
                            Email = "citymedical@example.com",
                            Phone = "03003333333",
                            Password = "password123",
                            Address = "789 Medical Plaza, Saddar",
                            City = "Islamabad",
                            LicenseNumber = "PH-ISB-003",
                            Status = "Approved",
                            CreatedAt = DateTime.Now
                        }
                    };
                    ShopKeepers.AddRange(shopKeepers);
                }

                SaveChanges();

                // Seed Products (Medicines)
                if (!Products.Any())
                {
                    var painReliefCategory = Categories.FirstOrDefault(c => c.Name == "Pain Relief");
                    var antibioticsCategory = Categories.FirstOrDefault(c => c.Name == "Antibiotics");
                    var vitaminsCategory = Categories.FirstOrDefault(c => c.Name == "Vitamins");
                    var coldFluCategory = Categories.FirstOrDefault(c => c.Name == "Cold & Flu");

                    var healthPlusStore = ShopKeepers.FirstOrDefault(s => s.StoreName == "HealthPlus Pharmacy");
                    var mediCareStore = ShopKeepers.FirstOrDefault(s => s.StoreName == "MediCare Store");
                    var cityMedicalStore = ShopKeepers.FirstOrDefault(s => s.StoreName == "City Medical Center");

                    var adminUser = AdminLogins.FirstOrDefault(a => a.Email == "admin@pharma.com");

                    var products = new List<Product>
                    {
                        // HealthPlus Pharmacy Products
                        new Product
                        {
                            Name = "Paracetamol 500mg",
                            Description = "Pain relief and fever reducer. Safe for adults and children.",
                            Image = "/uploads/download.jpeg",
                            CategoryId = painReliefCategory?.Id ?? 1,
                            ShopKeeperId = healthPlusStore?.Id,
                            Price = 15.50m,
                            StockQuantity = 100,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        },
                        new Product
                        {
                            Name = "Amoxicillin 250mg",
                            Description = "Antibiotic for bacterial infections. Prescription required.",
                            Image = "/uploads/download (1).jpeg",
                            CategoryId = antibioticsCategory?.Id ?? 2,
                            ShopKeeperId = healthPlusStore?.Id,
                            Price = 45.00m,
                            StockQuantity = 50,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        },
                        new Product
                        {
                            Name = "Ibuprofen 400mg",
                            Description = "Anti-inflammatory pain reliever for muscle and joint pain.",
                            Image = "/uploads/download (2).jpeg",
                            CategoryId = painReliefCategory?.Id ?? 1,
                            ShopKeeperId = healthPlusStore?.Id,
                            Price = 25.75m,
                            StockQuantity = 75,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        },

                        // MediCare Store Products
                        new Product
                        {
                            Name = "Vitamin C 1000mg",
                            Description = "Immune system support and antioxidant protection.",
                            Image = "/uploads/download (3).jpeg",
                            CategoryId = vitaminsCategory?.Id ?? 3,
                            ShopKeeperId = mediCareStore?.Id,
                            Price = 25.00m,
                            StockQuantity = 75,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        },
                        new Product
                        {
                            Name = "Cough Syrup",
                            Description = "Relief for dry and wet cough. Alcohol-free formula.",
                            Image = "/uploads/download (4).jpeg",
                            CategoryId = coldFluCategory?.Id ?? 4,
                            ShopKeeperId = mediCareStore?.Id,
                            Price = 35.75m,
                            StockQuantity = 30,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        },
                        new Product
                        {
                            Name = "Multivitamin Complex",
                            Description = "Complete daily vitamin and mineral supplement.",
                            Image = "/uploads/download (5).jpeg",
                            CategoryId = vitaminsCategory?.Id ?? 3,
                            ShopKeeperId = mediCareStore?.Id,
                            Price = 42.50m,
                            StockQuantity = 60,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        },

                        // City Medical Center Products
                        new Product
                        {
                            Name = "Aspirin 75mg",
                            Description = "Low-dose aspirin for heart health and blood thinning.",
                            Image = "/uploads/images.jpeg",
                            CategoryId = painReliefCategory?.Id ?? 1,
                            ShopKeeperId = cityMedicalStore?.Id,
                            Price = 18.25m,
                            StockQuantity = 80,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        },
                        new Product
                        {
                            Name = "Cephalexin 500mg",
                            Description = "Broad-spectrum antibiotic for various infections.",
                            Image = "/uploads/images (1).jpeg",
                            CategoryId = antibioticsCategory?.Id ?? 2,
                            ShopKeeperId = cityMedicalStore?.Id,
                            Price = 55.00m,
                            StockQuantity = 40,
                            IsActive = true,
                            IsApproved = true,
                            ApprovedAt = DateTime.Now,
                            ApprovedBy = adminUser?.Id,
                            CreatedAt = DateTime.Now
                        }
                    };
                    Products.AddRange(products);
                }

                SaveChanges();
            }

            private string HashPassword(string password)
            {
                using (var sha256 = System.Security.Cryptography.SHA256.Create())
                {
                    var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                    return Convert.ToBase64String(hashedBytes);
                }
            }
    }
}
