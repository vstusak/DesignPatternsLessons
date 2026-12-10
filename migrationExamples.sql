-- manual migration of Category to int
-- 1.
ALTER TABLE [productstoredb].[dbo].[Products] ADD CategoryInt INT
-- 2a
UPDATE [productstoredb].[dbo].[Products]
SET CategoryInt = Coalesce(try_cast(category as INT),0)
-- 2b 
UPDATE [productstoredb].[dbo].[Products]
SET CategoryInt = 
  case 
     when Category = 'TestCategory' then 1
     when Category = 'Test2Category' then 2
     else 0
END;
-- 3. 
ALTER TABLE [productstoredb].[dbo].[Products] DROP COLUMN Category
USE productstoredb;
GO;
EXEC sp_rename '[dbo].[Products].CategoryInt', 'Category', 'column'