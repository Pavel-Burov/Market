using System.Text;
using System.Text.Json;

namespace EpicGamesMarketplace.IntegrationTests.Performance;

/// <summary>
/// Generates detailed performance test reports
/// </summary>
public static class PerformanceReportGenerator
{
    public static string GenerateDetailedReport(List<PerformanceResult> performanceResults,
        List<CachePerformanceResult> cacheResults,
        List<LoadTestResult> loadResults,
        List<RateLimitTestResult> rateLimitResults,
        TimeSpan totalTestDuration)
    {
        var report = new StringBuilder();
        
        report.AppendLine("# Epic Games Marketplace - Performance Test Report");
        report.AppendLine($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");
        report.AppendLine($"Total Test Duration: {totalTestDuration.TotalSeconds:F2} seconds");
        report.AppendLine();

        // Performance Tests Summary
        if (performanceResults.Any())
        {
            report.AppendLine("## Performance Test Results");
            report.AppendLine();
            report.AppendLine("| Test Name | Response Time (ms) | Status | Result |");
            report.AppendLine("|-----------|-------------------|--------|--------|");
            
            foreach (var result in performanceResults)
            {
                var status = result.Success ? "✅ Pass" : "❌ Fail";
                report.AppendLine($"| {result.TestName} | {result.ResponseTime} | {result.StatusCode} | {status} |");
            }
            
            var avgResponseTime = performanceResults.Where(r => r.Success).Average(r => r.ResponseTime);
            var successRate = (double)performanceResults.Count(r => r.Success) / performanceResults.Count * 100;
            
            report.AppendLine();
            report.AppendLine($"**Summary:**");
            report.AppendLine($"- Average Response Time: {avgResponseTime:F2}ms");
            report.AppendLine($"- Success Rate: {successRate:F1}%");
            report.AppendLine($"- Total Tests: {performanceResults.Count}");
            report.AppendLine();
        }

        // Cache Performance Results
        if (cacheResults.Any())
        {
            report.AppendLine("## Cache Performance Results");
            report.AppendLine();
            report.AppendLine("| Test Name | First Request (ms) | Second Request (ms) | Improvement | Status |");
            report.AppendLine("|-----------|-------------------|-------------------|-------------|--------|");
            
            foreach (var result in cacheResults)
            {
                var improvement = result.FirstRequestTime > result.SecondRequestTime 
                    ? $"{((double)(result.FirstRequestTime - result.SecondRequestTime) / result.FirstRequestTime) * 100:F1}%"
                    : "No improvement";
                var status = result.FirstRequestSuccess && result.SecondRequestSuccess ? "✅ Pass" : "❌ Fail";
                
                report.AppendLine($"| {result.TestName} | {result.FirstRequestTime} | {result.SecondRequestTime} | {improvement} | {status} |");
            }
            
            var avgFirstRequest = cacheResults.Average(r => r.FirstRequestTime);
            var avgSecondRequest = cacheResults.Average(r => r.SecondRequestTime);
            var overallImprovement = avgFirstRequest > avgSecondRequest 
                ? ((avgFirstRequest - avgSecondRequest) / avgFirstRequest) * 100 
                : 0;
            
            report.AppendLine();
            report.AppendLine($"**Cache Summary:**");
            report.AppendLine($"- Average First Request: {avgFirstRequest:F2}ms");
            report.AppendLine($"- Average Second Request: {avgSecondRequest:F2}ms");
            report.AppendLine($"- Overall Cache Improvement: {overallImprovement:F1}%");
            report.AppendLine();
        }

        // Load Test Results
        if (loadResults.Any())
        {
            report.AppendLine("## Load Test Results");
            report.AppendLine();
            
            var totalRequests = loadResults.Count;
            var successfulRequests = loadResults.Count(r => r.Success);
            var failedRequests = totalRequests - successfulRequests;
            var successRate = (double)successfulRequests / totalRequests * 100;
            var avgResponseTime = loadResults.Where(r => r.Success).DefaultIfEmpty().Average(r => r?.ResponseTime ?? 0);
            var maxResponseTime = loadResults.Where(r => r.Success).DefaultIfEmpty().Max(r => r?.ResponseTime ?? 0);
            var minResponseTime = loadResults.Where(r => r.Success).DefaultIfEmpty().Min(r => r?.ResponseTime ?? 0);
            
            report.AppendLine($"**Load Test Summary:**");
            report.AppendLine($"- Total Requests: {totalRequests}");
            report.AppendLine($"- Successful Requests: {successfulRequests}");
            report.AppendLine($"- Failed Requests: {failedRequests}");
            report.AppendLine($"- Success Rate: {successRate:F1}%");
            report.AppendLine($"- Average Response Time: {avgResponseTime:F2}ms");
            report.AppendLine($"- Min Response Time: {minResponseTime}ms");
            report.AppendLine($"- Max Response Time: {maxResponseTime}ms");
            report.AppendLine();
            
            // Results by endpoint
            var endpointGroups = loadResults.GroupBy(r => r.Endpoint);
            if (endpointGroups.Any())
            {
                report.AppendLine("### Results by Endpoint");
                report.AppendLine();
                report.AppendLine("| Endpoint | Requests | Success Rate | Avg Response Time (ms) |");
                report.AppendLine("|----------|----------|--------------|----------------------|");
                
                foreach (var group in endpointGroups)
                {
                    var endpointResults = group.ToList();
                    var endpointSuccessRate = (double)endpointResults.Count(r => r.Success) / endpointResults.Count * 100;
                    var endpointAvgTime = endpointResults.Where(r => r.Success).DefaultIfEmpty().Average(r => r?.ResponseTime ?? 0);
                    
                    report.AppendLine($"| {group.Key} | {endpointResults.Count} | {endpointSuccessRate:F1}% | {endpointAvgTime:F2} |");
                }
                report.AppendLine();
            }
        }

        // Rate Limiting Results
        if (rateLimitResults.Any())
        {
            report.AppendLine("## Rate Limiting Test Results");
            report.AppendLine();
            
            var totalRateLimitRequests = rateLimitResults.Count;
            var successfulRateLimitRequests = rateLimitResults.Count(r => r.Success);
            var rateLimitedRequests = rateLimitResults.Count(r => r.IsRateLimited);
            
            report.AppendLine($"**Rate Limiting Summary:**");
            report.AppendLine($"- Total Requests: {totalRateLimitRequests}");
            report.AppendLine($"- Successful Requests: {successfulRateLimitRequests}");
            report.AppendLine($"- Rate Limited Requests: {rateLimitedRequests}");
            report.AppendLine($"- Rate Limiting Status: {(rateLimitedRequests > 0 ? "✅ Working" : "⚠️ Not detected")}");
            report.AppendLine();
        }

        // Recommendations
        report.AppendLine("## Performance Recommendations");
        report.AppendLine();
        
        if (performanceResults.Any(r => r.ResponseTime > 2000))
        {
            report.AppendLine("⚠️ **High Response Times Detected:**");
            report.AppendLine("- Consider implementing database query optimization");
            report.AppendLine("- Enable response caching for frequently accessed data");
            report.AppendLine("- Review database indexes for search operations");
            report.AppendLine();
        }
        
        if (cacheResults.Any() && cacheResults.Average(r => r.FirstRequestTime - r.SecondRequestTime) < 100)
        {
            report.AppendLine("⚠️ **Limited Cache Effectiveness:**");
            report.AppendLine("- Verify Redis cache configuration");
            report.AppendLine("- Check cache key strategies");
            report.AppendLine("- Review cache expiration policies");
            report.AppendLine();
        }
        
        if (loadResults.Any() && loadResults.Count(r => r.Success) / (double)loadResults.Count < 0.9)
        {
            report.AppendLine("⚠️ **Load Test Issues:**");
            report.AppendLine("- Consider implementing connection pooling");
            report.AppendLine("- Review application scaling configuration");
            report.AppendLine("- Check for resource bottlenecks");
            report.AppendLine();
        }
        
        report.AppendLine("✅ **General Recommendations:**");
        report.AppendLine("- Monitor performance metrics in production");
        report.AppendLine("- Set up automated performance testing in CI/CD");
        report.AppendLine("- Implement application performance monitoring (APM)");
        report.AppendLine("- Regular performance baseline updates");
        
        return report.ToString();
    }
    
    public static void SaveReportToFile(string report, string filePath)
    {
        File.WriteAllText(filePath, report);
    }
    
    public static string GenerateJsonReport(object testResults)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        return JsonSerializer.Serialize(testResults, options);
    }
}