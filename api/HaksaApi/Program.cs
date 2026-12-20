using MySqlConnector;
using System.Text.Json;

// 웹 애플리케이션 초기 설정
var builder = WebApplication.CreateBuilder(args);
// API의 JSON 변환 방식을 설정
builder.Services.ConfigureHttpJsonOptions(options =>
{
    // C# 객체의 속성 이름을 변경하지 않도록 설정
    options.SerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()  // 모든 출처 허용
              .AllowAnyHeader()  // 모든 요청 헤더 허용
              .AllowAnyMethod(); // 모든 HTTP 요청 방식 허용
    });
});

// User Secrets에서 DB 접속 정보 가져오기
var connectionString = builder.Configuration.GetConnectionString("Haksa");

// 웹 애플리케이션 생성
var app = builder.Build();

// 기본 접속 파일로 index.html 지정
app.UseDefaultFiles();

// wwwroot 폴더의 웹 파일을 브라우저에 제공
app.UseStaticFiles();

app.UseCors();

// 성적 조회 API
app.MapMethods("/api/grades", new[] { "GET", "POST" }, async (string dept) =>
{
    // 현재 작업 단계 기록
    var stage = "DB 연결";

    try
    {
        // DB 연결 객체 생성 및 접속
        await using var conn = new MySqlConnection(connectionString);
        await conn.OpenAsync();

        // 작업 단계 변경
        stage = "SQL 실행";

        // 성적 조회 SQL
        var sql = """
            SELECT e.enr_id, s.stu_id, s.stu_nm,
                   d.dept_nm, c.course_nm, e.grade, e.grade_st
            FROM enrollment AS e
            JOIN student AS s ON e.stu_id = s.stu_id
            JOIN course AS c ON e.course_cd = c.course_cd
            JOIN dept AS d ON s.dept_cd = d.dept_cd
            WHERE d.dept_cd = @dept
              AND e.year = 2026
              AND e.term = 2
            ORDER BY e.enr_id ASC
            """;

        // SQL 명령 객체 생성
        await using var cmd = new MySqlCommand(sql, conn);

        // 학과 코드 전달
        cmd.Parameters.AddWithValue("@dept", dept);

        // SQL 실행
        await using var reader = await cmd.ExecuteReaderAsync();

        // 작업 단계 변경
        stage = "조회 결과 읽기";

        // 조회 결과를 저장할 리스트 생성
        var rows = new List<object>();

        // 조회 결과를 한 행씩 읽기
        while (await reader.ReadAsync())
        {
            // 각 행을 객체로 만들어 리스트에 추가
            rows.Add(new
            {
                enr_id = reader.GetInt32("enr_id"),
                stu_id = reader.GetString("stu_id"),
                stu_nm = reader.GetString("stu_nm"),
                dept_nm = reader.GetString("dept_nm"),
                course_nm = reader.GetString("course_nm"),
                grade = reader.IsDBNull(reader.GetOrdinal("grade"))
                    ? null : reader.GetString("grade"),
                grade_st = reader.GetString("grade_st")
            });
        }

        // 넥사크로 형식 응답 객체 생성
        var response = new {
            version = "1.0",

            Parameters = new object[] 
            {
                new {id = "ErrorCode", value = 0},
                new {id = "ErrorMsg", value = "SUCCESS"}
            },

            Datasets = new[]
            {
                new 
                {
                    id = "output",

                    ColumnInfo = new
                    {
                        Column = new[]
                        {
                            new { id = "enr_id", type = "INT" }, // 수강 번호
                            new { id = "stu_id", type = "STRING" }, // 학번
                            new { id = "stu_nm", type = "STRING" }, // 학생 이름
                            new { id = "dept_nm", type = "STRING" }, // 학과 이름
                            new { id = "course_nm", type = "STRING" }, // 과목 이름
                            new { id = "grade", type = "STRING" }, // 성적
                            new { id = "grade_st", type = "STRING" } // 성적 상태
                        }
                    },
                    Rows = rows
                }
            }
        };

        // 넥사크로 형식 응답 반환
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        // 실패 단계와 상세 오류를 서버에 기록
        app.Logger.LogError(ex, "{Stage} 실패", stage);

        // 클라이언트에 HTTP 500 오류 응답
        return Results.Problem(
            detail: "성적 조회에 실패했습니다.",
            statusCode: 500
        );
    }
});

app.MapPost("/api/grades/save", async (HttpRequest request) =>
{
    try
    {
        // 바이트로 된 요청 본문을 문자열로 변환하기 위한 객체 생성
        using var reader = new StreamReader(request.Body);
        
        // 바이트 -> 문자열 변환
        var body = await reader.ReadToEndAsync();

        // Json 문자열을 파싱하여 탐색 가능한 객체로 변환
        using var document = JsonDocument.Parse(body);

        // 최상단 루트 요소를 찾고, Datasets 배열의 첫 번째 요소의 Rows 배열을 가져옴.
        var rows = document.RootElement
            .GetProperty("Datasets")[0]
            .GetProperty("Rows");

        // DB 연결
        await using var conn = new MySqlConnection(connectionString);
        await conn.OpenAsync();

        // 트랜잭션을 사용하기 위한 객체 생성
        await using var tx = await conn.BeginTransactionAsync();

        try
        {
            // 성적 수정 SQL
            var sql = """
                UPDATE enrollment
                SET grade = @grade, grade_st = @grade_st
                WHERE enr_id = @enr_id
                """;

            foreach (var row in rows.EnumerateArray())
            {
                // U가 아닌 행은 건너뛰기
                if (row.GetProperty("_RowType_").GetString() != "U")
                    continue;

                // 변경된 값 가져오기
                var enrId = int.Parse(row.GetProperty("enr_id").GetString()!);
                var grade = row.GetProperty("grade").GetString();
                var gradeSt = row.GetProperty("grade_st").GetString();

                // SQL 실행 객체를 트랜잭션에 연결
                await using var cmd = new MySqlCommand(sql, conn, tx);

                // 파라미터 전달
                cmd.Parameters.AddWithValue("@enr_id", enrId);
                cmd.Parameters.AddWithValue("@grade", (object?)grade ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@grade_st", gradeSt);

                // UPDATE 실행
                await cmd.ExecuteNonQueryAsync();

                Console.WriteLine($"수강 번호 {enrId} UPDATE 실행");
            }

            // 모든 UPDATE가 성공하면 DB에 확정
            await tx.CommitAsync();
        }
        catch
        {
            // 하나라도 실패하면 전체 변경 취소
            await tx.RollbackAsync();

            // 발생한 오류를 바깥쪽 catch로 전달
            throw;
        }

        // 성공 응답
        return Results.Ok(new
        {
            version = "1.0",
            Parameters = new object[]
            {
                new { id = "ErrorCode", value = 0 },
                new { id = "ErrorMsg", value = "SUCCESS" }
            }
        });
    }
    catch (Exception ex)
    {
        // 오류 로그 출력
        app.Logger.LogError(ex, "성적 저장 실패");

        // HTTP 200과 넥사크로 오류 응답 반환
        return Results.Ok(new
        {
            version = "1.0",
            Parameters = new object[]
            {
                new { id = "ErrorCode", value = -1 },
                new { id = "ErrorMsg", value = ex.Message }
            }
        });
    }
});

// 웹 서버 실행
app.Run();