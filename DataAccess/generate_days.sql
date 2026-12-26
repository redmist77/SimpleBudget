DECLARE @start_date DATETIME = '2016-08-17 00:00:00.000';
DECLARE @end_date DATETIME = '2016-09-01 00:00:00.000';

WITH AllDays
  AS (
  SELECT CAST(@start_date AS INT) ID
        ,@start_date ActualDate
        ,CAST(@start_date AS INT) % 14 ModCode 
        ,DATENAME(dw,@start_date) [DayOfWeek]
        ,CAST(DATEPART(d,@start_date) AS INT) [DayOfMonth]
        ,DATENAME(m,@start_date) [MonthName]

  UNION ALL

  SELECT CAST(DATEADD(DAY, 1, [ActualDate]) AS INT) ID
        ,DATEADD(DAY, 1, [ActualDate]) ActualDate
        ,CAST(DATEADD(DAY, 1, [ActualDate]) AS INT) % 14 ModCode 
        ,DATENAME(dw,DATEADD(DAY, 1, [ActualDate])) [DayOfWeek]
        ,CAST(DATEPART(d,DATEADD(DAY, 1, [ActualDate])) AS INT) [DayOfMonth]
        ,DATENAME(m,DATEADD(DAY, 1, [ActualDate])) [MonthName]
  FROM AllDays
  WHERE ActualDate < @end_date
)

  SELECT ID
        ,ActualDate
        ,ModCode 
        ,[DayOfWeek]
        ,[DayOfMonth]
        ,[MonthName]
FROM AllDays OPTION (MAXRECURSION 0)
