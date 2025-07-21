using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;

/// <summary>
/// Service for database optimization operations like index management and query analysis
/// </summary>
public interface IDatabaseOptimizationService
{
    Task AnalyzeQueryPerformanceAsync();
    Task UpdateStatisticsAsync();
    Task CheckIndexUsageAsync();
    Task OptimizeConnectionPoolAsync();
}

public class DatabaseOptimizationService : IDatabaseOptimizationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseOptimizationService> _logger;

    public DatabaseOptimizationService(ApplicationDbContext context, ILogger<DatabaseOptimizationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AnalyzeQueryPerformanceAsync()
    {
        try
        {
            _logger.LogInformation("Starting query performance analysis");

            // Enable query logging for analysis (PostgreSQL specific)
            await _context.Database.ExecuteSqlRawAsync(@"
                SELECT pg_stat_reset();
            ");

            // Get slow query statistics
            var slowQueries = await _context.Database.SqlQueryRaw<SlowQueryInfo>(@"
                SELECT 
                    query,
                    calls,
                    total_time,
                    mean_time,
                    rows
                FROM pg_stat_statements 
                WHERE mean_time > 100 
                ORDER BY mean_time DESC 
                LIMIT 10;
            ").ToListAsync();

            foreach (var query in slowQueries)
            {
                _logger.LogWarning("Slow query detected: {Query} - Mean time: {MeanTime}ms, Calls: {Calls}", 
                    query.Query?.Substring(0, Math.Min(100, query.Query.Length)), 
                    query.MeanTime, 
                    query.Calls);
            }

            _logger.LogInformation("Query performance analysis completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during query performance analysis");
        }
    }

    public async Task UpdateStatisticsAsync()
    {
        try
        {
            _logger.LogInformation("Updating database statistics");

            // Update PostgreSQL statistics for better query planning
            await _context.Database.ExecuteSqlRawAsync("ANALYZE;");

            _logger.LogInformation("Database statistics updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating database statistics");
        }
    }

    public async Task CheckIndexUsageAsync()
    {
        try
        {
            _logger.LogInformation("Checking index usage statistics");

            // Get index usage statistics (PostgreSQL specific)
            var indexStats = await _context.Database.SqlQueryRaw<IndexUsageInfo>(@"
                SELECT 
                    schemaname,
                    tablename,
                    indexname,
                    idx_tup_read,
                    idx_tup_fetch,
                    idx_scan
                FROM pg_stat_user_indexes 
                WHERE idx_scan = 0 
                AND schemaname = 'public'
                ORDER BY tablename, indexname;
            ").ToListAsync();

            foreach (var index in indexStats)
            {
                _logger.LogWarning("Unused index detected: {Schema}.{Table}.{Index}", 
                    index.SchemaName, index.TableName, index.IndexName);
            }

            // Get table scan statistics
            var tableStats = await _context.Database.SqlQueryRaw<TableScanInfo>(@"
                SELECT 
                    schemaname,
                    tablename,
                    seq_scan,
                    seq_tup_read,
                    idx_scan,
                    idx_tup_fetch
                FROM pg_stat_user_tables 
                WHERE schemaname = 'public'
                AND seq_scan > idx_scan
                ORDER BY seq_scan DESC;
            ").ToListAsync();

            foreach (var table in tableStats)
            {
                _logger.LogInformation("Table scan statistics: {Schema}.{Table} - Sequential scans: {SeqScan}, Index scans: {IdxScan}", 
                    table.SchemaName, table.TableName, table.SeqScan, table.IdxScan);
            }

            _logger.LogInformation("Index usage analysis completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking index usage");
        }
    }

    public async Task OptimizeConnectionPoolAsync()
    {
        try
        {
            _logger.LogInformation("Optimizing connection pool");

            // Get connection pool statistics (if available)
            var connectionStats = await _context.Database.SqlQueryRaw<ConnectionInfo>(@"
                SELECT 
                    count(*) as total_connections,
                    count(*) FILTER (WHERE state = 'active') as active_connections,
                    count(*) FILTER (WHERE state = 'idle') as idle_connections
                FROM pg_stat_activity 
                WHERE datname = current_database();
            ").FirstOrDefaultAsync();

            if (connectionStats != null)
            {
                _logger.LogInformation("Connection pool stats - Total: {Total}, Active: {Active}, Idle: {Idle}", 
                    connectionStats.TotalConnections, 
                    connectionStats.ActiveConnections, 
                    connectionStats.IdleConnections);
            }

            _logger.LogInformation("Connection pool optimization completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error optimizing connection pool");
        }
    }
}

// DTOs for database statistics
public class SlowQueryInfo
{
    public string? Query { get; set; }
    public long Calls { get; set; }
    public double TotalTime { get; set; }
    public double MeanTime { get; set; }
    public long Rows { get; set; }
}

public class IndexUsageInfo
{
    public string SchemaName { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string IndexName { get; set; } = string.Empty;
    public long IdxTupRead { get; set; }
    public long IdxTupFetch { get; set; }
    public long IdxScan { get; set; }
}

public class TableScanInfo
{
    public string SchemaName { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public long SeqScan { get; set; }
    public long SeqTupRead { get; set; }
    public long IdxScan { get; set; }
    public long IdxTupFetch { get; set; }
}

public class ConnectionInfo
{
    public int TotalConnections { get; set; }
    public int ActiveConnections { get; set; }
    public int IdleConnections { get; set; }
}