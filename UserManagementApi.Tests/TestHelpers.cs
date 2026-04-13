using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UserManagementApi.Data;
using UserManagementApi.Services;
///Why: Unit tests must be isolated — they should never hit a real database.
///EF Core's In-Memory provider gives you a fake database that lives only 
///during the test, so tests are fast and don't affect each other.
namespace UserManagementApi.Tests;

public static class TestHelpers
{

public static ApplicationDbContext CreateInMemoryDb()
	{
		/// <summary>
		/// Creates a fresh in-memory ApplicationDbContext.
		/// Each call uses a unique database name so tests don't share state.
		/// </summary>
		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
			.Options;
		return new ApplicationDbContext(options);


	}
	/// <summary>
	/// Creates a TokenService with minimal JWT configuration.
	/// </summary>
	public static TokenService CreateTokenService()
	{
		var config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Jwt:Key"] = "ThisIsASecretKeyForTestingPurposeOnly1234!",
				["Jwt:Issuer"] = "TestIssuer",
				["Jwt:Audience"] = "TestAudience",
				["Jwt:ExpireMinutes"] = "60"
			})
			.Build();
		return new TokenService(config);
			}
			
			
	}

