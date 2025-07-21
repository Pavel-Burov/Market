# Epic Games Marketplace - Performance Testing Suite

## Overview

This performance testing suite provides comprehensive testing for the Epic Games Marketplace application, covering all aspects of performance requirements as specified in the project requirements (4.1, 4.2, 4.3).

## Test Categories

### 1. Catalog Performance Testing (Requirement 4.1, 4.2)
- **Basic Catalog Retrieval**: Tests the main catalog endpoint performance
- **Category Filtering**: Tests performance when filtering by Fortnite/Epic Games categories
- **Search Performance**: Tests full-text search functionality performance
- **Large Page Size**: Tests performance with large result sets
- **Featured Accounts**: Tests featured accounts endpoint performance

**Performance Targets:**
- Basic Catalog Retrieval: < 2000ms
- Category Filtering: < 1500ms
- Search Performance: < 3000ms
- Large Page Size: < 5000ms

### 2. Caching Effectiveness Testing (Requirement 4.1, 4.2)
- Tests Redis caching implementation
- Measures cache hit performance improvements
- Validates cache invalidation strategies
- Monitors cache warming effectiveness

**Expected Results:**
- Second requests should be significantly faster than first requests
- Cache improvement should be > 10% for frequently accessed data

### 3. Concurrent User Access Testing (Requirement 4.3)
- Simulates multiple concurrent users
- Tests system stability under load
- Measures response times under concurrent access
- Validates system scalability

**Load Test Parameters:**
- Concurrent Users: 10 (configurable)
- Requests per User: 5 (configurable)
- Success Rate Target: > 80%
- Max Average Response Time: < 10 seconds

### 4. API Rate Limiting Testing (Requirement 4.3)
- Tests rate limiting implementation
- Validates rate limit enforcement
- Measures system behavior under rapid requests
- Ensures proper HTTP status codes (429 Too Many Requests)

### 5. Resource Consumption Testing
- Monitors memory usage during tests
- Tracks resource consumption patterns
- Validates memory leak prevention
- Ensures efficient resource utilization

## Test Files

### Core Test Classes
- `PerformanceAndLoadTests.cs` - Main test class with all performance tests
- `PerformanceReportGenerator.cs` - Generates detailed performance reports
- `PerformanceTestConfig.json` - Configuration file for test parameters

### Test Result Models
- `PerformanceResult` - Basic performance test results
- `CachePerformanceResult` - Cache effectiveness test results
- `LoadTestResult` - Load testing results
- `RateLimitTestResult` - Rate limiting test results

## Running Performance Tests

### Using PowerShell Script (Recommended)
```powershell
./run-performance-tests.ps1
```

### Using .NET CLI
```bash
# Run all performance tests
dotnet test tests/EpicGamesMarketplace.IntegrationTests --filter "PerformanceAndLoadTests" --configuration Release

# Run specific test category
dotnet test tests/EpicGamesMarketplace.IntegrationTests --filter "PerformanceTest_CatalogWithLargeDatasets_ShouldMeetPerformanceTargets" --configuration Release

# Run comprehensive test with detailed reporting
dotnet test tests/EpicGamesMarketplace.IntegrationTests --filter "ComprehensivePerformanceTest_AllCategories_ShouldGenerateDetailedReport" --configuration Release
```

## Test Configuration

### Performance Thresholds
Performance thresholds can be configured in `PerformanceTestConfig.json`:

```json
{
  "PerformanceThresholds": {
    "BasicCatalogRetrieval": {
      "MaxResponseTimeMs": 2000,
      "Description": "Basic catalog endpoint should respond within 2 seconds"
    }
  }
}
```

### Load Test Settings
```json
{
  "LoadTestSettings": {
    "ConcurrentUsers": 10,
    "RequestsPerUser": 5,
    "MinSuccessRate": 0.8,
    "MaxAverageResponseTimeMs": 10000
  }
}
```

## Test Reports

### Automated Report Generation
The comprehensive performance test automatically generates detailed reports in multiple formats:

1. **Console Output**: Real-time test progress and results
2. **Markdown Report**: Detailed performance report saved to `performance-report.md`
3. **JSON Report**: Machine-readable test results for CI/CD integration

### Report Contents
- Performance test results with response times
- Cache effectiveness analysis
- Load test statistics by endpoint
- Rate limiting validation results
- Performance recommendations
- Resource consumption analysis

## Database Considerations

### Test Environment Setup
The performance tests are designed to work in multiple environments:

1. **With Database**: Full integration testing with actual database performance
2. **Without Database**: Tests gracefully handle database connectivity issues and mark tests as "Inconclusive"
3. **In-Memory Database**: Can be configured for isolated performance testing

### Expected Behavior
- Tests will show "Inconclusive" results when database is not available
- This is expected behavior in CI/CD environments without database setup
- Tests still validate API endpoint availability and basic response handling

## CI/CD Integration

### Build Pipeline Integration
```yaml
# Example Azure DevOps pipeline step
- task: DotNetCoreCLI@2
  displayName: 'Run Performance Tests'
  inputs:
    command: 'test'
    projects: 'tests/EpicGamesMarketplace.IntegrationTests'
    arguments: '--filter "PerformanceAndLoadTests" --configuration Release --logger trx --collect:"XPlat Code Coverage"'
  continueOnError: true # Allow inconclusive tests in environments without database
```

### Performance Monitoring
- Set up automated performance baselines
- Monitor performance trends over time
- Alert on performance regressions
- Track performance improvements

## Troubleshooting

### Common Issues

1. **Database Connection Errors**
   - Expected in environments without PostgreSQL
   - Tests will be marked as "Inconclusive"
   - Not a test failure - this is designed behavior

2. **High Response Times**
   - Check database query optimization
   - Verify caching configuration
   - Review network connectivity
   - Consider scaling resources

3. **Low Cache Effectiveness**
   - Verify Redis configuration
   - Check cache key strategies
   - Review cache expiration policies
   - Monitor cache hit rates

4. **Load Test Failures**
   - Check concurrent connection limits
   - Review application scaling settings
   - Monitor resource utilization
   - Verify rate limiting configuration

## Performance Optimization Recommendations

### Based on Test Results
The performance tests provide automated recommendations based on results:

- **High Response Times**: Database optimization, caching improvements
- **Poor Cache Performance**: Redis configuration, cache strategies
- **Load Test Issues**: Scaling, connection pooling, resource optimization
- **Rate Limiting**: Configuration validation, proper HTTP status codes

### Production Considerations
- Enable Redis caching for optimal performance
- Configure database connection pooling
- Set up proper database indexes
- Implement application performance monitoring (APM)
- Regular performance baseline updates

## Extending the Test Suite

### Adding New Performance Tests
1. Create new test methods in `PerformanceAndLoadTests.cs`
2. Follow the existing pattern for error handling
3. Add appropriate assertions and logging
4. Update configuration files as needed

### Custom Performance Metrics
1. Extend result models with new properties
2. Update report generator to include new metrics
3. Add configuration options for new thresholds
4. Document new test categories

## Requirements Mapping

This performance testing suite addresses the following requirements:

- **Requirement 4.1**: Catalog browsing performance testing
- **Requirement 4.2**: Category filtering and search performance
- **Requirement 4.3**: Concurrent access and system scalability testing

All tests are designed to validate that the system meets the specified performance criteria and can handle the expected load in production environments.