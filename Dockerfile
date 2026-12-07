FROM node:22-alpine AS css-build
WORKDIR /src
COPY package*.json ./
RUN npm install
COPY Styles ./Styles
COPY Components ./Components
RUN npx @tailwindcss/cli -i ./Styles/app.css -o ./wwwroot/css/app.css --minify

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet-build
WORKDIR /src
COPY ["Page & Palette.csproj", "./"]
RUN dotnet restore "Page & Palette.csproj"
COPY . .
COPY --from=css-build /src/wwwroot/css/app.css ./wwwroot/css/app.css
RUN dotnet publish "Page & Palette.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=dotnet-build /app/publish .
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "for f in *.runtimeconfig.json; do DLL=\"${f%.runtimeconfig.json}.dll\"; break; done; ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet \"$DLL\""]