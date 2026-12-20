# 학사 성적 관리 미니 프로젝트

넥사크로 N, C# ASP.NET Core API, MySQL을 사용하여
대학 학사 성적 관리 화면을 구현한 연습 프로젝트입니다.

- 학과별 수강 및 성적 조회
- 성적 및 성적 상태 수정
- 변경된 데이터만 DB에 저장
- 트랜잭션을 이용한 일괄 저장 및 롤백

작업 단위와 진행 기록은 GitHub Issues와 Projects를 활용하여 관리했습니다.
사용한 데이터는 모두 가상의 데이터입니다.

## 구조

```text
[넥사크로 화면]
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

## 사용 기술

| 영역 | 기술 |
| --- | --- |
| 화면 | Nexacro N Studio 24.0.0.600 |
| API | C#, ASP.NET Core 10.0 Minimal API |
| DB 연결 | MySqlConnector 3.0.0 |
| DB | MySQL Community Server 8.4 LTS |
| 개발 도구 | Cursor, MySQL Workbench |
| 작업 관리 | Git, GitHub Issues, GitHub Projects |

## 폴더 구조

```text
haksa-grade-practice/
├── api/
│   └── HaksaApi/             # ASP.NET Core API
├── nexacro/                 # 넥사크로 프로젝트
│   └── Base/
│       └── frmGrade.xfdl     # 성적 관리 화면
├── db/
│   ├── 01_schema.sql        # 테이블 생성
│   ├── 02_seed_dev_data.sql  # 초기 데이터
│   └── queries.sql          # 조회 SQL
├── docs/
│   ├── planning.md          # 프로젝트 기획
│   ├── troubleshooting.md   # 트러블슈팅
│   └── images/              # 실행 화면
└── .github/                 # 이슈 템플릿
```

## DB 준비

1. MySQL Community Server 8.4 및 MySQL Workbench 설치
2. MySQL 서버 접속
3. 데이터베이스 생성

```sql
CREATE DATABASE IF NOT EXISTS haksa DEFAULT CHARACTER SET utf8mb4;
USE haksa;
```

4. `db/01_schema.sql` 실행
5. `db/02_seed_dev_data.sql` 실행
6. STRICT_TRANS_TABLES 설정 확인

```sql
SELECT @@GLOBAL.sql_mode;
```

초기 SQL 파일을 다시 실행하면 기존 데이터가 초기화됩니다.

### 초기 데이터 구성

| 테이블 | 내용 | 건수 |
| --- | --- | --- |
| dept | 학과 (교양 포함) | 5 |
| student | 학생 | 30 |
| course | 과목 | 10 |
| enrollment | 2026년 2학기 수강·성적 | 92 |

초기 성적 상태: 확정 66건, 입력중 15건, 미입력 11건.

## 실행 방법

### 1. API 실행

.NET 10 SDK를 설치한 후 저장소 최상단에서 PowerShell을 실행합니다.

```powershell
cd api/HaksaApi

dotnet user-secrets set "ConnectionStrings:Haksa" 'Server=localhost;Database=haksa;User ID=root;Password=YOUR_PASSWORD'

dotnet run --launch-profile http
```

YOUR_PASSWORD는 자신의 MySQL 비밀번호로 변경합니다.
DB 접속 정보는 User Secrets에 저장하며 GitHub에 올리지 않습니다.

- API 실행 주소: http://localhost:5015
- 조회 API 확인: http://localhost:5015/api/grades?dept=D01

### 2. 넥사크로 화면 실행

1. Nexacro Studio에서 `nexacro/HaksaGrade.xprj` 프로젝트를 엽니다.
2. Base 아래의 `frmGrade.xfdl`을 엽니다.
3. 실행 환경을 Chrome으로 선택합니다.
4. Generate 메뉴에서 QuickView를 실행합니다.
5. 학과를 선택하고 조회 버튼을 누릅니다.
6. 성적 또는 성적 상태를 수정하고 저장 버튼을 누릅니다.

### 3. API 주소 변경

API 실행 주소가 변경되면 `nexacro/Base/frmGrade.xfdl`의
Script에서 다음 두 함수의 URL을 수정합니다.

- `btnSearch_onclick`: 조회 API 주소
- `btnSave_onclick`: 저장 API 주소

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
- 변경된 행만 Dataset `input`으로 전달합니다.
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

- 학과별 성적 조회 건수 확인
- Grid의 성적 및 성적 상태 수정 기능 확인
- 변경된 행만 DB에 저장되는 것을 확인
- 저장 성공 후 최신 데이터 재조회 확인
- 여러 행 저장 중 오류 발생 시 전체 롤백 확인

## 범위에서 뺀 것

- 로그인과 권한
- 데이터 추가 및 삭제
- 화면 디자인
- 공통 컴포넌트
- 자동화 테스트 코드

## 막힌 점과 해결

- JSON 응답 규격 불일치: PropertyNamingPolicy 설정으로 해결
- 저장 버튼의 이벤트 연결 오류: onclick 이벤트 수정으로 해결
- 수강 번호 자료형 불일치: int.Parse를 이용한 정수 변환으로 처리

상세 기록: [트러블슈팅](docs/troubleshooting.md)