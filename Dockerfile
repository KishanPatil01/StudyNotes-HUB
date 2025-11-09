# ===============================
#   Stage 1: Build the project
# ===============================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy all project files
COPY . .

# Publish the web project (adjust name if different)
RUN dotnet publish "OnlineNotesPortal.Web/OnlineNotesPortal.Web.csproj" -c Release -o /app


# ===============================
#   Stage 2: Run the project
# ===============================
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .

# Expose Render's required port
EXPOSE 8080

# Run your app
ENTRYPOINT ["dotnet", "OnlineNotesPortal.Web.dll"]
