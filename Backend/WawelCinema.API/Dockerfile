FROM mcr.microsoft.com/dotnet/sdk:10.0 AS development

WORKDIR /app

COPY . .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

CMD ["dotnet", "watch", "run", "--no-launch-profile"]