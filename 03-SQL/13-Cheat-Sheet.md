# SQL Quick Revision Sheet

## Query order to remember
```sql
SELECT columns
FROM table
JOIN another_table ON condition
WHERE row_condition
GROUP BY grouping_columns
HAVING group_condition
ORDER BY sort_columns
LIMIT 5;
```

Logical processing (simplified): FROM/JOIN -> WHERE -> GROUP BY -> HAVING -> SELECT -> DISTINCT -> ORDER BY -> LIMIT.

## Operators
- Comparisons: =, <>, >, <, >=, <=
- Logic: AND, OR, NOT
- Membership: IN, NOT IN
- Range: BETWEEN ... AND ...
- Pattern: LIKE 'A%', LIKE '_a%'
- Null: IS NULL, IS NOT NULL

## Aggregates
COUNT(*), COUNT(column), COUNT(DISTINCT column), SUM, AVG, MIN, MAX.

## JOINs
- INNER: matching rows only.
- LEFT: all left rows plus matches.
- RIGHT: all right rows plus matches.
- CROSS: every combination.
- SELF: table joined to itself.

## Subqueries
- Scalar: one value.
- IN: compare against a list of values.
- EXISTS: check if a matching row exists.
- NOT EXISTS: check if no matching row exists.
- Correlated: inner query refers to outer query.

## Window functions
- ROW_NUMBER(): unique row sequence.
- RANK(): ties share rank and leave gaps.
- DENSE_RANK(): ties share rank without gaps.
- SUM(...) OVER(...): running/partition total.
- LAG / LEAD: previous/next row value.
- PARTITION BY: restart calculation for each group.

## Common questions
- Second highest: MAX(value) below the overall MAX.
- Nth distinct highest: DENSE_RANK() then filter rank = N.
- Top per group: DENSE_RANK() OVER(PARTITION BY group ORDER BY value DESC), then rank = 1.
- No matching child: NOT EXISTS or LEFT JOIN ... WHERE child.id IS NULL.
- Duplicates: GROUP BY value HAVING COUNT(*) > 1.
- Above average: value > (SELECT AVG(value) FROM table).

## Important differences
| Concept | Remember |
|---|---|
| WHERE | Filters rows before grouping |
| HAVING | Filters groups after aggregation |
| COUNT(*) | Counts rows |
| COUNT(column) | Counts non-NULL values |
| UNION | Removes duplicates |
| UNION ALL | Keeps duplicates |
| DELETE | Removes rows; WHERE can target rows |
| TRUNCATE | Removes all rows; table remains |
| DROP | Removes table definition and data |
| NULL | Unknown/missing; compare using IS NULL |

## Before submitting
1. Check the SQL dialect.
2. Confirm required output columns and aliases.
3. Add ORDER BY if ordering is requested.
4. Handle ties correctly.
5. Consider NULL and duplicate values.
6. Use LEFT JOIN when unmatched left-side rows must remain.
7. Use COUNT(child.primary_key) for zero-count LEFT JOIN reports.
8. Use DENSE_RANK when the question says Nth distinct highest.
