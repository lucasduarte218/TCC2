using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Application.Repository;
using OnTrack.Domain.Common;
using OnTrack.Domain.Entities;
using OnTrack.Domain.ValueObjects;
using OnTrack.Infrastructure.ErrorHandling.Entities;
using System.Data;
using System.Linq.Expressions;
using System.Reflection;

namespace OnTrack.Infrastructure.Persistence;

public class DataContext : DbContext, IDataContext
{
    private readonly IUserContextService _userContext;

    public DataContext(DbContextOptions<DataContext> options, IUserContextService userContext) : base(options)
    {
        _userContext = userContext;
        SavingChanges += OnSavingChanges;
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Contract>(static e => e.Property(p => p.FeeAmount).HasPrecision(19, 2));
        builder.Entity<OrderStatusHistory>();
        builder.Entity<ExternalRequestLog>();
        builder.Entity<RefreshToken>();
        builder.Entity<DeliveryWindow>();
        builder.Entity<UserToken>();
        builder.Entity<Region>(e => e.Property(p => p.Value).HasPrecision(19, 2));
        builder.Entity<Payment>(e => e.Property(p => p.Amount).HasPrecision(19, 2));

        ConfigureAddress<Shipment>(builder, s => s.Address);
        ConfigureAddress<Company>(builder, c => c.Address);
        ConfigureAddress<User>(builder, c => c.Address);

        ConfigureCoordinate<RouteInfo>(builder, r => r.Origin);
        ConfigureCoordinate<RouteInfo>(builder, r => r.Destination);

        ConfigureOrder(builder);

        // Financial
        builder.Entity<CompanyBalance>(e => e.Property(p => p.AccumulatedBalance).HasPrecision(19, 2));
        builder.Entity<FinancialEntry>(e => e.Property(p => p.Amount).HasPrecision(19, 2));
        builder.Entity<Invoice>(e => e.Property(p => p.TotalAmount).HasPrecision(19, 2));
        builder.Entity<InvoicePayment>(e => e.Property(p => p.Amount).HasPrecision(19, 2));

        // Exception Logging
        builder.Entity<ExceptionLog>();

        IEnumerable<PropertyInfo> properties = GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                                        .Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(IDataSet<>));

        foreach (var property in properties)
        {
            Type genericType = property.PropertyType.GetGenericArguments()[0];
            builder.Entity(genericType);
        }
    }

    private static ModelBuilder ConfigureOrder(ModelBuilder builder)
    {
        return builder.Entity<Order>(static entity => entity.OwnsOne(static o => o.RouteInfo, owned =>
            {
                owned.ToJson();
                owned.Property(e => e.Price).HasPrecision(18, 2);
            }));

    }

    private static ModelBuilder ConfigureAddress<T>(ModelBuilder builder, Expression<Func<T, Address?>> expression) where T : class
    {
        return builder.Entity<T>(entity => entity.OwnsOne(expression, owned =>
        {
            owned.Property(p => p.Latitude).HasPrecision(9, 6);
            owned.Property(p => p.Longitude).HasPrecision(9, 6);
            owned.ToJson();
        }));
    }

    private static ModelBuilder ConfigureCoordinate<T>(ModelBuilder builder, Expression<Func<T, Coordinate?>> expression) where T : class
    {
        return builder.Entity<T>(entity => entity.OwnsOne(expression, owned =>
        {
            owned.Property(p => p.Latitude).HasPrecision(9, 6);
            owned.Property(p => p.Longitude).HasPrecision(9, 6);
            owned.ToJson();
        }));
    }

    private void OnSavingChanges(object? sender, SavingChangesEventArgs e) => UpdateAuditableColunmns();

    private void UpdateAuditableColunmns()
    {
        _userContext.TryGetUserContext(out UserContext? user);

        foreach (EntityEntry<IEntity> entry in ChangeTracker.Entries<IEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    {
                        entry.Entity.CreatedAt = DateTime.UtcNow;

                        if (entry.Entity is IAuditableEntity auditableEntity && user is not null)
                        {
                            auditableEntity.CreatedByUserId = user.UserId;
                        }

                        break;
                    }

                case EntityState.Modified:
                    {
                        entry.Entity.UpdatedAt = DateTime.UtcNow;

                        if (entry.Entity is IAuditableEntity auditableEntity && user is not null)
                        {
                            auditableEntity.UpdatedByUserId = user.UserId;
                        }

                        break;
                    }

                case EntityState.Deleted:
                    {
                        entry.State = EntityState.Unchanged;
                        entry.Entity.DeletedAt = DateTime.UtcNow;

                        if (entry.Entity is IAuditableEntity auditableEntity && user is not null)
                        {
                            auditableEntity.DeletedByUserId = user.UserId;
                        }

                        break;
                    }
            }
        }
    }

    IDataSet<T> IDataContext.Get<T>() where T : class
    {
        return new DataSet<T>(base.Set<T>());
    }

    async Task<int> IDataContext.SaveChangesAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await base.SaveChangesAsync(cancellationToken);
    }

    public async Task<IDataTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        IDbContextTransaction? currentTransaction = Database.CurrentTransaction;

        if (currentTransaction is null)
        {
            IDbContextTransaction transaction = await Database.BeginTransactionAsync(cancellationToken);
            return new DataTransaction(transaction);
        }
        else
        {
            string savePointName = Guid.NewGuid().ToString("N");
            await currentTransaction.CreateSavepointAsync(savePointName, cancellationToken);
            return new DataTransaction(currentTransaction, savePointName);
        }
    }

    public async Task<ICollection<T>> ExecuteProcedureCollectionAsync<T>(string procedureName,
                                                                         IDictionary<string, object> paramaters,
                                                                         CancellationToken cancellationToken = default) where T : new()
    {
        return await this.RunProcedureCollection<T>(procedureName, paramaters, cancellationToken);
    }

    public async Task<T?> ExecuteProcedureAsync<T>(string procedureName,
                                             IDictionary<string, object> parameters,
                                             CancellationToken cancellationToken = default) where T : new()
    {
        return await this.RunProcedureObject<T>(procedureName, parameters, cancellationToken);
    }
}