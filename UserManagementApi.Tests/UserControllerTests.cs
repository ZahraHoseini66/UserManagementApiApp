using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Controllers;
using UserManagementApi.Models.Entities;
using UserManagementApi.Services;

namespace UserManagementApi.Tests;

public class UserControllerTests
{
	[Fact]
	public void RegisterUser_ShouldAddUserToDatabase()
	{
		// Arrange - set up dependencies
		var db = TestHelpers.CreateInMemoryDb();
		var tokenService = TestHelpers.CreateTokenService();
		var emailService = new EmailService();

		var controller = new UserController(db, tokenService,emailService);

		// act - call the method under test
		controller.RegisterUser("Alice", "P@ssword", "alice@test.com", 0);

		// Assert - verify the outcome
		var user = db.users.FirstOrDefault(u => u.UserName == "Alice");
		Assert.NotNull(user);
		Assert.Equal("alice@test.com", user.Email);
		Assert.Equal(0, user.Role);
		Assert.NotEqual("p@ssword", user.Password);//password should be hashed

	}

	[Fact]
	public void Login_WithValidCredential_ShouldReturnOkWithToken()
	{
		// Arrange
		var db = TestHelpers.CreateInMemoryDb();
		var tokenService =TestHelpers.CreateTokenService();
		var emailService = new EmailService();
		var controller = new UserController(db, tokenService, emailService);
		controller.RegisterUser("zahra", "secret123!", "zahra@test.com", 1);

		// Act
		var result = controller.Login("zahra", "secret123!");

		//assert
		var okResult = Assert.IsType<OkObjectResult>(result);// confirms it's a 200
		Assert.NotNull(okResult); // confirms the body has data(has token)
       //You don't store UnauthorizedResult in a variable because
	   //there's nothing inside it to inspect. You store OkObjectResult
	   //because you want to verify the response body (the token) actually exists.
	}

	[Fact]
	public void Login_WithWrongPassword_ShouldReturnUnauthorized()
	{
		// Arrange
		var db = TestHelpers.CreateInMemoryDb();
		var tokenService = TestHelpers.CreateTokenService();
		var emailService = new EmailService();
		var controller = new UserController(db, tokenService,emailService);
		controller.RegisterUser("Morteza", "Correct1!", "Mori@test.com", 0);

		//Act
		var result = controller.Login("Morteza", "Wrongpassword");

		// Assert
		Assert.IsType<UnauthorizedResult>(result);

	}

	[Fact]
	public void Login_WithNonExistentUser_ShouldReturnUnauthorized()
	{
		// Arrange
		var db = TestHelpers.CreateInMemoryDb();
		var tokenService = TestHelpers.CreateTokenService(); 
		var emailService = new EmailService();

		var controller = new UserController(db, tokenService,emailService);

		// Act
		var result = controller.Login("nobody", "anything");

		// Assert
		Assert.IsType<UnauthorizedResult>(result);
		


	}
	[Fact]
	public void Refresh_WithValidToken_ShouldReturnNewToken()
	{
		// Arrange
		var db = TestHelpers.CreateInMemoryDb();
		var tokenService = TestHelpers.CreateTokenService();
		var emailService = new EmailService();
		var controller = new UserController(db, tokenService, emailService);
		controller.RegisterUser("Zahra", "Secret123!", "Zahra@test.com", 1);
		//login
		controller.Login("Zahra", "Secret123!");
		var originalRefreshToken = db.RefreshTokens.First();

		//Act
		var result = controller.Refresh(originalRefreshToken.Token);
		Assert.NotNull(result);
		Assert.True(db.RefreshTokens.First(rt => rt.Id == originalRefreshToken.Id).IsRevoked);
		Assert.Equal(2, db.RefreshTokens.Count());




		
	}
	[Fact]
	public void GetUserDetails_AsAdmin_ShouldReturnAnyUser()
	{
		// Arrange
		var db = TestHelpers.CreateInMemoryDb();
		var tokenService = TestHelpers.CreateTokenService();
		var emailService = new EmailService();
		var controller = new UserController(db, tokenService, emailService);

		db.users.Add(new UserModel
		{
			UserId = 10,
			UserName = "target",
			Password = "hashed",
			Email = "t@test.com",
			Role = 0,
			CreateAt = DateTime.UtcNow
		});
		db.SaveChanges();

		// Simulate an admin user (Role = "1")
		controller.ControllerContext = new ControllerContext
		{
			HttpContext = new DefaultHttpContext
			{
				User = new ClaimsPrincipal(new ClaimsIdentity(
				[
					new Claim(ClaimTypes.NameIdentifier, "99"),
					new Claim(ClaimTypes.Role, "1") // admin
				], "TestAuth"))
			}
		};

		// Act
		var result = controller.GetUserDetails(10);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result.Result);
		var user = Assert.IsType<UserModel>(okResult.Value);
		Assert.Equal("target", user.UserName);
	}

	[Fact]
	public void GetUserDetails_AsNonAdminViewingOtherUser_ShouldReturnForbid()
	{
		// Arrange
		var db = TestHelpers.CreateInMemoryDb();
		var tokenService = TestHelpers.CreateTokenService();
		var emailService = new EmailService();
		var controller = new UserController(db, tokenService, emailService);

		db.users.Add(new UserModel
		{
			UserId = 10,
			UserName = "other",
			Password = "hashed",
			Email = "o@test.com",
			Role = 0,
			CreateAt = DateTime.UtcNow
		});
		db.SaveChanges();

		// Simulate a non-admin user (id = 5) trying to view user 10
		controller.ControllerContext = new ControllerContext
		{
			HttpContext = new DefaultHttpContext
			{
				User = new ClaimsPrincipal(new ClaimsIdentity(
				[
					new Claim(ClaimTypes.NameIdentifier, "5"),
					new Claim(ClaimTypes.Role, "0") // not admin
				], "TestAuth"))
			}
		};

		// Act
		var result = controller.GetUserDetails(10);

		// Assert
		Assert.IsType<ForbidResult>(result.Result);
	}
}
