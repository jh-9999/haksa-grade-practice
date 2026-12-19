# 학사 성적 관리 미니 프로젝트

학과를 골라 학생들의 수강·성적 목록을 조회하고, 표에서 성적을 고쳐 저장하는 화면을 넥사크로 N, C# ASP.NET Core API, MySQL로 만드는 연습 프로젝트입니다. 화면 → API → DB가 실제로 이어지는 흐름을 처음부터 끝까지 구현하는 것이 목표입니다.

지금은 설계와 DB 준비까지 되어 있고, 작업 단위와 진행 기록은 GitHub 이슈에 남깁니다. 데이터는 모두 가상 인물입니다.

## 구조

```
[넥사크로 화면]
    │  요청 (조회): /api/grades?dept=D01
    │  요청 (저장): /api/grades/save, 고친 줄만 보냄 (input=ds_grade:U)
    ▼
[C# API (ASP.NET Core)]
    │  요청 (조회): SELECT + JOIN
    │  요청 (저장): UPDATE, 여러 줄을 한 묶음으로 처리
    ▼
[MySQL (haksa DB)]
```

- 화살표는 요청을 보내는 방향입니다. 응답(조회 결과, 성공 여부)은 같은 길을 거꾸로 돌아옵니다.
- 화면은 DB에 직접 붙지 않고 항상 API를 거칩니다.
- 화면과 API는 넥사크로가 정한 Dataset JSON 모양으로 데이터를 주고받습니다.
- 화면과 API의 주소(포트)가 달라 브라우저가 요청을 막지 않도록 CORS를 열어 둡니다. 연습용이라 모든 주소를 허용했고, 실제 서비스라면 화면이 올라가는 주소만 허용해야 합니다.

## 사용 기술

| 영역 | 기술 |
| --- | --- |
| 화면 | 넥사크로 N (넥사크로 스튜디오) |
| API | C#, ASP.NET Core 최소 API, MySqlConnector |
| DB | MySQL 8.4 |
| 작업 관리 | GitHub 이슈, 커밋 |

## 폴더 구조

```
db/        표 구조(01_schema.sql), 개발용 가짜 데이터(02_seed_dev_data.sql)
api/       C# API 프로젝트 (작업 중)
nexacro/   넥사크로 프로젝트 (작업 중)
docs/      기획서, 트러블슈팅 기록
.github/   이슈 템플릿
```

## DB 준비

```sql
CREATE DATABASE haksa DEFAULT CHARACTER SET utf8mb4;
USE haksa;
-- db/01_schema.sql 실행 → db/02_seed_dev_data.sql 실행
```

| 표 | 내용 | 건수 |
| --- | --- | --- |
| dept | 학과 (교양 포함) | 5 |
| student | 학생 (재학, 휴학, 졸업유예) | 30 |
| course | 과목 | 10 |
| enrollment | 2026년 2학기 수강·성적 (확정 66, 입력중 15, 미입력 11) | 92 |

## API 설계

모든 응답은 넥사크로 Dataset JSON 모양(`version`, `Parameters`, `Datasets`)입니다. 성공하면 `ErrorCode` 0, 실패하면 -1과 오류 메시지를 돌려줍니다. 실패해도 HTTP 상태는 200이고 본문으로 실패를 알립니다.

| 기능 | 주소 | 방식 | 입력 | 출력 |
| --- | --- | --- | --- | --- |
| 성적 조회 | `/api/grades?dept={학과 코드}` | GET, POST | 학과 코드 (D01 컴퓨터공학과, D02 경영학과, D03 간호학과, D04 사회복지학과) | Dataset `output`: enr_id, stu_id, stu_nm, dept_nm, course_nm, grade, grade_st |
| 성적 저장 | `/api/grades/save` | POST | Dataset `input`: 고친 줄(`_RowType_` U) | `ErrorCode`, `ErrorMsg` |

- 조회는 학생의 소속 학과 기준이고, 학과 코드는 SQL에 파라미터로 넘깁니다.
- 저장은 U인 줄만 골라 성적과 성적 상태를 UPDATE합니다. 여러 줄을 한 묶음(트랜잭션)으로 처리해 하나라도 실패하면 전부 취소합니다.

## 범위에서 뺀 것

- 로그인과 권한
- 줄 추가·삭제 저장 (수정만 저장)
- 화면 꾸미기, 공통 컴포넌트, 테스트 코드

## 막힌 점과 해결

[docs/troubleshooting.md](docs/troubleshooting.md)에 기록합니다.
