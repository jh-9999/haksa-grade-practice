USE haksa;

-- SQL 1: 컴퓨터공학과 재학생 조회
SELECT stu_id, stu_nm, grade_yr
FROM student
WHERE dept_cd = 'D01'
  AND status = '재학'
ORDER BY stu_id ASC;


-- SQL 2: 컴퓨터공학과 학생의 수강 및 성적 조회
SELECT e.enr_id, s.stu_id, s.stu_nm,
       d.dept_nm, c.course_nm, e.grade, e.grade_st
FROM enrollment AS e
JOIN student AS s ON e.stu_id = s.stu_id
JOIN course AS c ON e.course_cd = c.course_cd
JOIN dept AS d ON s.dept_cd = d.dept_cd
WHERE d.dept_cd = 'D01'
  AND e.year = 2026
  AND e.term = 2
ORDER BY e.enr_id ASC;


-- SQL 3: 학생 소속 학과별 성적 상태 집계
SELECT d.dept_nm, e.grade_st, COUNT(*) AS cnt
FROM enrollment AS e
JOIN student AS s ON e.stu_id = s.stu_id
JOIN dept AS d ON s.dept_cd = d.dept_cd
GROUP BY d.dept_nm, e.grade_st;