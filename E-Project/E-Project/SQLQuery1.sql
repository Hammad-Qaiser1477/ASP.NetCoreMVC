SELECT TOP (1000) [admin_id]
      ,[admin_name]
      ,[admin_email]
      ,[admin_password]
      ,[admin_image]
  FROM [E-Project].[dbo].[tbl_admin]

  INSERT INTO [E-Project].[dbo].[tbl_admin] 
           ([admin_name], [admin_email], [admin_password], [admin_image])
VALUES
           ('Hammad Qaiser', 'hammad@gmail.com', 'hammad', 'imagepath.jpg');
