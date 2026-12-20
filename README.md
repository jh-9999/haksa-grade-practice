# 학사 성적 관리 미니 프로젝트

넥사크로 N, C# ASP.NET Core API, MySQL을 사용하여
대학 학사 성적 관리 화면을 구현한 연습 프로젝트입니다.

- 학과별 수강 및 성적 조회
- 성적 및 성적 상태 수정
- 변경된 데이터만 DB에 저장
- 트랜잭션을 이용한 일괄 저장 및 롤백
- Docker 기반 실행 환경 구성

작업 단위와 진행 기록은 GitHub Issues와 Projects를 활용하여 관리했습니다.
사용한 데이터는 모두 가상의 데이터입니다.

## 구조

```text
[브라우저 / 넥사크로 화면]
    │ 요청: HTTP / Dataset JSON
    ▼
[C# API (ASP.NET Core)]
    │ 요청: SELECT, UPDATE
    ▼
[MySQL (haksa DB)]
```

- 응답은 요청의 반대 방향으로 전달됩니다.
- 화면은 DB에 직접 접속하지 않고 API를 이용합니다.
- 화면과 API는 넥사크로 Dataset JSON 형식으로 데이터를 주고받습니다.
- 개발 환경에서는 CORS를 통해 모든 출처의 요청을 허용합니다.
- 넥사크로 웹 실행 파일은 ASP.NET Core에서 제공합니다.

### Docker 실행 구조

```text
[브라우저: localhost:8080]
              │
              ▼
┌──── Docker Compose ─────────────┐
│                                │
│  API 컨테이너                   │
│  ├── 넥사크로 웹 실행 파일      │
│  └── ASP.NET Core API           │
│              │                 │
│              ▼                 │
│  MySQL 컨테이너                 │
│              │                 │
│              ▼                 │
│  Docker Volume (DB 데이터)      │
│                                │
└────────────────────────────────┘
```

- API와 MySQL은 각각 독립된 컨테이너에서 실행됩니다.
- API는 Docker 내부 네트워크를 통해 MySQL에 접속합니다.
- DB 데이터는 Volume에 저장하여 컨테이너를 재생성해도 유지합니다.
- MySQL 포트는 외부에 공개하지 않습니다.
- API는 localhost에서만 접근할 수 있도록 구성했습니다.

## 사용 기술

| 영역 | 기술 |
| --- | --- |
| 화면 | Nexacro N Studio 24.0.0.600 |
| API | C#, ASP.NET Core 10.0 Minimal API |
| DB 연결 | MySqlConnector 3.0.0 |
| DB | MySQL Community Server 8.4 LTS |
| 실행 환경 | Docker, Docker Compose |
| 개발 도구 | Cursor, MySQL Workbench |
| 작업 관리 | Git, GitHub Issues, GitHub Projects |

## 폴더 구조

```text
haksa-grade-practice/
├── api/
│   └── HaksaApi/
│       ├── Program.cs       # API 및 정적 파일 제공
│       ├── Dockerfile       # API 이미지 빌드 설정
│       ├── .dockerignore
│       └── wwwroot/         # 넥사크로 웹 실행 파일 (Git 제외)
├── nexacro/
│   ├── HaksaGrade.xprj
│   └── Base/
│       └── frmGrade.xfdl    # 성적 관리 화면
├── db/
│   ├── 01_schema.sql       # 테이블 생성
│   ├── 02_seed_dev_data.sql # 초기 데이터
│   └── queries.sql         # 조회 SQL
├── docs/
│   ├── planning.md         # 프로젝트 기획
│   └── troubleshooting.md  # 트러블슈팅
├── .github/                # 이슈 템플릿
├── compose.yaml            # API 및 DB 컨테이너 구성
├── .env.example            # 환경 변수 설정 예시
├── .gitignore
└── README.md
```

## 초기 데이터 구성

| 테이블 | 내용 | 건수 |
| --- | --- | --- |
| dept | 학과 (교양 포함) | 5 |
| student | 학생 | 30 |
| course | 과목 | 10 |
| enrollment | 2026년 2학기 수강·성적 | 92 |

초기 성적 상태: 확정 66건, 입력중 15건, 미입력 11건.

## 실행 방법

### 1. 넥사크로 웹 실행 파일 생성

1. Nexacro Studio에서 `nexacro/HaksaGrade.xprj` 프로젝트를 엽니다.
2. Generate 메뉴의 Packing 기능을 실행합니다.
3. Web Browser 대상으로 웹 실행 파일을 생성합니다.
4. 생성된 `_web_` 폴더 내부의 파일과 폴더를
   `api/HaksaApi/wwwroot/`에 복사합니다.

넥사크로에서 생성된 웹 실행 파일은 GitHub 저장소에 포함하지 않습니다.
따라서 저장소를 처음 받은 경우 위 작업이 필요합니다.

### 2. Docker 실행

Docker가 설치된 환경에서 저장소 최상단의
`.env.example` 파일을 복사하여 `.env` 파일을 생성합니다.

```env
MYSQL_ROOT_PASSWORD=YOUR_ROOT_PASSWORD
MYSQL_PASSWORD=YOUR_API_DB_PASSWORD
```

- MYSQL_ROOT_PASSWORD: MySQL 관리자 비밀번호
- MYSQL_PASSWORD: API에서 사용하는 DB 계정 비밀번호

실제 비밀번호로 변경한 후 다음 명령어를 실행합니다.

```bash
docker compose up -d --build
```

최초 실행 시 다음 작업이 수행됩니다.

1. API 이미지 빌드
2. MySQL 컨테이너 생성
3. 초기 SQL 파일을 이용한 테이블 및 데이터 생성
4. MySQL 실행 상태 확인
5. API 컨테이너 실행

브라우저 접속 주소:

http://localhost:8080

별도의 .NET SDK나 MySQL Server를 설치하지 않아도 실행할 수 있습니다.

### 3. Docker 종료 및 재실행

컨테이너 종료:

```bash
docker compose down
```

기존 이미지를 사용하여 재실행:

```bash
docker compose up -d --no-build --pull never
```

이미지와 웹 실행 파일이 준비되어 있으면 인터넷 연결 없이 실행할 수 있습니다.

DB 데이터는 Docker Volume에 저장되므로 컨테이너를 종료하고
다시 생성해도 유지됩니다.

단, `docker compose down -v`를 실행하면 DB Volume도 삭제됩니다.

### 4. 개발 환경에서 직접 실행

Docker를 사용하지 않고 API를 실행하는 경우
.NET 10 SDK와 MySQL Community Server 8.4가 필요합니다.

MySQL에 접속하여 데이터베이스를 생성합니다.

```sql
CREATE DATABASE IF NOT EXISTS haksa DEFAULT CHARACTER SET utf8mb4;
USE haksa;
```

다음 SQL 파일을 순서대로 실행합니다.

1. `db/01_schema.sql`
2. `db/02_seed_dev_data.sql`

STRICT_TRANS_TABLES 설정을 확인합니다.

```sql
SELECT @@GLOBAL.sql_mode;
```

저장소 최상단에서 PowerShell을 실행합니다.

```powershell
cd api/HaksaApi

dotnet user-secrets set "ConnectionStrings:Haksa" 'Server=localhost;Database=haksa;User ID=root;Password=YOUR_PASSWORD'

dotnet run --launch-profile http
```

API 실행 주소: http://localhost:5015

웹 실행 파일이 `wwwroot/`에 준비되어 있으면
같은 주소에서 넥사크로 화면도 실행할 수 있습니다.

DB 접속 정보는 User Secrets에 저장하며 GitHub에 올리지 않습니다.

### 5. 화면과 API 연결

화면의 API 요청 주소는 다음과 같이 상대 경로를 사용합니다.

- 조회: `/api/grades?dept=D01`
- 저장: `/api/grades/save`

화면과 API를 동일한 서버에서 제공하므로
Docker 환경과 직접 실행 환경에서 포트가 달라져도
넥사크로 스크립트의 API 주소를 수정할 필요가 없습니다.

## API

| 기능 | Method | URL |
| --- | --- | --- |
| 성적 조회 | GET, POST | `/api/grades?dept=D01` |
| 성적 저장 | POST | `/api/grades/save` |

### 성적 조회

- 학생의 소속 학과 기준으로 조회합니다.
- 4개 테이블을 JOIN하여 수강·성적 정보를 조회합니다.
- 학과 코드는 SQL 파라미터로 전달합니다.
- 조회 결과는 Dataset `output`으로 반환합니다.

| 학과 코드 | 학과명 | 조회 건수 |
| --- | --- | --- |
| D01 | 컴퓨터공학과 | 32 |
| D02 | 경영학과 | 24 |
| D03 | 간호학과 | 21 |
| D04 | 사회복지학과 | 15 |

### 성적 저장

- Content-Type: application/json
- 변경된 행과 원본 행을 Dataset `input`으로 전달합니다.
- `_RowType_`이 `U`인 행만 UPDATE합니다.
- 여러 행을 하나의 트랜잭션으로 처리합니다.
- 하나라도 실패하면 전체 변경 사항을 롤백합니다.
- 저장 성공 후 최신 데이터를 다시 조회합니다.

실제 저장 요청 본문의 Rows 부분:

```json
[
  {
    "_RowType_": "U",
    "enr_id": "1",
    "stu_id": "202301001",
    "stu_nm": "김민수",
    "dept_nm": "컴퓨터공학과",
    "course_nm": "자료구조",
    "grade": "A+",
    "grade_st": "확정11"
  },
  {
    "_RowType_": "O",
    "enr_id": "1",
    "stu_id": "202301001",
    "stu_nm": "김민수",
    "dept_nm": "컴퓨터공학과",
    "course_nm": "자료구조",
    "grade": "A+",
    "grade_st": "확정"
  }
]
```

- U: 수정된 행
- O: 수정하기 전 원본 행

### 저장 성공 응답

```json
{
  "version": "1.0",
  "Parameters": [
    { "id": "ErrorCode", "value": 0 },
    { "id": "ErrorMsg", "value": "SUCCESS" }
  ]
}
```

저장 실패 시 HTTP 200과 ErrorCode -1을 반환하여
넥사크로 콜백에서 오류 메시지를 표시합니다.
조회 처리 중 서버 오류가 발생하면 HTTP 500을 반환합니다.

## 구현 결과 검증

### 기능 검증

- 학과별 성적 조회 건수 확인
- Grid의 성적 및 성적 상태 수정 기능 확인
- 변경된 행만 DB에 저장되는 것을 확인
- 저장 성공 후 최신 데이터 재조회 확인
- 여러 행 저장 중 오류 발생 시 전체 롤백 확인

### 실행 환경 검증

- Windows 환경에서 넥사크로 웹 실행 파일 생성
- macOS ARM64 환경에서 Docker 이미지 빌드 및 실행
- Docker 환경에서 성적 조회 및 저장 확인
- 컨테이너 재생성 후 DB 데이터 유지 확인
- 인터넷 연결 없이 애플리케이션 재실행 확인

## 범위에서 뺀 것

- 로그인과 권한
- 데이터 추가 및 삭제
- 화면 디자인
- 공통 컴포넌트
- 자동화 테스트 코드
- 클라우드 서버 배포
- CI/CD 자동화

## 막힌 점과 해결

- JSON 응답 규격 불일치: PropertyNamingPolicy 설정으로 해결
- 저장 버튼의 이벤트 연결 오류: onclick 이벤트 수정으로 해결
- 수강 번호 자료형 불일치: int.Parse를 이용한 정수 변환으로 처리
- Docker MySQL 초기 데이터 생성 오류: SET NAMES utf8mb4 설정 및 초기화로 해결

상세 기록: [트러블슈팅](docs/troubleshooting.md)