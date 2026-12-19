using MySqlConnector;

// 웹 애플리케이션 초기 설정
var builder = WebApplication.CreateBuilder(args);

// User Secrets에서 DB 접속 정보 가져오기
var connectionString = builder.Configuration.GetConnectionString("Haksa");

// 웹 애플리케이션 생성
var app = builder.Build();

// 기본 API
app.MapGet("/", () => "Hello World!");

// 성적 조회 API
app.MapGet("/api/grades", async (string dept) =>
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

        // HTTP 200 및 JSON 응답
        return Results.Ok(rows);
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

// 웹 서버 실행
app.Run();