# C# 프로젝트를 빌드할 .NET SDK 이미지
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# 컨테이너 내부 작업 폴더 지정
WORKDIR /src

# 프로젝트 설정 파일 복사
COPY HaksaApi.csproj ./

# MySqlConnector 등 필요한 패키지 설치
RUN dotnet restore

# 소스 코드와 넥사크로 웹 파일 복사
COPY . .

# 실행에 필요한 배포 파일 생성
RUN dotnet publish -c Release -o /app/publish --no-restore

# 실제 실행에 사용할 .NET 런타임 이미지
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# 실행 폴더 지정
WORKDIR /app

# 앞 단계에서 생성한 배포 파일 복사
COPY --from=build /app/publish .

# API 서버 실행
ENTRYPOINT ["dotnet", "HaksaApi.dll"]