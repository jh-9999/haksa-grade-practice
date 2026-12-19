-- 01: 표 구조 (DDL). 데이터 없이 표만 만든다.
-- MySQL 8.4 기준
-- 표 4개: dept(학과) / student(학생) / course(과목) / enrollment(수강·성적)

DROP TABLE IF EXISTS enrollment;
DROP TABLE IF EXISTS course;
DROP TABLE IF EXISTS student;
DROP TABLE IF EXISTS dept;

CREATE TABLE dept (
    dept_cd   VARCHAR(3)   NOT NULL PRIMARY KEY,  -- 학과 코드
    dept_nm   VARCHAR(30)  NOT NULL               -- 학과 이름
);

CREATE TABLE student (
    stu_id    VARCHAR(10)  NOT NULL PRIMARY KEY,  -- 학번
    stu_nm    VARCHAR(20)  NOT NULL,              -- 이름
    dept_cd   VARCHAR(3)   NOT NULL,              -- 학과 코드
    grade_yr  INT          NOT NULL,              -- 학년
    status    VARCHAR(10)  NOT NULL,              -- 학적 상태: 재학/휴학/졸업유예
    entr_dt   DATE         NOT NULL,              -- 입학일
    FOREIGN KEY (dept_cd) REFERENCES dept(dept_cd)
);

CREATE TABLE course (
    course_cd VARCHAR(5)   NOT NULL PRIMARY KEY,  -- 과목 코드
    course_nm VARCHAR(30)  NOT NULL,              -- 과목 이름
    dept_cd   VARCHAR(3)   NOT NULL,              -- 개설 학과 (D00 = 교양)
    credit    INT          NOT NULL,              -- 학점 수
    prof_nm   VARCHAR(20)  NOT NULL,              -- 담당 교수
    FOREIGN KEY (dept_cd) REFERENCES dept(dept_cd)
);

CREATE TABLE enrollment (
    enr_id    INT          NOT NULL PRIMARY KEY,  -- 수강 번호
    stu_id    VARCHAR(10)  NOT NULL,              -- 학번
    course_cd VARCHAR(5)   NOT NULL,              -- 과목 코드
    year      INT          NOT NULL,              -- 학년도
    term      INT          NOT NULL,              -- 학기
    grade     VARCHAR(2),                         -- 성적 (미입력이면 NULL)
    grade_st  VARCHAR(10)  NOT NULL,              -- 성적 상태: 확정/입력중/미입력
    FOREIGN KEY (stu_id)    REFERENCES student(stu_id),
    FOREIGN KEY (course_cd) REFERENCES course(course_cd)
);
